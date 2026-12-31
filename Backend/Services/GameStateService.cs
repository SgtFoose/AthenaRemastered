using System.Collections.Concurrent;
using AthenaRemastered.Server.Models;

namespace AthenaRemastered.Server.Services;

/// <summary>
/// Thread-safe in-memory game state. Single shared instance (singleton).
/// The extension posts data here; the SignalR hub reads from here.
/// </summary>
public class GameStateService
{
    private readonly MapCacheService _cache;
    private readonly StaticAthenaCacheService _staticCache;
    private readonly ILogger<GameStateService> _log;

    public GameStateService(MapCacheService cache, StaticAthenaCacheService staticCache, ILogger<GameStateService> log)
    {
        _cache = cache;
        _staticCache = staticCache;
        _log = log;
        // No world is auto-loaded at startup (removed 2026-11-22): showing the
        // last-used world while Arma was still in the main menu made users think
        // the game was stuck. Geometry is loaded from the disk cache in
        // PutWorldInfo() once a live mission reports its world.
    }

    /// <summary>
    /// A mission counts as stale when no frame (<c>put updateend</c>) arrived for
    /// this long, e.g. because the game was closed or the mission ended without
    /// a clean shutdown. See <see cref="ExpireStaleMission"/>.
    /// </summary>
    public static readonly TimeSpan MissionStaleTimeout = TimeSpan.FromSeconds(30);

    /// <summary>
    /// The same limit while Arma is still running. No frames then usually means that the
    /// game is paused, so the map stays: nothing moves during a pause. The limit is only a
    /// safety net for when the end of the mission was not reported.
    /// </summary>
    public static readonly TimeSpan MissionPausedTimeout = TimeSpan.FromMinutes(30);

    /// <summary>True when the addon reports the end of the mission (<c>put missionend</c>).</summary>
    private bool _reportsMissionEnd;

    /// <summary>UTC time of the last mission/frame received from the game.</summary>
    private DateTime _lastFrameUtc = DateTime.MinValue;

    /// <summary>
    /// Clears the live mission when the game stopped sending frames for longer
    /// than <see cref="MissionStaleTimeout"/> (<see cref="MissionPausedTimeout"/> while
    /// Arma is running and reports mission ends), and broadcasts an empty frame so
    /// connected browsers return to their welcome screen instead of showing
    /// stale units forever. Called periodically by <see cref="BroadcastService"/>.
    /// </summary>
    /// <param name="nowUtc">Current UTC time (injected for testability).</param>
    /// <param name="isArmaRunning">Tells whether the game runs on this PC; only called for a silent mission.</param>
    /// <returns>True when a mission was expired.</returns>
    public bool ExpireStaleMission(DateTime nowUtc, Func<bool> isArmaRunning)
    {
        var silence = nowUtc - _lastFrameUtc;
        if (Mission == null || silence <= MissionStaleTimeout) return false;
        // Older addons don't report the end of a mission, so there "paused" can't be told from "ended".
        if (_reportsMissionEnd && silence <= MissionPausedTimeout && isArmaRunning()) return false;

        _log.LogInformation("No game frames for {Seconds:F0}s; expiring mission '{Mission}' on '{World}'",
            silence.TotalSeconds, Mission.Name, Mission.World);
        ClearMission();
        return true;
    }

    /// <summary>
    /// The mission ended, was aborted or restarts (<c>put missionend</c>): clears the map right away.
    /// </summary>
    public void PutMissionEnd()
    {
        if (Mission == null) return;
        _log.LogInformation("Mission '{Mission}' ended", Mission.Name);
        // A last update may still arrive; don't ask for the ended mission because of it.
        _missionRequestedUtc = DateTime.UtcNow;
        ClearMission();
    }

    /// <summary>Drops the mission with all its live data and sends browsers an empty frame (welcome screen).</summary>
    private void ClearMission()
    {
        Mission = null;
        World = null;
        _groups.Clear(); _units.Clear(); _vehicles.Clear(); _lazes.Clear();
        lock (_deadUnitsLock) { _deadUnits.Clear(); }

        // Drop export requests queued for the expired mission, so they aren't
        // sent to the game later, and reset the export status to idle (otherwise
        // browsers keep showing "Loading world data...").
        while (_requests.TryDequeue(out _)) { }
        lock (_exportStatusLock) { _exportStatus = new ExportStatus(); }
        OnExportStatus?.Invoke(GetExportStatus());

        OnFrame?.Invoke(BuildFrame());
    }

    /// <summary>Pause between two requests for the mission, so a slow answer isn't asked for twice.</summary>
    private static readonly TimeSpan MissionRequestInterval = TimeSpan.FromSeconds(5);

    /// <summary>UTC time of the last request for the mission.</summary>
    private DateTime _missionRequestedUtc = DateTime.MinValue;

    /// <summary>
    /// Asks the game to report its mission again when frames arrive while no mission is
    /// known. The addon reports it only once, at mission start, so without this browsers
    /// kept waiting for a mission after the server was restarted during one, or after a
    /// pause longer than <see cref="MissionStaleTimeout"/>. monitorRequests.sqf answers
    /// "mission" with <c>put mission</c>, which starts the normal loading chain.
    /// </summary>
    private void RequestMissingMission(DateTime nowUtc)
    {
        if (Mission != null || nowUtc - _missionRequestedUtc < MissionRequestInterval) return;
        _missionRequestedUtc = nowUtc;
        _log.LogInformation("Frames received without a mission; asking the game for it");
        EnqueueRequest(new ExtensionRequest { Command = "mission", Client = "server", Data = [] });
    }

    // ── Live state ──────────────────────────────────────────────────────────

    public Mission?  Mission  { get; private set; }
    public WorldInfo? World   { get; private set; }
    public GameTime? GameTime { get; private set; }
    public ServerSettings Settings { get; private set; } = new();

    public event Action<ServerSettings>? OnSettingsChanged;

    private readonly ConcurrentDictionary<string, Group>   _groups   = new();
    private readonly ConcurrentDictionary<string, Unit>    _units    = new();
    private readonly ConcurrentDictionary<string, Vehicle> _vehicles = new();
    private readonly ConcurrentDictionary<string, ActiveLaze> _lazes = new();

    private readonly ConcurrentQueue<FiredEvent>  _fired  = new();
    private readonly ConcurrentQueue<KilledEvent> _killed = new();

    // ── Dead unit tracking ──────────────────────────────────────────────────
    private readonly HashSet<string> _deadUnits = [];     // unit IDs that have been killed
    private readonly object _deadUnitsLock = new();       // lock for thread-safe modifications

    // ── Map geometry ─────────────────────────────────────────────────────────

    private readonly object              _geoLock  = new();
    private readonly List<Road>          _roads     = [];
    private readonly List<TreePoint>     _trees     = [];
    private readonly List<ForestCell>    _forests   = [];
    private readonly List<MapLocation>   _locations = [];
    private readonly List<MapStructure>  _structures = [];
    private readonly List<ElevationCell> _elevations = [];
    private double                       _forestSampleSize;
    private double                       _elevationSampleSize = 200.0;

    // ── Pending requests: backend → extension → game ─────────────────────────

    private readonly ConcurrentQueue<ExtensionRequest> _requests = new();

    // ── Export status ─────────────────────────────────────────────────────────

    private ExportStatus _exportStatus = new();
    private readonly object _exportStatusLock = new();
    private const int ExportBroadcastInterval = 50; // broadcast every N items

    public ExportStatus GetExportStatus() { lock (_exportStatusLock) return new ExportStatus { Phase = _exportStatus.Phase, RoadCount = _exportStatus.RoadCount, RoadsComplete = _exportStatus.RoadsComplete, TreeCount = _exportStatus.TreeCount, TreesComplete = _exportStatus.TreesComplete, ForestCount = _exportStatus.ForestCount, ForestsComplete = _exportStatus.ForestsComplete, LocationCount = _exportStatus.LocationCount, LocationsComplete = _exportStatus.LocationsComplete, StructureCount = _exportStatus.StructureCount, StructuresComplete = _exportStatus.StructuresComplete, ElevationCount = _exportStatus.ElevationCount, ElevationsComplete = _exportStatus.ElevationsComplete }; }

    // ── Events fired when state changes ─────────────────────────────────────

    public event Action<GameFrame>?          OnFrame;
    public event Action<FiredEvent>?         OnFired;
    public event Action<FiredImpactEvent>?   OnFiredImpact;
    public event Action<KilledEvent>?        OnKilled;
    public event Action<WorldInfo>?          OnWorldInfo;
    public event Action<List<Road>>?         OnRoadsComplete;
    public event Action<ForestsData>?        OnForestsComplete;
    public event Action<List<MapLocation>>?  OnLocationsComplete;
    public event Action<List<MapStructure>>?  OnStructuresComplete;
    public event Action<ElevationsData>?      OnElevationsComplete;
    public event Action<ExportStatus>?        OnExportStatus;

    // ── PUT handlers (called by the extension endpoint) ──────────────────────

    public void PutMission(string name, string author, string world,
                           string desc, bool isMulti, string player, string steamId, bool reportsMissionEnd)
    {
        Mission = new Mission
        {
            Name = name, Author = author, World = world,
            Description = desc, IsMulti = isMulti,
            Player = player, SteamId = steamId
        };
        _reportsMissionEnd = reportsMissionEnd;
        _lastFrameUtc = DateTime.UtcNow; // a fresh mission is live; frames keep it alive
        // New mission — clear old state including geometry
        _groups.Clear(); _units.Clear(); _vehicles.Clear(); _lazes.Clear();
        lock (_deadUnitsLock) { _deadUnits.Clear(); }
        lock (_geoLock) { _roads.Clear(); _trees.Clear(); _forests.Clear(); _locations.Clear(); _structures.Clear(); _elevations.Clear(); }
        lock (_exportStatusLock) { _exportStatus = new ExportStatus { Phase = "exporting" }; }
        OnExportStatus?.Invoke(GetExportStatus());
        World = null;
        // Ask the game for its world info (cheap config read in getWorld.sqf).
        // PutWorldInfo() then loads geometry from the disk cache when available
        // and only queues the heavy Arma exports for data that isn't cached yet.
        EnqueueRequest(new ExtensionRequest { Command = "world", Client = "server", Data = [] });
    }

    public void PutTime(int year, int month, int day, int hour, int minute)
    {
        GameTime = new GameTime { Year = year, Month = month, Day = day, Hour = hour, Minute = minute };
    }

    public void PutGroup(string id, string leaderId, string name, double wpX, double wpY, string wpType = "")
    {
        _groups[id] = new Group { Id = id, LeaderId = leaderId, Name = name, WpX = wpX, WpY = wpY, WpType = wpType };
    }

    public void PutUnit(string id, string groupId, string leaderId, string vehicleId,
                        string playerName, string sessionId, string steamId,
                        string name, string faction, string side, string team, string type,
                        string rank, bool isActivePlayer, bool hasMediKit,
                        string wpPrimary, string wpSecondary, string wpHandgun)
    {
        var existing = _units.GetValueOrDefault(id) ?? new Unit { Id = id, LastFrame = _frameNumber };
        existing.GroupId = groupId; existing.LeaderId = leaderId; existing.VehicleId = vehicleId;
        existing.PlayerName = playerName; existing.SessionId = sessionId; existing.SteamId = steamId;
        existing.Name = name; existing.Faction = faction; existing.Side = side;
        existing.Team = team; existing.Type = type; existing.Rank = rank;
        existing.IsActivePlayer = isActivePlayer;
        existing.HasMediKit = hasMediKit;
        existing.WeaponPrimary = wpPrimary; existing.WeaponSecondary = wpSecondary;
        existing.WeaponHandgun = wpHandgun;
        _units[id] = existing;
    }

    public void PutVehicle(string id, string cls, List<CrewMember> crew)
    {
        var existing = _vehicles.GetValueOrDefault(id) ?? new Vehicle { Id = id, LastFrame = _frameNumber };
        existing.Class = cls; existing.Crew = crew;
        _vehicles[id] = existing;
    }

    public void PutUpdateUnit(string id, string groupId, string vehicleId,
                              double x, double y, double z, double dir, double speed,
                              double laserX, double laserY, bool laserActive, double lastKnownAge)
    {
        if (_units.TryGetValue(id, out var u))
        {
            u.GroupId = groupId; u.VehicleId = vehicleId;
            u.PosX = x; u.PosY = y; u.PosZ = z;
            u.Dir = dir; u.Speed = speed; u.LastKnownAge = lastKnownAge;
            u.LastFrame = _frameNumber; u.HasPosition = true;
        }

        if (laserActive)
        {
            _lazes[id] = new ActiveLaze { UnitId = id, PosX = laserX, PosY = laserY };
        }
        else
        {
            _lazes.TryRemove(id, out _);
        }
    }

    public void PutUpdateVehicle(string id, double x, double y, double z, double dir, double speed, double lastKnownAge)
    {
        if (_vehicles.TryGetValue(id, out var v))
        {
            v.PosX = x; v.PosY = y; v.PosZ = z;
            v.Dir = dir; v.Speed = speed; v.LastKnownAge = lastKnownAge;
            v.LastFrame = _frameNumber; v.HasPosition = true;
        }
    }

    // ── Units that left the player's view ────────────────────────────────────
    // The game has no "unit gone" message. getUpdates.sqf reports every tracked unit
    // and vehicle in every frame, so one that is missing is hidden by the visibility
    // settings (fog of war) or was deleted by the mission. Until 1.2.1 those stayed on
    // the map forever, frozen at their last position.

    /// <summary>
    /// Frames a unit or vehicle may be missing before it is removed. More than one, so
    /// a single failed HTTP call doesn't make a marker blink (3 frames ≈ 0.75 s at the
    /// default 0.25 s update interval).
    /// </summary>
    private const int MaxMissedFrames = 3;

    /// <summary>
    /// True when the memory time of a contact at its last known position is over. The game
    /// normally stops sending such a contact itself. This is the safety net for when its
    /// visibility loop (monitorScope.sqf) is delayed on a busy client while positions keep coming.
    /// </summary>
    private static bool IsExpiredContact(double lastKnownAge) => lastKnownAge >= 1;

    /// <summary>Number of the frame being received; advanced by every <c>put updateend</c>.</summary>
    private long _frameNumber;

    /// <summary>
    /// Ends the current frame (<c>put updateend</c>): removes units and vehicles the game
    /// stopped reporting, then broadcasts the snapshot to all browsers.
    /// </summary>
    public void PutUpdateEnd()
    {
        _lastFrameUtc = DateTime.UtcNow; // keeps the mission alive (see ExpireStaleMission)
        RequestMissingMission(_lastFrameUtc);

        foreach (var (id, unit) in _units)
        {
            if (_frameNumber - unit.LastFrame < MaxMissedFrames) continue;
            _units.TryRemove(id, out _);
            _lazes.TryRemove(id, out _);
        }
        foreach (var (id, vehicle) in _vehicles)
        {
            if (_frameNumber - vehicle.LastFrame >= MaxMissedFrames) _vehicles.TryRemove(id, out _);
        }
        _frameNumber++;

        // Build snapshot and broadcast
        var frame = BuildFrame();
        OnFrame?.Invoke(frame);
    }

    // ── Duplicate "fired" guard ──────────────────────────────────────────────
    // Live tests (Malden, 2026-11-22) still showed two Recent Shots entries per
    // shot: older addon builds (e.g. the Workshop PBO) attach both a FiredMan and a
    // Fired handler to each unit, and both report the same projectile within the
    // same game frame. The server drops the second report, so the feed is correct
    // whichever PBO is loaded.

    /// <summary>Window in which an identical report of the same projectile is a duplicate.</summary>
    private static readonly TimeSpan FiredDuplicateWindow = TimeSpan.FromMilliseconds(250);
    /// <summary>
    /// Shorter window when the projectile id is missing (null projectile): both
    /// handlers report in the same frame (a few ms apart), while even a minigun
    /// fires its next round more than ~10 ms later and gets its own projectile id.
    /// </summary>
    private static readonly TimeSpan FiredDuplicateWindowNoProjectile = TimeSpan.FromMilliseconds(40);
    private readonly object _firedDedupeLock = new();
    /// <summary>Last arrival time (UTC) per fired key; pruned after 2 s.</summary>
    private readonly Dictionary<string, DateTime> _recentFiredKeys = new();

    /// <summary>
    /// True when this report repeats one received moments ago for the same
    /// shooter, weapon, ammo and projectile. Side effect: records the key.
    /// </summary>
    /// <param name="projectile">Arma's string form of the projectile object
    /// (unique per live projectile), or empty / "&lt;NULL-object&gt;".</param>
    private bool IsDuplicateFired(string unitId, string vehicleId, string weapon, string muzzle, string ammo, string projectile)
    {
        var hasProjectile = !string.IsNullOrWhiteSpace(projectile) && !projectile.Contains("NULL", StringComparison.OrdinalIgnoreCase);
        // vehicleId is left out on purpose: the handlers may disagree on it, while
        // shooter + weapon + ammo + projectile already identify the round.
        _ = vehicleId;
        var key = $"{unitId}|{weapon}|{muzzle}|{ammo}|{(hasProjectile ? projectile : "")}";
        var window = hasProjectile ? FiredDuplicateWindow : FiredDuplicateWindowNoProjectile;
        var now = DateTime.UtcNow;
        lock (_firedDedupeLock)
        {
            if (_recentFiredKeys.Count > 256)
            {
                foreach (var stale in _recentFiredKeys.Where(kv => now - kv.Value > TimeSpan.FromSeconds(2)).Select(kv => kv.Key).ToList())
                    _recentFiredKeys.Remove(stale);
            }
            var duplicate = _recentFiredKeys.TryGetValue(key, out var last) && now - last <= window;
            _recentFiredKeys[key] = now;
            return duplicate;
        }
    }

    /// <summary>
    /// Stores and broadcasts a fired event (SignalR "Fired"), unless it duplicates
    /// a report of the same projectile received moments earlier.
    /// </summary>
    public void PutFired(string unitId, string vehicleId, string weapon,
                         string muzzle, string mode, string ammo, string magazine, string projectile,
                         double targetX, double targetY, string targetSource, string targetEntityId, bool targetAmbiguous,
                         double fireDir)
    {
        if (IsDuplicateFired(unitId, vehicleId, weapon, muzzle, ammo, projectile)) return;

        var e = new FiredEvent
        {
            UnitId = unitId, VehicleId = vehicleId, Weapon = weapon,
            Muzzle = muzzle, Mode = mode, Ammo = ammo,
            Magazine = magazine, Projectile = projectile,
            TargetX = string.IsNullOrWhiteSpace(targetSource) ? null : targetX,
            TargetY = string.IsNullOrWhiteSpace(targetSource) ? null : targetY,
            TargetSource = targetSource,
            TargetEntityId = targetEntityId,
            TargetAmbiguous = targetAmbiguous,
            FireDir = fireDir,
        };
        _fired.Enqueue(e);
        OnFired?.Invoke(e);
    }

    public void PutFiredImpact(string unitId, string vehicleId, string weapon, string muzzle,
                                double impactX, double impactY, double tof)
    {
        var e = new FiredImpactEvent
        {
            UnitId = unitId, VehicleId = vehicleId, Weapon = weapon, Muzzle = muzzle,
            ImpactX = impactX, ImpactY = impactY, TimeOfFlight = tof,
        };
        OnFiredImpact?.Invoke(e);
    }

    public void PutKilled(string victim, string killer, string instigator)
    {
        var victimId = ResolveUnitId(victim);
        var killerId = ResolveUnitId(killer);
        var instigatorId = ResolveUnitId(instigator);

        var e = new KilledEvent
        {
            Victim = ResolveUnitDisplayName(victim, victimId),
            Killer = ResolveUnitDisplayName(killer, killerId),
            Instigator = ResolveUnitDisplayName(instigator, instigatorId)
        };
        _killed.Enqueue(e);
        OnKilled?.Invoke(e);

        if (string.IsNullOrWhiteSpace(victimId))
        {
            return;
        }

        // Track dead unit so it's filtered from the map frame
        lock (_deadUnitsLock)
        {
            _deadUnits.Add(victimId);
        }

        // Remove the dead unit from state immediately
        _units.TryRemove(victimId, out _);
        _lazes.TryRemove(victimId, out _);

        HashSet<string> deadUnitSnapshot;
        lock (_deadUnitsLock)
        {
            deadUnitSnapshot = [.._deadUnits];
        }

        // Remove vehicles whose crews are entirely dead
        var vehiclesToRemove = new List<string>();
        foreach (var kvp in _vehicles)
        {
            var vehicle = kvp.Value;
            // Remove vehicle if all crew members are dead
            if (vehicle.Crew.Count > 0 && vehicle.Crew.All(cm => deadUnitSnapshot.Contains(cm.UnitId)))
            {
                vehiclesToRemove.Add(kvp.Key);
            }
        }
        foreach (var vehicleId in vehiclesToRemove)
        {
            _vehicles.TryRemove(vehicleId, out _);
        }
    }

    // ── World / geometry PUT handlers ────────────────────────────────────────

    /// <summary>
    /// Minimum in-game forest level that counts as forest when no Athena Desktop
    /// cache is available. <c>getForests.sqf</c> levels are tree counts within a
    /// 75 m radius per 150 m cell: 1 = ≥1 tree, 2 = ≥5, 3 = ≥15. Level 1 marked
    /// almost every cell with a single tree as forest (far denser than Web2 / Bus
    /// Desktop, owner report on Malden), so only 2 (light) and 3 (heavy) are kept,
    /// matching Bus's two forest levels.
    /// </summary>
    private const int MinInGameForestLevel = 2;

    /// <summary>
    /// Chooses the forest data shown to the frontend for a world:
    /// 1. Athena Desktop's <c>Forests.txt</c> (Bus-exact 16 m cells, identical to
    ///    Athena Web 2) when the Desktop cache has the world;
    /// 2. otherwise AR's own in-game sampling, without level-1 cells.
    /// The raw in-game export stays in AR's MapCache unchanged; this runs on load.
    /// </summary>
    /// <param name="worldName">Arma world name.</param>
    /// <param name="worldSize">World size in metres (for the Desktop Y-flip).</param>
    /// <param name="exported">AR's in-game forest export (from MapCache or a fresh export).</param>
    private ForestsData ResolveDisplayForests(string worldName, double worldSize, ForestsData exported)
    {
        var desktop = _staticCache.LoadDesktopForests(worldName, worldSize);
        if (desktop != null) return desktop;
        return new ForestsData
        {
            SampleSize = exported.SampleSize,
            Cells = exported.Cells.Where(c => c.Level >= MinInGameForestLevel).ToList(),
        };
    }

    public void PutWorldInfo(string nameDisplay, string nameWorld, string author,
        double sizeWorld, double forestMin, double offsetX, double offsetY,
        double centerX, double centerY)
    {
        World = new WorldInfo
        {
            NameDisplay = nameDisplay, NameWorld = nameWorld, Author = author,
            Size        = sizeWorld,  ForestMin = forestMin,
            OffsetX     = offsetX,    OffsetY   = offsetY,
            CenterX     = centerX,    CenterY   = centerY,
        };
        OnWorldInfo?.Invoke(World);

        lock (_geoLock) { _roads.Clear(); _trees.Clear(); _forests.Clear(); _locations.Clear(); _structures.Clear(); _elevations.Clear(); }

        // Save last world name so it auto-loads on next backend start
        _cache.SaveLastWorld(nameWorld);

        // ── Check disk cache first — skip Arma exports if map was already exported ──
        if (_cache.HasCache(nameWorld))
        {
            var cachedRoads     = _cache.LoadRoads(nameWorld);
            var cachedForests   = ResolveDisplayForests(nameWorld, sizeWorld, _cache.LoadForests(nameWorld));
            var cachedLocations = _cache.LoadLocations(nameWorld);
            bool hasTrees = _cache.HasTreesCache(nameWorld);
            var cachedTrees = hasTrees ? _cache.LoadTrees(nameWorld) : [];

            bool hasStructures = _cache.HasStructuresCache(nameWorld);
            bool hasElevations = _cache.HasElevationsCache(nameWorld);
            var cachedStructures = hasStructures ? _cache.LoadStructures(nameWorld) : [];
            var cachedElevations = hasElevations ? _cache.LoadElevations(nameWorld) : new ElevationsData();

            lock (_geoLock)
            {
                _roads.AddRange(cachedRoads);
                _trees.AddRange(cachedTrees);
                _forests.AddRange(cachedForests.Cells);
                _locations.AddRange(cachedLocations);
                _structures.AddRange(cachedStructures);
                _elevations.AddRange(cachedElevations.Cells);
                _forestSampleSize = cachedForests.SampleSize;
                if (cachedElevations.SampleSize > 0) _elevationSampleSize = cachedElevations.SampleSize;
            }

            // Mark export as loaded from cache
            lock (_exportStatusLock)
            {
                _exportStatus = new ExportStatus
                {
                    Phase = (hasTrees && hasStructures && hasElevations) ? "cached" : "exporting",
                    RoadCount = cachedRoads.Count, RoadsComplete = true,
                    TreeCount = cachedTrees.Count, TreesComplete = hasTrees,
                    ForestCount = cachedForests.Cells.Count, ForestsComplete = true,
                    LocationCount = cachedLocations.Count, LocationsComplete = true,
                    StructureCount = cachedStructures.Count, StructuresComplete = hasStructures,
                    ElevationCount = cachedElevations.Cells.Count, ElevationsComplete = hasElevations,
                };
            }
            OnExportStatus?.Invoke(GetExportStatus());

            // Broadcast cached data to all connected frontends
            OnRoadsComplete?.Invoke(cachedRoads);
            if (hasTrees)
            {
                _log.LogInformation("Loaded {Count} cached trees for '{World}'", cachedTrees.Count, nameWorld);
            }
            OnForestsComplete?.Invoke(cachedForests);
            OnLocationsComplete?.Invoke(cachedLocations);
            if (hasStructures) OnStructuresComplete?.Invoke(cachedStructures);
            if (hasElevations) OnElevationsComplete?.Invoke(cachedElevations);

            // Queue any missing exports from Arma
            if (!hasTrees)
            {
                var tr = Math.Sqrt(2) * (sizeWorld / 2.0) * 1.10;
                EnqueueRequest(new ExtensionRequest
                {
                    Command = "trees", Client = "server",
                    Data    = new List<object> { 0.0, centerX, centerY, tr }
                });
            }
            if (!hasStructures)
            {
                var sr = Math.Sqrt(2) * (sizeWorld / 2.0) * 1.05;
                EnqueueRequest(new ExtensionRequest
                {
                    Command = "structures", Client = "server",
                    Data    = new List<object> { 0.0, centerX, centerY, sr }
                });
            }
            if (!hasElevations)
            {
                _elevationSampleSize = 200.0;
                EnqueueRequest(new ExtensionRequest
                {
                    Command = "elevations", Client = "server",
                    Data    = new List<object> { 0.0, 0.0, 0.0, sizeWorld, sizeWorld, _elevationSampleSize }
                });
            }
            return;
        }

        // No cache — queue Arma exports
        double half         = sizeWorld / 2.0;
        double roadRadius   = Math.Sqrt(2) * half * 1.10;
        double sampleSize   = 150.0;
        double sampleRadius = sampleSize / 2.0;
        _forestSampleSize = sampleSize;

        double elevSampleSize = 200.0;
        _elevationSampleSize  = elevSampleSize;

        double structRadius = Math.Sqrt(2) * half * 1.05;

        EnqueueRequest(new ExtensionRequest
        {
            Command = "roads", Client = "server",
            Data    = new List<object> { 0.0, half, half, roadRadius }
        });
        EnqueueRequest(new ExtensionRequest
        {
            Command = "trees", Client = "server",
            Data    = new List<object> { 0.0, centerX, centerY, roadRadius }
        });
        EnqueueRequest(new ExtensionRequest
        {
            Command = "forests", Client = "server",
            Data    = new List<object> { 0.0, 0.0, 0.0, sizeWorld, sizeWorld,
                                         sampleSize, sampleRadius, 1.0, 5.0, 15.0 }
        });
        EnqueueRequest(new ExtensionRequest
        {
            Command = "locations", Client = "server",
            Data    = new List<object>()
        });
        EnqueueRequest(new ExtensionRequest
        {
            Command = "structures", Client = "server",
            Data    = new List<object> { 0.0, centerX, centerY, structRadius }
        });
        EnqueueRequest(new ExtensionRequest
        {
            Command = "elevations", Client = "server",
            Data    = new List<object> { 0.0, 0.0, 0.0, sizeWorld, sizeWorld, elevSampleSize }
        });

        // Mark export as started
        lock (_exportStatusLock) { _exportStatus = new ExportStatus { Phase = "exporting" }; }
        OnExportStatus?.Invoke(GetExportStatus());
    }

    public void PutRoad(string id, string type, bool foot, bool bridge,
        double posX, double posY,
        double beg1X, double beg1Y, double end2X, double end2Y,
        double width, double length, double dir)
    {
        int count;
        lock (_geoLock)
        {
            _roads.Add(new Road
            {
                Id = id, Type = type, Foot = foot, Bridge = bridge,
                PosX = posX, PosY = posY,
                Beg1X = beg1X, Beg1Y = beg1Y, End2X = end2X, End2Y = end2Y,
                Width = width, Length = length, Dir = dir
            });
            count = _roads.Count;
        }
        if (count % ExportBroadcastInterval == 0)
        {
            lock (_exportStatusLock) { _exportStatus.RoadCount = count; }
            OnExportStatus?.Invoke(GetExportStatus());
        }
    }

    public void PutRoadsComplete()
    {
        List<Road> snapshot;
        lock (_geoLock) snapshot = [.._roads];
        lock (_exportStatusLock)
        {
            _exportStatus.RoadCount = snapshot.Count;
            _exportStatus.RoadsComplete = true;
            CheckAllExportsComplete();
        }
        OnExportStatus?.Invoke(GetExportStatus());
        if (World != null) _cache.SaveRoads(World.NameWorld, snapshot);
        OnRoadsComplete?.Invoke(snapshot);
    }

    public void PutForestCell(double x, double y, int level)
    {
        if (level <= 0) return;   // level 0 = no trees; skip
        int count;
        lock (_geoLock)
        {
            _forests.Add(new ForestCell { X = x, Y = y, Level = level });
            count = _forests.Count;
        }
        if (count % ExportBroadcastInterval == 0)
        {
            lock (_exportStatusLock) { _exportStatus.ForestCount = count; }
            OnExportStatus?.Invoke(GetExportStatus());
        }
    }

    public void PutTreePoint(double x, double y, string model)
    {
        int count;
        lock (_geoLock)
        {
            _trees.Add(new TreePoint { X = x, Y = y, Model = model });
            count = _trees.Count;
        }
        if (count % ExportBroadcastInterval == 0)
        {
            lock (_exportStatusLock) { _exportStatus.TreeCount = count; }
            OnExportStatus?.Invoke(GetExportStatus());
        }
    }

    /// <summary>
    /// Parses a batch of tree positions from a semicolon-delimited string: "x1,y1;x2,y2;..."
    /// </summary>
    public void PutTreeBatch(string batch)
    {
        if (string.IsNullOrWhiteSpace(batch)) return;

        var entries = batch.Split(';', StringSplitOptions.RemoveEmptyEntries);
        var points = new List<TreePoint>(entries.Length);

        foreach (var entry in entries)
        {
            var sep = entry.IndexOf(',');
            if (sep < 0) continue;

            if (double.TryParse(entry.AsSpan(0, sep), System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out var x) &&
                double.TryParse(entry.AsSpan(sep + 1), System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out var y))
            {
                points.Add(new TreePoint { X = x, Y = y });
            }
        }

        if (points.Count == 0) return;

        int count;
        lock (_geoLock)
        {
            _trees.AddRange(points);
            count = _trees.Count;
        }
        lock (_exportStatusLock) { _exportStatus.TreeCount = count; }
        OnExportStatus?.Invoke(GetExportStatus());
    }

    public void PutTreesComplete()
    {
        List<TreePoint> snapshot;
        lock (_geoLock) snapshot = [.._trees];
        lock (_exportStatusLock)
        {
            _exportStatus.TreeCount = snapshot.Count;
            _exportStatus.TreesComplete = true;
            CheckAllExportsComplete();
        }
        OnExportStatus?.Invoke(GetExportStatus());
        if (World != null) _cache.SaveTrees(World.NameWorld, snapshot);
        _log.LogInformation("Tree export complete: {Count} tree points", snapshot.Count);
    }

    public void PutForestsComplete()
    {
        List<ForestCell> snapshot;
        lock (_geoLock) snapshot = [.._forests];
        lock (_exportStatusLock)
        {
            _exportStatus.ForestCount = snapshot.Count;
            _exportStatus.ForestsComplete = true;
            CheckAllExportsComplete();
        }
        OnExportStatus?.Invoke(GetExportStatus());
        var data = new ForestsData { SampleSize = _forestSampleSize, Cells = snapshot };
        if (World == null) { OnForestsComplete?.Invoke(data); return; }
        // Cache the raw export; show the resolved data (Desktop 16 m cells or filtered levels).
        _cache.SaveForests(World.NameWorld, data);
        var display = ResolveDisplayForests(World.NameWorld, World.Size, data);
        lock (_geoLock)
        {
            _forests.Clear();
            _forests.AddRange(display.Cells);
            _forestSampleSize = display.SampleSize;
        }
        OnForestsComplete?.Invoke(display);
    }

    public void PutLocation(string type, string name, double posX, double posY,
        double dir, double sizeX, double sizeY)
    {
        int count;
        lock (_geoLock)
        {
            _locations.Add(new MapLocation
            {
                Type = type, Name = name,
                PosX = posX, PosY = posY,
                Dir  = dir,  SizeX = sizeX, SizeY = sizeY
            });
            count = _locations.Count;
        }
        if (count % ExportBroadcastInterval == 0)
        {
            lock (_exportStatusLock) { _exportStatus.LocationCount = count; }
            OnExportStatus?.Invoke(GetExportStatus());
        }
    }

    public void PutLocationsComplete()
    {
        List<MapLocation> snapshot;
        lock (_geoLock) snapshot = [.._locations];
        lock (_exportStatusLock)
        {
            _exportStatus.LocationCount = snapshot.Count;
            _exportStatus.LocationsComplete = true;
            CheckAllExportsComplete();
        }
        OnExportStatus?.Invoke(GetExportStatus());
        if (World != null) _cache.SaveLocations(World.NameWorld, snapshot);
        OnLocationsComplete?.Invoke(snapshot);
    }

    public void PutStructure(string id, string type, string model,
        double posX, double posY, double dir,
        double width, double length, double height)
    {
        int count;
        lock (_geoLock)
        {
            _structures.Add(new MapStructure
            {
                Id = id, Type = type, Model = model,
                PosX = posX, PosY = posY, Dir = dir,
                Width = width, Length = length, Height = height
            });
            count = _structures.Count;
        }
        if (count % ExportBroadcastInterval == 0)
        {
            lock (_exportStatusLock) { _exportStatus.StructureCount = count; }
            OnExportStatus?.Invoke(GetExportStatus());
        }
    }

    public void PutStructuresComplete()
    {
        List<MapStructure> snapshot;
        lock (_geoLock) snapshot = [.._structures];
        lock (_exportStatusLock)
        {
            _exportStatus.StructureCount = snapshot.Count;
            _exportStatus.StructuresComplete = true;
            CheckAllExportsComplete();
        }
        OnExportStatus?.Invoke(GetExportStatus());
        if (World != null) _cache.SaveStructures(World.NameWorld, snapshot);
        OnStructuresComplete?.Invoke(snapshot);
    }

    public void PutElevation(double x, double y, double z)
    {
        int count;
        lock (_geoLock)
        {
            _elevations.Add(new ElevationCell { X = x, Y = y, Z = z });
            count = _elevations.Count;
        }
        if (count % ExportBroadcastInterval == 0)
        {
            lock (_exportStatusLock) { _exportStatus.ElevationCount = count; }
            OnExportStatus?.Invoke(GetExportStatus());
        }
    }

    public void PutElevationsComplete()
    {
        ElevationsData data;
        lock (_geoLock)
            data = new ElevationsData
            {
                SampleSize = _elevationSampleSize,
                WorldSize  = World?.Size ?? 0,
                Cells      = [.._elevations]
            };
        lock (_exportStatusLock)
        {
            _exportStatus.ElevationCount = data.Cells.Count;
            _exportStatus.ElevationsComplete = true;
            CheckAllExportsComplete();
        }
        OnExportStatus?.Invoke(GetExportStatus());
        if (World != null) _cache.SaveElevations(World.NameWorld, data);
        OnElevationsComplete?.Invoke(data);
    }

    /// <summary>Must be called while holding _exportStatusLock.</summary>
    private void CheckAllExportsComplete()
    {
        if (_exportStatus.RoadsComplete && _exportStatus.TreesComplete && _exportStatus.ForestsComplete
            && _exportStatus.LocationsComplete && _exportStatus.StructuresComplete
            && _exportStatus.ElevationsComplete)
            _exportStatus.Phase = "complete";
    }

    // Accessors so AthenaHub can send stored geometry to freshly-connected clients
    public List<Road>           GetRoads()      { lock (_geoLock) return [.._roads];     }
    public List<TreePoint>      GetTrees()      { lock (_geoLock) return [.._trees];     }
    public ForestsData           GetForests()    { lock (_geoLock) return new ForestsData { SampleSize = _forestSampleSize, Cells = [.._forests] }; }
    public List<MapLocation>     GetLocations()  { lock (_geoLock) return [.._locations]; }
    public List<MapStructure>    GetStructures()  { lock (_geoLock) return [.._structures]; }
    public ElevationsData        GetElevations()  { lock (_geoLock) return new ElevationsData { SampleSize = _elevationSampleSize, WorldSize = World?.Size ?? 0, Cells = [.._elevations] }; }

    // ── Request queue ────────────────────────────────────────────────────────

    public void EnqueueRequest(ExtensionRequest req) => _requests.Enqueue(req);

    public bool TryDequeueRequest(out ExtensionRequest? req) => _requests.TryDequeue(out req);

    public int PendingRequestCount => _requests.Count;

    // Frontend-triggered re-export: force a fresh world export cycle and clear stale cache/state.
    public void RequestWorldReexport()
    {
        var worldName = World?.NameWorld;

        lock (_geoLock)
        {
            _roads.Clear();
            _trees.Clear();
            _forests.Clear();
            _locations.Clear();
            _structures.Clear();
            _elevations.Clear();
        }

        lock (_exportStatusLock)
        {
            _exportStatus = new ExportStatus { Phase = "exporting" };
        }
        OnExportStatus?.Invoke(GetExportStatus());

        if (!string.IsNullOrWhiteSpace(worldName))
        {
            _cache.ClearWorldCache(worldName);
        }

        EnqueueRequest(new ExtensionRequest { Command = "world", Client = "server", Data = [] });
    }

    // ── Server settings ────────────────────────────────────────────────────

    public void UpdateSettings(ServerSettings settings)
    {
        Settings = settings;
        OnSettingsChanged?.Invoke(settings);
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    private static string NormalizeLookupToken(string raw) => raw.Trim();

    private string ResolveUnitId(string raw)
    {
        var token = NormalizeLookupToken(raw);
        if (string.IsNullOrWhiteSpace(token)) return "";

        if (_units.ContainsKey(token)) return token;

        // Backward compatibility: older SQF sent names in killed events.
        foreach (var unit in _units.Values)
        {
            if (string.Equals(unit.Name, token, StringComparison.OrdinalIgnoreCase)
                || string.Equals(unit.PlayerName, token, StringComparison.OrdinalIgnoreCase))
            {
                return unit.Id;
            }
        }

        return "";
    }

    private string ResolveUnitDisplayName(string raw, string resolvedUnitId)
    {
        if (!string.IsNullOrWhiteSpace(resolvedUnitId) && _units.TryGetValue(resolvedUnitId, out var resolved))
        {
            return string.IsNullOrWhiteSpace(resolved.PlayerName) ? resolved.Name : resolved.PlayerName;
        }

        // The player's own kills are reported even when the victim is hidden by the
        // visibility settings; the server then only has its net id ("2:345"), which
        // means nothing to a reader.
        var token = NormalizeLookupToken(raw);
        return NetIdPattern.IsMatch(token) ? "Unknown unit" : token;
    }

    /// <summary>Arma network id as returned by <c>BIS_fnc_netID</c>: "owner:number".</summary>
    private static readonly System.Text.RegularExpressions.Regex NetIdPattern = new(@"^\d+:\d+$");

    private GameFrame BuildFrame()
    {
        // Filter out dead units and build group/waypoint state accounting for deaths
        var liveUnits = new Dictionary<string, Unit>();
        var liveVehicles = new Dictionary<string, Vehicle>();

        // Copy over live units (not in dead units list)
        lock (_deadUnitsLock)
        {
            foreach (var kvp in _units)
            {
                // Without a position the marker would sit in the map's south-west corner.
                if (kvp.Value.HasPosition && !IsExpiredContact(kvp.Value.LastKnownAge) && !_deadUnits.Contains(kvp.Key))
                {
                    liveUnits[kvp.Key] = kvp.Value;
                }
            }
        }

        var vehicleIdsWithLiveOccupants = new HashSet<string>(
            liveUnits.Values
                .Select(u => u.VehicleId)
                .Where(id => !string.IsNullOrWhiteSpace(id))
        );

        // Copy live vehicles (those whose crew still has living members)
        foreach (var kvp in _vehicles)
        {
            var veh = kvp.Value;
            if (!veh.HasPosition || IsExpiredContact(veh.LastKnownAge)) continue;
            bool hasLiveCrewFromUnits = vehicleIdsWithLiveOccupants.Contains(veh.Id);
            bool hasLiveCrewFromCrewList = veh.Crew.Count > 0 && veh.Crew.Any(cm => liveUnits.ContainsKey(cm.UnitId));
            bool hasLiveCrew = hasLiveCrewFromUnits || hasLiveCrewFromCrewList;
            if (hasLiveCrew)
            {
                liveVehicles[kvp.Key] = veh;
            }
        }

        // Build groups. Groups without living, visible members are left out: they have
        // no marker, but would still be counted in the sidebar.
        var liveGroupIds = liveUnits.Values.Select(u => u.GroupId).ToHashSet();
        var liveGroups = new Dictionary<string, Group>();
        foreach (var kvp in _groups)
        {
            if (!liveGroupIds.Contains(kvp.Key)) continue;
            var grp = new Group
            {
                Id = kvp.Value.Id,
                LeaderId = kvp.Value.LeaderId,
                Name = kvp.Value.Name,
                WpX = kvp.Value.WpX,
                WpY = kvp.Value.WpY,
                WpType = kvp.Value.WpType
            };
            liveGroups[kvp.Key] = grp;
        }

        var liveLazes = _lazes.Values
            .Where(l => liveUnits.ContainsKey(l.UnitId))
            .Select(l => new ActiveLaze { UnitId = l.UnitId, PosX = l.PosX, PosY = l.PosY })
            .ToList();

        return new GameFrame
        {
            Mission  = Mission,
            World    = World,
            Time     = GameTime,
            Groups   = liveGroups,
            Units    = liveUnits,
            Vehicles = liveVehicles,
            Lazes    = liveLazes,
        };
    }

    public GameFrame GetCurrentFrame() => BuildFrame();

}
