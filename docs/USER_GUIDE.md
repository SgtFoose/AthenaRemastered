# Athena Remastered user guide

Everything you need to install, start and use Athena Remastered. For mission parameters and fog of war, see [Visibility settings](MISSION_SETTINGS.md).

- [How it fits together](#how-it-fits-together)
- [What you need](#what-you-need)
- [Install](#install)
- [Start](#start)
- [Phone or tablet](#phone-or-tablet)
- [First time on a new map](#first-time-on-a-new-map)
- [Using the map](#using-the-map)
- [Fog of war: which units you see](#fog-of-war-which-units-you-see)
- [Update or remove](#update-or-remove)
- [Test builds](#test-builds)
- [Troubleshooting](#troubleshooting)
- [Report a problem](#report-a-problem)

## How it fits together

Athena Remastered has two parts, and you need both:

1. **The mod**, which runs in Arma 3 and collects the mission data.
2. **The server** (`AthenaRemastered.Server.exe`), which runs on the same PC and shows the map in your browser.

Everything stays on your PC and your local network. There is no cloud service and no account.

## What you need

- A Windows 10 or 11 PC with Arma 3
- A modern browser (Chrome, Edge, Firefox or Safari)
- **BattlEye switched off** (`-noBE`). The extension `AthenaServer_x64.dll` is not on BattlEye's allowlist. Use Athena in singleplayer, on LAN, or on servers without BattlEye.
- Optional: a phone or tablet on the same network
- Optional: [CBA_A3](https://github.com/CBATeam/CBA_A3), to change the fog of war settings in the game menu
- Optional: Bus's Athena Desktop. If you ever exported a map with it, Athena Remastered uses that export for contour lines and forests.

> **Do not load Bus's original Athena mod** (*Athena - An Arma 2nd Screen Application*) at the same time. Both use the same internal name and get in each other's way.

## Install

### Steam Workshop (recommended)

1. Subscribe to [Athena Remastered](https://steamcommunity.com/sharedfiles/filedetails/?id=3687225607).
2. In the Arma 3 Launcher, open **Mods** and tick **Athena Remastered**.
3. Find the server here:
   `C:\Program Files (x86)\Steam\steamapps\common\Arma 3\!Workshop\@Athena Remastered\Server`

   The `!Workshop` folder is hidden. In File Explorer, choose **View → Show → Hidden items** (Windows 11) or **View → Hidden items** (Windows 10). If Arma is installed on another drive, start from that Steam library.

### Zip from GitHub

1. Download the zip from [Releases](https://github.com/SgtFoose/AthenaRemastered/releases).
2. Right-click the zip → **Properties** → tick **Unblock** (if shown) → **OK**. Then extract it.
3. Move the `@AthenaRemastered` folder to your Arma 3 folder, for example
   `C:\Program Files (x86)\Steam\steamapps\common\Arma 3\@AthenaRemastered`.
4. In the Arma 3 Launcher: **Mods** → **...** → **Add local mod...** → select the `@AthenaRemastered` folder.
5. If you also have the Workshop version, untick it. Load only one of the two.

## Start

1. Run `AthenaRemastered.Server.exe` in the `Server` folder.
   - A console window opens. **Keep it open while you play.**
   - If Windows says "Windows protected your PC": **More info** → **Run anyway**.
   - If Windows Firewall asks: allow **private networks** (needed for phones and tablets).
2. Your browser opens the map. If not, go to **http://localhost:5000**.
3. Start Arma 3 with the mod and with BattlEye off (launch parameter `-noBE`).
4. Start or join a mission. In the game you see "Athena: Backend server connected!", and the map appears in the browser.

The browser shows a welcome screen until a mission is running. That is normal in the main menu and in the Eden editor; press **Play** in the editor to see the map.

The order doesn't matter: Athena in Arma waits until the server is running. Since v1.3.1 the game tells you where the server program is if you forgot to start it, and it no longer lags while it waits.

## Phone or tablet

1. Connect the device to the same network as the PC.
2. Open `http://<your-pc-ip>:5000`. The server console lists the address under "Devices on your network can connect to".
3. Hide the side panels with the **<** and **>** buttons for more room.

Several devices can be connected at once. If the screen was off, the page reconnects by itself.

## First time on a new map

The first time you play a map, Athena exports it from the game: roads, buildings, trees, forests, place names and heights. The browser shows the progress. This can take a few minutes on large maps.

The export is saved in `Documents\AthenaRemastered\MapCache` and used again next time, also after an update. If a map looks incomplete, click **Export World Data** in the left panel during a mission to export it again.

## Using the map

### Mouse, keyboard and touch

| Action | Mouse / keyboard | Touch |
|---|---|---|
| Move the map | Drag | Drag |
| Zoom | Scroll wheel, or the slider on the right | Pinch, or the slider on the right |
| Store a target | Point and press **T**, or middle-click | Tap the map, then **SAVE TGT** |

### Left panel

- **MAP → COMMON**
  - **Map style:** 2D (topographic), Ground or Pilot (height colours)
  - **Map layers:** switch contours, forest, trees, roads, structures, locations, groups, waypoints, active lazes, projectile tracking, vehicles and units on or off. *Vehicles* and *Units* are off at the start; groups already show where everyone is.
  - **Follow Active Player:** keeps the map centred on you. It switches off when you move the map yourself.
- **MAP → LOCATIONS:** click a place to go there.
- **ORBAT:** all visible groups per side, with their members. Click a group to go there.

### Right panel

- **I-TGT TARGETS:** your stored targets. You can rename, copy or delete them. They are cleared when the mission ends.
- **VISIBILITY:** which units the current mission lets you see (new, see below).
- **EVENTS:** kills and recent shots.

### On the map

- A unit that fires gets a red, pulsing ring for 2 to 3 seconds. With fog of war, only units on your map show it.
- Active lasers show as points on the map.
- Missiles, rockets and artillery show their path with a countdown, and the **Fire Control** panel lists what is in the air. Without a laser, the first shot of a fire mission is an estimate; later shots use the real impact point.

## Fog of war: which units you see

> New in v1.3.0. In v1.2.1 and older, the map always shows every unit.

Without any settings, you see your whole own side. Units of other sides only appear **when your side has spotted them**. Shots, kills and waypoints follow the same rules, so they don't give away hidden units.

**Seeing an enemy yourself is not always enough**, not even through binoculars. Arma itself has to register the enemy as known, and that takes longer at a distance. Tip: if your difficulty shows known enemies on the in-game map, look there first. A purple icon is a contact whose side the game does not know yet, so Athena does not show it. In our first test, the unit appeared in Athena when it turned red on the in-game map.

**Do you need CBA_A3?** Only to change the settings in the game. CBA_A3 is a free mod that adds the menu for it. Without it, the fog of war works with the settings of the mission, or with the defaults. [With or without CBA_A3](MISSION_SETTINGS.md#with-or-without-cba_a3) compares both.

**To change it in the game (needs CBA_A3):**

1. Open **Addon Options** (CBA adds it to the options in the pause menu), choose **Athena Remastered** and use the **SERVER** tab, in singleplayer too.
2. Set **Show own side** and **Show other sides**: always, when spotted (live), when spotted (last known position), within range, when spotted or within range, or never.
3. Want something else for one side? Set **Show WEST**, **Show EAST**, **Show GUER** or **Show CIV**, for example CIV to **Never**. Your own side always follows **Show own side**.
4. **Spotted by** decides who has to spot the enemy: your whole side or only your group. **Detection threshold** decides how easily a unit counts as spotted (default 1.5; higher is harder).
5. The map follows within a few seconds. Check the **VISIBILITY** block in the browser.

With "last known position", a contact you lost stays where it was last seen, slowly fades out and then disappears (after 2 minutes by default).

In multiplayer, the server's values apply to everyone.

**To set it in your own mission,** add parameters to `description.ext`. They take priority over CBA. [Visibility settings](MISSION_SETTINGS.md) has complete examples you can copy.

**To see everything again,** as in older versions: set **Show other sides** to **Always**, or `ATH_visOthers = 0` in the mission.

## Update or remove

- **Workshop:** Steam updates the mod by itself. Close the server first, and start it again after the update.
- **Zip:** close Arma and the server, delete the old `@AthenaRemastered` folder and put the new one in its place. Your exported maps are kept.
- **Remove:** unsubscribe or delete the folder. Delete `Documents\AthenaRemastered` too if you don't want to keep the exported maps.

## Test builds

Sometimes a new feature is offered as a test build on [Releases](https://github.com/SgtFoose/AthenaRemastered/releases), marked **Pre-release**. A test build can contain bugs. The Workshop version stays the stable one.

1. Install it like the [zip from GitHub](#zip-from-github), and **untick the Workshop version** in the Launcher.
2. Start the server **from the test build's own `Server` folder**. The mod and the server must come from the same download.
3. Check the version at the bottom of the left panel: a test build shows `-test` and a build code, for example `v1.3.0-test (a1b2c3d)`.
4. Test builds are not signed. Use them in singleplayer or on your own LAN; servers that check signatures will refuse them.

To go back, untick the test build in the Launcher and tick the Workshop version again.

## Troubleshooting

| Problem | What to do |
|---|---|
| The page does not load | Check that the server console is open. Wait a few seconds and refresh. |
| The server closes right away | Another Athena server may already be running on port 5000. Close it and try again. Details are in `Server\Logs\AthenaRemastered.latest-crash.log`. |
| The map stays on the welcome screen | Start a mission. Check that the mod is ticked in the Launcher and that Arma was started with `-noBE`. |
| The map disappears during a mission | In v1.2.1 and older: restart the mission. Since v1.3.0 the map stays. |
| Arma says "The Athena server is not running" (older versions: "Waiting for backend server") | Start the program at the path in the message. The map connects by itself within a few seconds. |
| Arma lags badly as soon as a mission starts | In v1.3.0 and older this happens when the server is not running: start `AthenaRemastered.Server.exe`. Fixed in v1.3.1. |
| Arma says "Extension handshake failed", or the log says `BattlEye: Blocked loading of file ...\AthenaServer_x64.dll` | BattlEye is still on. Start Arma with `-noBE`. |
| Nothing works although everything is running | Check that Bus's original Athena mod is **not** loaded at the same time. |
| I don't see any enemies | Probably fog of war. Look at **VISIBILITY** in the right panel and see [Fog of war](#fog-of-war-which-units-you-see). |
| I can see an enemy, but he is not on the map | The game does not know him well enough yet. Get closer, or lower **Detection threshold**. |
| A change in Addon Options does nothing | The mission sets that value in `description.ext`, which takes priority. On a server, only the server's settings count. |
| A phone or tablet can't connect | Use the PC's IP address, not `localhost`. Use the same network, and allow the server in Windows Firewall on private networks. |
| Roads, buildings or heights are missing | Wait until the export is finished. Then try **Export World Data**. |
| A map is exported again every time | Check that `Documents\AthenaRemastered\MapCache` exists and is writable. The server console shows which folder it uses. |

## Report a problem

Open an issue on [GitHub Issues](https://github.com/SgtFoose/AthenaRemastered/issues) and include:

- the version at the bottom of the left panel
- the map and mission, singleplayer or multiplayer, and your side
- what you expected and what you saw, with a screenshot if possible
- for fog of war: your settings (the **VISIBILITY** block)
- the Arma log: the newest `Arma3_x64_*.rpt` in `%LOCALAPPDATA%\Arma 3`. The lines with `Athena` matter most.

The log can contain your Windows user name, your player name and server names. Remove them before you post it.
