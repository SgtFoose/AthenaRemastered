# ⬡ Athena Remastered

**A faithful remaster of Bus's original Athena — a real-time second-screen tactical map for Arma 3.**

[![Steam Workshop](https://img.shields.io/badge/Steam_Workshop-Subscribe-blue?logo=steam)](https://steamcommunity.com/sharedfiles/filedetails/?id=3687225607)

**[New in v1.3.0: fog of war](#fog-of-war)** · **[User guide](docs/USER_GUIDE.md)** (install, start, tablets, controls, troubleshooting) · **[Visibility settings](docs/MISSION_SETTINGS.md)** (fog of war, `description.ext`) · **[Releases](https://github.com/SgtFoose/AthenaRemastered/releases)** · **[Changelog](CHANGELOG.md)**

## Featured Video

<p align="center">
  <a href="https://www.youtube.com/watch?v=ptg3v0dg8vo">
    <img src="https://img.youtube.com/vi/ptg3v0dg8vo/maxresdefault.jpg" alt="Watch the latest Athena Remastered video on YouTube" width="960">
  </a>
</p>

<p align="center">
  <strong><a href="https://www.youtube.com/watch?v=ptg3v0dg8vo">Watch the latest Athena Remastered video on YouTube</a></strong><br/>
  Gameplay, features, and the newest Athena Remastered update in action.
</p>

## Latest Release

### [v1.3.1 — no more lag without the server](https://github.com/SgtFoose/AthenaRemastered/releases/tag/v1.3.1) (2027-01-02)

Forgot to start the server? Arma froze again and again until you did. Now the game stays smooth, and a message in the game tells you which program to start.

**[Download v1.3.1](https://github.com/SgtFoose/AthenaRemastered/releases/tag/v1.3.1)** · [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3687225607)

**Fixed**
- No more lag in a mission while the Athena server is not running
- Closing the server during a mission gives one short hitch of about 2 seconds at most, instead of constant lag
- "Backend server connected!" now only appears when the server really answers

**Added**
- A message when the server is not running, with the full path of `AthenaRemastered.Server.exe` on your PC. It comes back every minute until the server runs.
- Start the server at any time, also during a mission: the map connects by itself

**Changed:** `AthenaServer_x64.dll` is new, so use the DLL and the addon from the same download. BattlEye still has to be off (`-noBE`).

**Known limitations**
- Tested in Arma in singleplayer, not in multiplayer yet

### [v1.3.0 — fog of war](https://github.com/SgtFoose/AthenaRemastered/releases/tag/v1.3.0) (2026-12-31)

You decide which units appear on the map. Until now the map showed every unit in the mission; now you see your own side, and the others only when your side has spotted them. Hidden units are filtered inside Arma and never reach the server, so no browser or tablet can show them. Requested in [#16](https://github.com/SgtFoose/AthenaRemastered/issues/16).

<p align="center">
  <a href="https://github.com/SgtFoose/AthenaRemastered/releases/tag/v1.3.0">
    <img src="Images/Athena%20Remastered%20v1.3.0%20Fog%20of%20War%20Settings.jpg" alt="CBA Addon Options in Arma 3 with the Athena Remastered visibility settings: a mode for your own side, for the other sides, and for WEST, EAST, GUER and CIV separately" width="760">
  </a>
</p>
<p align="center"><em>The settings in CBA Addon Options, on the SERVER tab. Two values are an example, not the default: GUER is shown within range, and last known positions are kept for 30 seconds.</em></p>

<p align="center">
  <img src="Images/Athena%20Remastered%20v1.3.0%20All%20Sides%20Visible.jpg" alt="Athena Remastered map of Stratis with vehicles of all four sides and the VISIBILITY block set to always" width="760">
</p>
<p align="center"><em>The map of Stratis with <strong>Show other sides</strong> on <strong>Always</strong>: WEST in blue, EAST in red, GUER in green and CIV in purple. The VISIBILITY block on the right shows the active rules.</em></p>

**[Download v1.3.0](https://github.com/SgtFoose/AthenaRemastered/releases/tag/v1.3.0)** · [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3687225607) · [Change the settings](#change-what-you-see) · [Do I need CBA_A3?](#with-or-without-cba_a3) · [Example for `description.ext`](#example-for-mission-makers)

**Changed**
- **The map no longer shows every unit by default.** You see your whole own side. Units of other sides, including friendly GUER and civilians, appear only while your side has spotted them. To see everything again, set **Show other sides** to **Always** (`ATH_visOthers = 0`).
- Shots, kills and waypoints follow the same rules, so they don't give away hidden units:
  - shots by units you can't see are not shown
  - a kill is shown when you could see the victim or made the kill yourself; a victim that was not on your map is called "Unknown unit"
  - waypoints are shown for your own group, and for a side that is set to "always"
- Units appear and disappear faster: the game checks who is visible every 2 seconds instead of every 5.

**Added**
- Choose when units appear, separately for your own side and for the other sides: always, when spotted (live or last known position), within a range, when spotted or within a range, or never
- **A mode per side:** give WEST, EAST, GUER or CIV its own rule, for example EAST when spotted and CIV never. Without one, a side follows **Show other sides**.
- Choose who has to spot the enemy: your whole side (default) or only your group
- Detection threshold: how well a unit must be known before it counts as spotted (Arma's `knowsAbout` scale from 0 to 4, default 1.5)
- "Last known position": a marker stays where the unit was last seen and slowly fades out, in 2 minutes by default
- All settings work as mission parameters in `description.ext` and in CBA Addon Options. CBA_A3 stays optional.
- `ATH_showWest`, next to the existing EAST, GUER and CIV switches
- **VISIBILITY** in the right panel shows which rules are active. It is read-only, so a tablet can't switch off the fog of war of a mission.

**Fixed**
- `ATH_showEast`, `ATH_showGuer` and `ATH_showCiv` only disabled the ORBAT tab, while the units stayed on the map. They now really hide that side, unless it is your own.
- Units and vehicles that a mission removed stayed on the map forever
- Groups without visible members were still counted in the left panel
- The map disappeared when the server received nothing from the game for more than 30 seconds, and did not come back until you restarted the mission. It now stays while Arma is running, and is cleared as soon as the mission ends. If the server runs on another PC than the game, the map comes back by itself.
- After a restart of the server during a mission, the browser kept "waiting for a mission". The server now asks the game for it.
- Captive or unconscious units could show up as civilians. They now keep the colour of their own side.
- Fire Control listed soldiers who only fired a rifle, the Katiba. It now shows only missiles, rockets, shells and other tracked weapons.

**Not changed:** `AthenaServer_x64.dll` is the same file as in v1.2.1. BattlEye still has to be off (`-noBE`).

**Known limitations**
- Tested in Arma in singleplayer only. Not tested in Arma yet: multiplayer, the settings in `description.ext`, the range modes, and Arma in the background for more than 30 seconds. [Help us test](#help-us-test).

### v1.2.1 — hotfix (2026-11-22)

Everyone on v1.2.0 should update: that version did not start in missions.

**Fixed**
- Athena did not start in missions (v1.2.0)
- FPS loss during missions: live positions are now sent at most 4 times per second instead of on every frame (tested with 66 units and 15 vehicles)
- The game froze while exporting the heights of a large map
- Tablets showed projectile tracks and the Fire Control panel late, never, or only after a refresh
- After an interruption, such as a tablet screen going off, the page now reconnects by itself
- M5 Sandstorm rockets are now tracked to their impact point

**Known limitations**
- Do not load Bus's original Athena mod at the same time: both use the same internal addon name
- Rockets and artillery without a laser: the first shot of a fire mission is an estimate; later shots use the real impact point
- Zoomed out, vehicle silhouettes and unit labels can overlap

### v1.2.0 — the classic Athena look, rebuilt

Athena Remastered v1.2.0 brings the map renderer of [Athena Web 2](https://github.com/SgtFoose/Athena-Web-2) to Athena Remastered. The map now looks like Bus's original Athena Desktop: the same colours, smoothed coastlines and contour lines, airport surfaces, individual trees, and the classic Athena vehicle silhouettes. Your units and groups sit on top with clear labels.

<p align="center">
  <img src="Images/Athena%20Remastered%20v1.2.0%20Map.jpg" alt="Athena Remastered v1.2.0 map of Malden around Blanches and La Rivière, with trees, roads, buildings and labelled units" width="420">
  &nbsp;
  <img src="Images/Athena%20Remastered%20v1.2.0%20Laser%20Projectile%20Tracking.jpg" alt="Athena Remastered v1.2.0 projectile tracking: a laser-guided shot from Saint Martin with its live LASE ETA label" width="420">
</p>
<p align="center"><em>Left: the new map look on Malden. Right: a laser-guided shot tracked live from the battery at Saint Martin to the laser spot, with a counting-down ETA.</em></p>

**What's new**
- **Classic Athena map** — Athena Desktop colours, smoothed coastlines and contours, airport surfaces, trees and vehicle silhouettes
- **I-TGT target capture** — press **T** or the middle mouse button (**SAVE TGT** on a tablet) to store a map position as a target
- **Made for tablets** — collapsible sidebars and a layout that works on a phone or tablet next to your keyboard
- **Maps stay exported** — exported maps live in `Documents\AthenaRemastered\MapCache`, so an update no longer means exporting every map again
- **Accurate forests** — with an Athena Desktop export the forest overlay matches Athena Desktop and Athena Web 2 exactly
- **Fixes** — one Recent Shots entry per shot, real crew seats (D: / G: / C:), no map in the main menu or editor, and impact tracking for the M5 Sandstorm and other artillery

Get it from the [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3687225607) or the [GitHub Releases](https://github.com/SgtFoose/AthenaRemastered/releases) page. Full details are in the [CHANGELOG](CHANGELOG.md).

Athena Remastered is a real-time tactical tracker that streams your Arma 3 mission to a second screen — tablet, phone, or any browser on your local network. It renders live unit positions, vehicles, groups, terrain, and events across all visible sides directly from the game engine.

<details>
<summary>Screenshots from v1.1.6 (Active Lazes, Projectile Tracking, map styles)</summary>

See also the [v1.1.6 feature overview](docs/v1.1.6-preview.md).

![Athena Remastered Active Lazes and Projectile Tracking](Images/Athena%20Remastered%20Active%20Lazes%20and%20Projectile%20Tracking.png)
![Athena Remastered Active Lazes and Projectile Tracking 2](Images/Athena%20Remastered%20Active%20Lazes%20and%20Projectile%20Tracking%202.png)
![Athena Remastered Active Lazes](Images/Athena%20Remastered%20Active%20Lazes.png)
![Athena Remastered Forest Overlay](Images/Athena%20Remastered%20Forest%20Overlay.png)
![Athena Remastered Trees Render](Images/Athena%20Remastered%20Trees%20Render.png)
![Athena Remastered Map Style Ground](Images/Athena%20Remastered%20Map%20Style%20Ground.png)
![Athena Remastered Map Style Pilot](Images/Athena%20Remastered%20Map%20Style%20Pilot.png)
![Athena Remastered Mouse Coordinates](Images/Athena%20Remastered%20Mouse%20Coordinates.png)
![Athena Remastered Objects Rendering](Images/Athena%20Remastered%20Objects%20Rendering.png)

</details>

## Fog of War

Choose which units appear on the map, for your own side and for the others. New in v1.3.0; [Latest Release](#latest-release) lists everything that changed.

### With or without CBA_A3

**Why CBA_A3?** Arma has no settings menu for mods. CBA_A3 is a free community mod that adds one, *Addon Options*. Athena only uses it for that menu, so it is optional.

- **You need it** to change the settings yourself in the game, or in missions you did not make.
- **You don't need it** if the defaults suit you, or if the mission sets everything in `description.ext`.

| | Without CBA_A3 | With CBA_A3 |
|---|---|---|
| Fog of war works | Yes, with the default settings | Yes, with the default settings |
| Change it in the game menu | No | Yes, also during a mission |
| Change it in missions made by others | No: you get the mission's settings, or the defaults | Yes, unless the mission sets that value itself |
| Set it in your own mission (`description.ext`) | Yes | Yes, and it takes priority over the menu |
| Change it with a mission script | Yes | Use the menu or `description.ext` instead: CBA manages these values |
| Multiplayer | The admin picks the mission's parameters in the lobby | The server's values apply to everyone |

**Limitations**

- With CBA_A3, a player on a server can't change the settings for only themselves. This is on purpose: otherwise anyone could switch off the fog of war.
- A value in `description.ext` always wins. If a change in the menu has no effect, the mission probably sets that value.
- CBA_A3 is a separate mod, so a server that checks mods must allow it.
- The browser only shows the settings; it can't change them, with or without CBA_A3.
- Not tested yet: multiplayer, and a server that runs CBA_A3 but not Athena.

### Change what you see

**While playing (needs [CBA_A3](https://github.com/CBATeam/CBA_A3)):** open **Addon Options** in the pause menu, choose **Athena Remastered** and use the **SERVER** tab (in singleplayer too). The map follows within a few seconds. In multiplayer the server's values apply to everyone.

[What the menu looks like](#latest-release)

**In your own mission:** add the names below as parameters to `description.ext`. They take priority over CBA.

| In CBA Addon Options | In `description.ext` | What it does | Default |
|---|---|---|---|
| Show own side | `ATH_visOwn` | When units of your own side appear (mode 0 to 5) | `0` |
| Show other sides | `ATH_visOthers` | When units of all other sides appear (mode 0 to 5) | `1` |
| Spotted by | `ATH_visSpottedBy` | Who has to spot the other sides: `0` your whole side, `1` only your group | `0` |
| Spotted: detection threshold | `ATH_visThreshold` | 0 to 4, higher is harder to spot. In `description.ext` use tenths: `15` = 1.5 | `1.5` |
| Range (m) | `ATH_visRange` | Distance for modes 3 and 4 | `1000` |
| Last known position: keep for (s) | `ATH_visMemory` | How long a marker stays in mode 2 | `120` |
| Show WEST / EAST / GUER / CIV | `ATH_visWest`, `ATH_visEast`, `ATH_visGuer`, `ATH_visCiv` | Each side can have its own mode: `-1` = same as **Show other sides**, or mode `0` to `5`. Ignored for your own side | `-1` |
| *(only in `description.ext`)* | `ATH_showWest`, `ATH_showEast`, `ATH_showGuer`, `ATH_showCiv` | Older switch: `0` = never show that side, unless it is your own | `1` |

| Mode | A unit is shown... |
|---|---|
| `0` | always |
| `1` | while it is spotted, at its live position |
| `2` | live while in sight, then fading out at its last known position |
| `3` | within the range |
| `4` | when it is spotted or within the range |
| `5` | never |

You, your own group and everyone in your vehicle are always shown. Units of your own side always count as spotted by your group, whatever **Spotted by** says.

**Seeing an enemy yourself is not always enough**, not even through binoculars: Arma has to register him as known first, and that takes longer at a distance. In our first test, the unit appeared in Athena when it turned red on the in-game map. Lower the detection threshold to show units sooner.

| Goal | Settings |
|---|---|
| Everything visible, as in v1.2.1 and older | `ATH_visOthers = 0` |
| Contacts stay where you last saw them for 5 minutes | `ATH_visOthers = 2`, `ATH_visMemory = 300` |
| Only your own side | `ATH_visOthers = 5` |
| No civilians, the rest when spotted | `ATH_visCiv = 5` |
| Friendly GUER always, enemies when spotted | `ATH_visGuer = 0` |
| Only what your own group has spotted | `ATH_visOwn = 1`, `ATH_visSpottedBy = 1` |

### Example for mission makers

You play EAST and only want to see the EAST and GUER units your own group is aware of. Put this in `description.ext` in your mission folder. If the file already has a `class Params`, add the inner classes to it; a second `class Params` causes an error.

<details>
<summary>Show the example</summary>

```cpp
class Params
{
    class ATH_visOwn
    {
        title = "Athena: show own side";
        values[] = {0, 1, 2, 3, 4, 5};
        texts[] = {"Always", "Spotted (live)", "Spotted (last known position)", "Within range", "Spotted or within range", "Never"};
        default = 1;
    };
    class ATH_visOthers
    {
        title = "Athena: show other sides";
        values[] = {0, 1, 2, 3, 4, 5};
        texts[] = {"Always", "Spotted (live)", "Spotted (last known position)", "Within range", "Spotted or within range", "Never"};
        default = 1;
    };
    class ATH_visSpottedBy
    {
        title = "Athena: other sides spotted by";
        values[] = {0, 1};
        texts[] = {"My whole side", "Only my group"};
        default = 1;
    };
    class ATH_showWest
    {
        title = "Athena: allow WEST on the map";
        values[] = {0, 1};
        texts[] = {"No", "Yes"};
        default = 0; // 0 = WEST never appears; use 1 to see WEST units you have spotted
    };
};
```

</details>

In multiplayer the admin can change these in the lobby under *Parameters*. In singleplayer the `default` values are used. [Visibility settings](docs/MISSION_SETTINGS.md) has blocks for the other settings, more examples and notes for scripters.

### Help us test

These parts are not tested in Arma yet:

1. **Multiplayer:** does it also work when another player leads your group, and for enemies spotted by other players on your side?
2. **`description.ext`:** do the settings of your mission take effect, and do they win over CBA?
3. **Within range:** do units appear and disappear at the distance you set?
4. **Arma in the background** for more than 30 seconds (alt-tab): is the map still there?

Post your result in [#16](https://github.com/SgtFoose/AthenaRemastered/issues/16): your side, singleplayer or multiplayer, your settings (the **VISIBILITY** block), what you expected and what you saw.

## Migration Status

Earlier versions of this page announced a move away from `AthenaServer_x64.dll`. That work became a separate app, [Athena Web 2](https://github.com/SgtFoose/Athena-Web-2). Athena Remastered itself keeps using its own DLL, and no version without it is in development.

**The difference is the DLL.** Athena uses an extension DLL to get the game data out of Arma, and BattlEye only allows DLLs it has approved:

- **Athena Remastered** has its own DLL, which BattlEye has **not** approved. BattlEye has to be off.
- **Athena Web 2** has no DLL of its own. It gets its data from Bus's original Athena mod, whose DLL **is** approved.

| | Athena Remastered | Athena Web 2 |
|---|---|---|
| Mod to load in Arma | Athena Remastered | Bus's original [Athena](https://steamcommunity.com/sharedfiles/filedetails/?id=1181881736) |
| DLL | its own, not approved by BattlEye | the one in Bus's mod, approved by BattlEye |
| Where you can use it | with BattlEye off (`-noBE`): singleplayer, LAN, or servers without BattlEye | also with BattlEye on |
| Only in this app | active lazes, projectile tracking, Fire Control, kill and shot feed | Arma map markers, Firewill targets, AO markers |
| Map data | exported by the mod itself | needs a map export from Bus's Athena Desktop |
| Get it | [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3687225607) | [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3707444008) |

**Which one do you need?** If you can switch BattlEye off, use Athena Remastered for the extra features. If not, use Athena Web 2. Never load Athena Remastered and Bus's original mod at the same time: both use the same internal name.

![Athena Remastered](Images/Athena%20Remastered%20Splash%201.png)

![Athena Remastered Map](Images/Athena%20Remastered.png)

---

## What It Does

Athena Remastered runs alongside Arma 3 and provides a real-time tactical overview:

- **Live tracking** of all visible units, vehicles, and groups across WEST/EAST/GUER/CIV on an interactive map
- **Full terrain rendering** — roads, forests, coastlines, contour lines, buildings, and named locations are all exported from the game and drawn as vector layers
- **Multiple map styles** — switch between 2D Topographic, Ground Heatmap, and Pilot Heatmap views
- **NATO APP-6 symbology** — group markers with proper echelon indicators
- **Vehicle recognition** — distinct icons per vehicle category (tanks, APCs, helicopters, planes, boats, artillery, drones, etc.)
- **Role-specific unit icons** — infantry, medic, officer, engineer, recon, MG, AT, and more
- **Active Lazes** — live laser designation points rendered directly on the map
- **Projectile Tracking** — predicted missile, rocket, artillery, and cruise-weapon paths with ETA labels
- **Who's Shooting** — a red, pulsing ring around every unit that is firing, so you see at a glance who is shooting ([screenshot](#whos-shooting))
- **Event feed** — real-time kill feed and shot tracking
- **ORBAT panel** — Order of Battle view showing all groups organized by faction
- **Multi-device support** — connect multiple browsers/tablets to a single session
- **Fog of war** (since v1.3.0) — choose which units appear, for your own side and for the others: always, when spotted, within range or never. See [Fog of War](#fog-of-war)

### Who's Shooting

A unit that fires gets a red, pulsing ring for 2 to 3 seconds after each shot. It works for every side and needs no settings. With fog of war, units that are hidden or shown at their last known position get no ring.

<p align="center">
  <img src="Images/Athena%20Remastered%20v1.3.0%20Whos%20Shooting.jpg" alt="Athena Remastered map during a firefight: every unit that is firing has a red ring around its marker" width="760">
</p>
<p align="center"><em>Who's Shooting in a firefight on Stratis: the red rings show who is firing right now, on both sides.</em></p>

## How It Works

```
Arma 3 SQF  →  AthenaServer_x64.dll  →  Local server (ASP.NET Core)  →  Browser (React)
```

| Component | Technology | What it does |
|-----------|-----------|--------------|
| **Mod** | SQF scripts | Collect units, vehicles, groups, events and map data in the mission; hide the units you may not see |
| **Extension** | C++ DLL | Loaded by Arma 3 via `callExtension`; passes the data to the local server |
| **Backend** | ASP.NET Core 9 | Keeps the current state and sends it to all browsers in real time via SignalR (WebSockets) |
| **Frontend** | React 19 + Vite + Leaflet | Draws the interactive tactical map in any modern browser |

Map geometry (roads, forests, buildings, heights) is exported once per map and cached.

## Quick Start (Steam Workshop)

The easiest way to get started:

1. Subscribe to [**Athena Remastered** on Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3687225607)
2. Open the server folder: `C:\Program Files (x86)\Steam\steamapps\common\Arma 3\!Workshop\@Athena Remastered\Server`
3. Run `AthenaRemastered.Server.exe` — this starts the backend and serves the frontend
4. Open `http://localhost:5000` in your browser
5. Launch Arma 3 with the mod enabled and BattlEye off (`-noBE`)
6. Start a mission — the map will populate automatically

> **BattlEye:** the extension DLL is not on BattlEye's allowlist (new in v1.3.1). Use `-noBE` for singleplayer and LAN, or play on servers without BattlEye. See [Migration Status](#migration-status).

The [user guide](docs/USER_GUIDE.md) has every step in detail, including tablets, test builds and troubleshooting.

If you do not see the `!Workshop` folder in File Explorer, Windows is hiding it:

1. Open File Explorer
2. On Windows 11: select `View` -> `Show` -> `Hidden items`
3. On Windows 10: select `View` -> check `Hidden items`
4. If it still does not appear, open `View` -> `Options` -> `View`, then enable `Show hidden files, folders, and drives`

The server EXE is fully self-contained (no .NET runtime or Node.js needed). On other devices on your network, open `http://<your-pc-ip>:5000`.

### Alternative: GitHub Release (without Workshop)

1. Download `AthenaRemastered-v<version>.zip` from the [Releases](https://github.com/SgtFoose/AthenaRemastered/releases) page, unblock it (Properties → Unblock) and extract it
2. Move the `@AthenaRemastered` folder (mod + `Server\`) into your Arma 3 directory and add it in the Launcher via **Mods → Add local mod...** (or `-mod=@AthenaRemastered`)
3. Run `@AthenaRemastered\Server\AthenaRemastered.Server.exe`, open `http://localhost:5000`, launch Arma 3 with `-noBE`

---

## Development Setup

If you want to build from source or contribute, follow the steps below.

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Node.js 20+](https://nodejs.org/)
- Arma 3 (Steam)

## Installation & Setup

### 1. Clone the repository

```
git clone https://github.com/SgtFoose/AthenaRemastered.git
cd AthenaRemastered
```

For the fog of war test version, also run `git checkout feat/fog-of-war`.

### 2. Start the backend

```powershell
cd Backend
dotnet run -c Release
```

The backend starts on `http://localhost:5000`.

### 3. Start the frontend

Open a second terminal:

```powershell
cd Frontend
npm install
npm run dev
```

The frontend starts on `http://localhost:5173`.

> **Shortcut:** After the first `dotnet build` in `Backend` and `npm install` in `Frontend`, run `.\launch.ps1` to start both at once. It first closes every running Athena server and every other `dotnet` process.
>
> **Server EXE instead:** `.\publish.ps1` builds `publish\AthenaRemastered.Server.exe`, which serves the map on `http://localhost:5000`.

### 4. Set up the Arma 3 mod

1. Unpack the extension and pack the addon. The repository contains neither `AthenaServer_x64.dll` (only a zip) nor `athena.pbo`:

   ```powershell
   Expand-Archive "@AthenaRemastered\AthenaServer_x64.zip" "@AthenaRemastered" -Force
   .\pack-pbo.ps1 -SourceDir "$PWD\@AthenaRemastered\addons\athena" -OutPbo "$PWD\@AthenaRemastered\addons\athena.pbo"
   ```

2. Copy the `@AthenaRemastered` folder into your Arma 3 directory
3. Launch Arma 3 with: `-mod=@AthenaRemastered -filePatching -noBE`
4. Start or join a mission — Athena will begin streaming automatically

If you are running a DLL-based build and see `BattlEye: Blocked loading of file ...\AthenaServer_x64.dll`, BattlEye is still blocking extension load for that launch profile.

### 5. Open the map

- For the manual development flow above (`npm run dev`): open `http://localhost:5173` in your browser
- For the packaged/server EXE flow: open `http://localhost:5000` on the same PC
- On a tablet or phone on the same network with the packaged/server EXE flow: open `http://<your-pc-ip>:5000`
  - Find your IP with `ipconfig` in PowerShell

Multiple devices can connect simultaneously and will all show the same live view.

## Using the Map

| Control | Action |
|---------|--------|
| **Scroll wheel** / slider on the right | Zoom in/out |
| **Click & drag** | Pan the map |
| **T** or middle-click (**SAVE TGT** on a tablet) | Store the map position as an I-TGT target |
| **MAP tab** | Map style, map layers (units and vehicles are off at the start), Follow Active Player |
| **LOCATIONS tab** | Click a place to go there |
| **ORBAT tab** | Visible groups per side; click a group to go there |
| **VISIBILITY** (right panel) | Shows which units the mission lets you see (since v1.3.0) |

More in the [user guide](docs/USER_GUIDE.md#using-the-map).

## Repository Structure

```
AthenaRemastered/
  @AthenaRemastered/    Arma 3 mod folder (SQF scripts, config, DLL)
  Backend/              ASP.NET Core 9 web server (REST API + SignalR)
  Extension/            C++ DLL source code
  Frontend/             React + Vite + Leaflet UI
  launch.ps1            One-click launcher (backend + frontend)
  publish.ps1           Publish script for deployment
```

## Version History

See [CHANGELOG.md](CHANGELOG.md) for the full version history.

## Reporting Issues

- **Bug reports** — Open an issue on [GitHub Issues](https://github.com/SgtFoose/AthenaRemastered/issues) using the Bug Report template
- **Feature requests** — Open an issue using the Feature Request template

## Troubleshooting

See [Troubleshooting](docs/USER_GUIDE.md#troubleshooting) in the user guide. The most common cause is BattlEye: if the log says `BattlEye: Blocked loading of file ...\AthenaServer_x64.dll`, start Arma with `-noBE`. If BattlEye has to stay on, use [Athena Web 2](https://github.com/SgtFoose/Athena-Web-2), which uses the approved DLL in Bus's original mod. Background for developers: [docs/BATTLEYE_REGISTRATION_AND_RELEASE.md](docs/BATTLEYE_REGISTRATION_AND_RELEASE.md).

## Tester Guide: RPT and Publish

### Find and use the Arma RPT log

When testing Athena in Arma, the RPT is the first place to confirm extension load and export flow.

1. RPT location:
  - %LOCALAPPDATA%\Arma 3\Arma3_x64_*.rpt
2. Open the newest Arma3_x64_*.rpt after launching the game.
3. Search for AthenaServer entries to verify startup and request handling.
4. Confirm sequence during mission start:
  - extension load message
  - mission/world export messages
  - request queue activity (roads/forests/locations)

If map data is missing, attach the latest RPT segment around AthenaServer lines when reporting an issue.

### Publish flow for testers (local release validation)

Use this flow to validate a release package before manual Workshop publishing.

1. Build and stage frontend/backend:

```powershell
cd AthenaRemastered
.\publish.ps1
```

2. Pack the addon with `pack-pbo.ps1` (see [Set up the Arma 3 mod](#4-set-up-the-arma-3-mod)) and sign `athena.pbo` with the project key
3. Validate addon folder content before upload:
  - athena.pbo is present, with a matching .bisign that is newer than the PBO
  - no other PBO (older packages also had an `athena.fixed.pbo`)
4. Copy/sync outputs to the mod distribution folder:
  - @AthenaRemastered\addons
  - @AthenaRemastered\Server\wwwroot
5. Run Publisher upload manually after signatures and file sync are confirmed.

## Links

- [**Steam Workshop**](https://steamcommunity.com/sharedfiles/filedetails/?id=3687225607)
- [**GitHub Repository**](https://github.com/SgtFoose/AthenaRemastered)
- [**GitHub Issues**](https://github.com/SgtFoose/AthenaRemastered/issues)

## Credits

- **Original Athena** — Created by **Bus** ([YouTube](https://www.youtube.com/channel/UCwKPaREEkjSFh7l2n3s10Sw))
- **Athena Remastered** — Developed by **SgtFoose**

---

## ⚠️ Disclaimer & License

**This software is NOT open source.** All rights reserved. See [LICENSE](LICENSE) for full terms.

This project is a remaster of Bus's original Athena application for Arma 3. It is published here for **testing and evaluation purposes only**.

**You may NOT:**
- Copy, redistribute, or share this software in any form
- Create derivative works or modifications without written permission
- Use this software for any commercial purpose
- Run this mod on Arma 3 multiplayer servers without authorization from SgtFoose

The author (SgtFoose) intends to contact the original creator (Bus) to obtain formal permission for this remaster. Until that process is complete, all rights are reserved.

If you are Bus or a representative of the original Athena project, please reach out via [GitHub Issues](https://github.com/SgtFoose/AthenaRemastered/issues).

This software is provided "AS IS", without warranty of any kind. Use at your own risk.
