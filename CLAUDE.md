# CLAUDE.md — Athena Remastered

Canonical project context for Claude Code. Consolidated on 2026-11-22 from `.github/copilot-instructions.md`, `README.md`, `CHANGELOG.md` and `docs/`. For *process rules* this file wins. `WORKLOG.md` and `CHANGELOG.md` remain the source of truth for *history*.

---

## RULE #1 — Log every step in WORKLOG.md (non-negotiable)

Every step we take gets logged in `WORKLOG.md` **in the same working batch**: code change, investigation, build, release, doc edit, config change, failed attempt, decision.

- Add entries under `## Timeline`, **newest first**.
- Heading format: `### YYYY-MM-DD — <version or area>: <short title>`.
- Body: bullets covering **what** changed, **why**, **which files** (backtick paths), and **validation** (commands run + results, including failures).
- Investigations that didn't pan out are logged too.
- Open problems: record exact repro steps (map, coordinates, weapon, mission) and keep the backlog at the bottom of `WORKLOG.md` current.

## RULE #2 — Everything in the repo is in English (non-negotiable)

The owner usually types in **Dutch**. The conversation may be in Dutch, but **everything written into the repository is English**: code, identifiers, comments, logs, UI text, commit messages, PR descriptions, release notes, docs and file names.

## RULE #3 — Write for collaborators: comment the code well (non-negotiable)

- **File/module header:** what the file is responsible for and where it sits in the SQF → DLL → backend → frontend pipeline.
- **Functions:** a doc comment (JSDoc/TSDoc, `///` XML docs in C#, a header comment in SQF and C++) with purpose, parameters, return value and side effects.
- **Non-obvious logic:** explain the *why*: SQF argument positions, coordinate transforms, Arma quirks, DLL protocol details, calibration constants (with their source).
- **Magic numbers:** named constants with origin and units.
- When editing existing uncommented code, add comments to the parts we touched. Keep comments accurate.

## RULE #4 — GitHub account separation (critical)

This repo belongs to the owner's **personal** GitHub account **`SgtFoose`**, not the work account that also exists on this machine.

- Commit identity is pinned in the repo-local git config: `user.name = Sgt.Foose`, `user.email = 17387175+SgtFoose@users.noreply.github.com`, `credential.username = SgtFoose`.
- Before every commit, check `git config user.email`. Never override the author.
- Before every push, release or GitHub API call: confirm with the owner and make sure the authenticated account is `SgtFoose`. If anything looks off, stop and ask.
- Never write the work email, the work account name or other work details into any repo file, commit or release note.

---

## Project overview

Athena Remastered (**AR**, `v1.x`) is a remaster of Bus's original Athena Arma 3 second-screen application. It has three components: **Extension** (C++ DLL loaded by Arma 3), **Backend** (ASP.NET Core 9 + SignalR) and **Frontend** (React 19 + Vite + Leaflet).

```
Arma 3 SQF → C++ Extension (callExtension) → Backend REST (POST /api/game/put) → SignalR hub (/hub) → React frontend
```

- **BattlEye:** the custom `AthenaServer_x64.dll` is **not** BattlEye-approved. AR therefore runs only locally or on servers without BattlEye (`-noBE`). See `docs/BATTLEYE_REGISTRATION_AND_RELEASE.md`.
- **Because of the DLL, AR can do more than Athena Web 2:** active lazes, projectile tracking, killed/fired events, server settings.
- Current version: **v1.3.1** (2027-01-02). Workshop id `3687225607`.

## Relationship with Athena Web 2 (Web2)

- Web2 (https://github.com/SgtFoose/Athena-Web-2, local `C:\Athena-Web-2`, `v0.x`) is a separate product. It is client-only: Bus's original relay, no custom DLL, BattlEye-safe.
- **Shared UI core, one-way sync Web2 → AR.** Web2's `ui/src/core/` (map rendering, sidebar, app shell, I-TGT, welcome screen) is the canonical shared UI and gets copied **into** AR. Never copy AR code into Web2's core. The full plan, appConfig contract and capabilities are in Web2's `docs/ui-core-sync.md`.
- **AR-only features live here, in AR:** lazes, projectile tracking, Fire Control, the kill/shot feed. They plug into the shared core through its extension slots (`mapExtensions`, `overlayExtensions`, `pulseUnitIds`, panes `athena-laze` / `athena-projectile`).
- Don't add Web2 artifacts here (`bridge/`, Web2 docs, `0.x` versions).

## Repository layout (flattened 2026-11-22)

```
Backend/              ASP.NET Core 9 server, port 5000 (REST + SignalR /hub, serves wwwroot)
Extension/            C++ DLL source (AthenaServer_x64.dll), CMake
Frontend/             React 19 + Vite 7 UI, dev port 5173
@AthenaRemastered/    Arma 3 mod folder: addons/athena (SQF source), keys/, Server/wwwroot (built UI), mod.cpp, meta.cpp
tools/                helper scripts (e.g. Get-AthenaDllMetadata.ps1)
keys/                 public signing key material
docs/                 BattlEye registration/release docs, TODO, previews
Images/               README screenshots
launch.ps1            start backend + frontend for development
publish.ps1           build the self-contained server + copy the UI into the wwwroot targets
pack-pbo.ps1          pack an addon folder into a PBO
Athena Remastered.sln solution (Backend project)
```

Until 2026-11-22 everything above lived under a nested `AthenaRemastered/` folder, with a duplicate partial `@AthenaRemastered/` at the root. Older docs and commits refer to that layout.

## Commands

```powershell
.\launch.ps1                                   # backend + frontend for development
cd Backend;  dotnet run -c Release             # http://localhost:5000 (needs .NET 9 SDK)
cd Frontend; npm ci; npm run dev               # http://localhost:5173
.\publish.ps1                                  # self-contained server exe + UI copies
```

Arma launch: `-mod=@AthenaRemastered -filePatching -noBE`.

## Data flow details

**Auto-queue chain:**
1. `put mission` → the backend queues `"world"`.
2. The DLL polls `GET /api/game/request` and passes the request to Arma, where `monitorRequests.sqf` dispatches it.
3. `put world` → the backend queues `roads` / `forests` / `locations`.
4. `put *complete` → SignalR broadcast.

**Coordinates:** Arma `[X=East, Y=North]` in metres, origin SW. Leaflet `CRS.Simple`, normalised 0–100: `[lat, lng] = [posY * scale, posX * scale]`, `scale = 100 / worldSize`.

**SQF argument positions** (`put <fn>`):

| fn | Key arguments |
|---|---|
| `world` | [0] nameDisplay, [1] nameWorld, [2] author, [3] sizeWorld, [22] centerX, [23] centerY |
| `road` | [1] id, [2] type, [3] foot, [4] bridge, [9] beg1X, [10] beg1Y, [12] end2X, [13] end2Y, [15] dir, [16] length, [17] width |
| `forest` | [1] **Y**, [2] **X**, [3] level (Y before X) |
| `location` | [0] type, [2] name, [3] sizeX, [4] sizeY, [5] dir, [6] posX, [7] posY |

**SignalR events:** `Frame`, `WorldInfo`, `Roads`, `Forests`, `Locations`, `Structures`, `Elevations`, `ServerSettings`, `ExportStatus`, `Fired`, `FiredImpact`, `Killed`.

**Known DLL fixes already applied:** CRLF trim in `LoadConfig()`; `StripArmaStr()` in `json_builder.h`.

**Server not running (since 1.3.1):** a failed HTTP call blocks Arma for about 2 s, whatever the connect timeout. `Extension/server_monitor.h` therefore checks the server on a background thread, and `put`/`get` return `ERR:SERVER_DOWN` (code 2) at once while it is down.
- `callExtension ["status", []]` → `up`/`down` from memory, free to poll. `["serverpath", []]` → full path of the server EXE. `["ping", []]` only echoes the configured host and port; it does **not** contact the server.
- `init.sqf` waits for `up`; `monitorRequests.sqf` keeps `ATH_serverUp` up to date during the mission; `serverHint.sqf` shows the message.
- A server that hangs: after 3 failed calls the DLL stays `down` for 30 s, doubling up to 5 min; closing the server ends the pause (DLL 2.0.0).
- The DLL only accepts a host on this PC or a private IPv4 address (`Extension/local_host.h`), otherwise `status` returns `badhost` (code 3, DLL 2.0.0).
- Build the DLL with Visual Studio 2022 Build Tools (C++ workload) and `Extension/CMakeLists.txt`; test it with `Extension/test/test_server_down.cpp`. The repo tracks the DLL as `@AthenaRemastered/AthenaServer_x64.zip`.

**Visibility settings (fog of war)**: `ATH_visOwn`, `ATH_visOthers`, `ATH_visWest/East/Guer/Civ` (-1 = as others), `ATH_visSpottedBy`, `ATH_visThreshold`, `ATH_visRange`, `ATH_visMemory`, `ATH_showWest/East/Guer/Civ`; user guide in `docs/MISSION_SETTINGS.md`.
- Order: mission param (`description.ext`) → missionNamespace variable (CBA Addon Options via `initSettings.sqf`, or a script) → default. Read by `Mission/getVisibilitySettings.sqf`.
- Units are filtered **in game**: `monitorScope.sqf` → `Mission/filterVisible.sqf` → `ATHENA_SCOPE_UNITS`. New exporters and event handlers must respect that list and `ATH_frozen` (unit drawn at its last known position), otherwise they leak hidden units.
- `ATH_fnc_VisibilityMode` decides which mode applies to a side. Use it instead of comparing sides yourself.
- The backend removes units and vehicles that miss 3 frames (`GameStateService.PutUpdateEnd`), contacts whose `LastKnownAge` reached 1, and everything on `put missionend` or after 30 s without frames (`ExpireStaleMission`; 30 min while Arma runs on the same PC, because a pause also stops the frames). Frames without a known mission make it ask for the mission again. `extensions/lastKnownFade.tsx` fades by `lastKnownAge`.
- `put settings` (showEast, showGuer, showCiv, visOwn, visOthers, visRange, showWest, visSpottedBy, visThreshold, visWest, visEast, visGuer, visCiv, ownSide) only informs the browser, which is read-only on purpose.

**AR map cache:** `%USERPROFILE%\Documents\AthenaRemastered\MapCache\{world}\` (`roads.json`, `trees.json`, `forests.json`, `locations.json`, `structures.json`, `elevations.json`, plus `last-world.txt`); override with `ATHENA_MAPCACHE_DIR`. `PutWorldInfo()` loads it and only queues exports for missing parts. Before 1.2.0 it lived in `MapCache\` beside the EXE; `MapCacheService` copies that legacy folder over once at startup.

**Forests shown in the UI:** `GameStateService.ResolveDisplayForests()` prefers Athena Desktop's `Forests.txt` (`StaticAthenaCacheService.LoadDesktopForests`, 16 m cells, light = level 2, heavy = level 3, Y-flip `worldSize − (yIdx + 1) × 16`). Otherwise it uses AR's in-game 150 m sampling with level 1 dropped. The raw in-game export stays in AR's MapCache.

**Athena Desktop cache:** `%USERPROFILE%\Documents\Athena\Maps\{world}\`, files `Objects.txt`, `Trees.txt`, `Roads.txt`, `Forests.txt`, `Locations.txt`, `Map.txt`, `Height/Z*.txt`. CanvasX = worldX, CanvasY = worldSize − worldY.

**Debugging:** RPT at `%LOCALAPPDATA%\Arma 3\Arma3_x64_*.rpt`. Search `AthenaServer`, `Athena Init:`, `Athena Queue:`, `ATHENA_IMPACTDBG` (projectile impact tracker; on by default via `ATHENA_DEBUG_FIRED`).

## Release checklist (every version bump)

1. **Versions:** `Frontend/src/version.ts`, `Frontend/package.json`, `Backend/AthenaRemastered.Server.csproj` (`<Version>`), `@AthenaRemastered/mod.cpp` (`version`, `versionStr`, `versionAr[]`), and a new `CHANGELOG.md` entry with a `### BattlEye Status` subsection.
2. **Build:** run `.\publish.ps1 -Release` for releases (builds the UI, publishes the server and copies the UI into the wwwroot targets). Sign the PBO if SQF changed.
   - Plain `.\publish.ps1` makes a **test build**. The UI then shows `v<version>-test (<git sha>[-dirty])`, with the build time on hover. Test builds handed to the owner are always test builds, and should be built from a committed tree (no `-dirty`).
   - `Frontend/vite.config.ts` and `Frontend/src/build-info.d.ts` are identical to Athena Web 2's.
3. **DLL:** don't rebuild it for a release. It has its own version (`ATHENA_DLL_VERSION` in `Extension/config.h` and `AthenaServer.rc`), raised only when the DLL changes, because BattlEye approves one exact file (`docs/BATTLEYE_APPROVAL_PLAN.md`). **BattlEye gate:** if `AthenaServer_x64.dll` changed, follow `docs/BATTLEYE_REGISTRATION_AND_RELEASE.md`.
4. **Publish:**
   - **Sign first:** DS Utils on the owner's game PC (key backup kept outside the repo). Click "Reset list" first, because DS Utils skips a second `athena.pbo` as a duplicate. Check that the `.bisign` timestamp is newer than the PBO.
   - **GitHub Release:** tag `vX.Y.Z` on `main`. Asset `AthenaRemastered-vX.Y.Z.zip` = the complete `@AthenaRemastered` folder with the signed PBO. Notes from `.github/release-notes-template-vX.Y.Z.md`. Compare the local SHA256 with the asset digest.
   - **Workshop:** Publisher, update item 3687225607. Paste `workshop_changenote.txt` into **Change note**, not Description. Steam's Description limit is **8000 characters**: keep `workshop_description.txt` under it (only the last two versions in its history, older ones via the CHANGELOG link) and check the length before publishing.
5. Log everything in `WORKLOG.md`. Use the branch + PR workflow; the owner merges.

## Working rules

- **Branch + PR workflow:** never commit straight to `main`. Use one branch per task (`feat/`, `fix/`, `docs/`, `chore/`, `release/`) and Conventional Commit messages. The owner merges.
- Only commit, push or touch GitHub when the owner asks; confirm each remote operation.
- Never hardcode, print or commit tokens.

## Open items (verify against WORKLOG before acting)

See the backlog at the bottom of `WORKLOG.md` and Web2's `docs/ui-core-sync.md` ("AR-side fixes planned for Phase 2", "Design: AR projectile tracking v2").
