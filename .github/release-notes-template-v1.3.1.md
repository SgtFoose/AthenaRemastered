# Athena Remastered v1.3.1

No more lag when the Athena server is not running.

Forgot to start the server? Arma froze again and again until you did. Now the game stays smooth, and a message in the game tells you which program to start. Start it at any time, also during a mission: the map connects by itself.

## What's fixed

- No more lag in a mission while the server is not running. The addon thought that it was connected, and every attempt to send something stopped the game for about 2 seconds.
- Closing the server during a mission gives one short hitch of about 2 seconds at most, instead of constant lag. Start it again and the map comes back.
- "Backend server connected!" now only appears when the server really answers

## What's new

- A message in the game when the server is not running, with the full path of `AthenaRemastered.Server.exe` on your PC. It comes back every minute until the server runs.

## Updating

- `AthenaServer_x64.dll` is new. Replace the whole `@AthenaRemastered` folder, so that the DLL and the addon come from the same download.
- Close Arma and the server before you replace the folder.

New in the previous version: [fog of war](https://github.com/SgtFoose/AthenaRemastered/releases/tag/v1.3.0).

> **Do not load Bus's original Athena mod** (*Athena - An Arma 2nd Screen Application*) at the same time as Athena Remastered. Both use the same internal name and get in each other's way.

## Quick Start

### What you need

- A Windows 10/11 PC that runs Arma 3
- Optional: a phone or tablet on the same Wi-Fi/network as the PC
- Optional: **Athena Desktop** by Bus. If a map was ever exported with it, Athena Remastered uses that export for the forest overlay.

The easiest way to install is the [Steam Workshop item](https://steamcommunity.com/sharedfiles/filedetails/?id=3687225607). Use the download below if you don't use the Workshop.

### Install from this release

1. Scroll down to **Assets** and download **AthenaRemastered-v1.3.1.zip**.
2. Right-click the zip, choose **Properties**, check **Unblock** (if shown) and click **OK**. Then extract it.
3. Move the extracted **@AthenaRemastered** folder to your Arma 3 folder, for example `C:\Program Files (x86)\Steam\steamapps\common\Arma 3\@AthenaRemastered`.
4. In the Arma 3 Launcher: **Mods** → **...** → **Add local mod...** → select the `@AthenaRemastered` folder. Untick the Workshop version of Athena Remastered if you also have it.

### Start Athena Remastered

1. Run `@AthenaRemastered\Server\AthenaRemastered.Server.exe`. A console window opens; **keep it open while you play**.
2. If Windows Firewall asks for access, allow it on **private networks** (needed for phones and tablets).
3. Open the map in your browser:
   - On the same PC: **http://localhost:5000**
   - On a phone or tablet: `http://<your-pc-ip>:5000` (the console prints the address)
4. Start Arma 3 with the mod and **`-noBE`** (BattlEye off, see below), then start a mission. The map shows a welcome screen until the mission is running.

### First time on a new map

The first time you play a map, Athena Remastered exports it from the game (roads, buildings, forests, terrain). The browser shows the progress; this can take a few minutes on large maps. The export is saved in `Documents\AthenaRemastered\MapCache` and reused next time, also after updates.

### BattlEye

The `AthenaServer_x64.dll` extension is not on BattlEye's allowlist. Use **`-noBE`** for singleplayer and LAN, or play on servers without BattlEye. The DLL is new in v1.3.1.

### Troubleshooting

| Problem | What to do |
|---|---|
| The page does not load | Make sure the server console is open, wait a few seconds, then refresh. |
| The map stays on the welcome screen | Start or join a mission. The map only appears while a mission is running (not in the main menu or editor). |
| "The Athena server is not running" appears in the game | Start the program shown in the message. The map connects by itself. |
| Nothing happens in Arma | Check that the mod is loaded (Launcher → Mods), that Arma was started with `-noBE`, and that Bus's original Athena mod is **not** loaded at the same time. |
| I don't see any enemies | Probably fog of war. Look at **VISIBILITY** in the right panel. To see everything, set **Show other sides** to **Always**. |
| Phone or tablet cannot connect | Use the PC's IP address (not `localhost`), make sure the device is on the same network, and allow the server in Windows Firewall on private networks. |
| A map is exported again every time | Check that `Documents\AthenaRemastered\MapCache` exists and is writable. The server console prints which cache folder it uses. |

## Windows SmartScreen

If you see "Windows protected your PC" when starting the server:

1. Click **More info**.
2. Click **Run anyway**.

Or unblock the zip before extracting (see Install step 2). PowerShell alternative:

```powershell
Get-ChildItem -Recurse .\@AthenaRemastered | Unblock-File
```

Only download Athena Remastered from this GitHub Releases page or the Steam Workshop.

## Known Limitations

- The fix in this version is tested in Arma in singleplayer, not in multiplayer yet.
- Fog of war is tested in Arma in singleplayer only. Not tested yet: multiplayer, the settings in `description.ext`, the range modes, and Arma in the background for more than 30 seconds. Tell us in [#16](https://github.com/SgtFoose/AthenaRemastered/issues/16) what you find.
- BattlEye: use `-noBE` (singleplayer / LAN / servers without BattlEye)
- Projectile tracking with a laze works well. Without a laze, the first shot of a fire mission is still a fixed-range guess; real in-flight tracking is planned.
- Map styles Ground and Pilot are being reworked
