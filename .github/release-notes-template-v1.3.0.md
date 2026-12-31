# Athena Remastered v1.3.0

Fog of war: you decide which units appear on the map.

> **The map looks different after this update.** You still see your whole own side, but units of other sides appear only when your side has spotted them. Want to see everything again? Set **Show other sides** to **Always** in CBA Addon Options, or use `ATH_visOthers = 0` in `description.ext`.

![The Athena Remastered visibility settings in CBA Addon Options](https://raw.githubusercontent.com/SgtFoose/AthenaRemastered/main/Images/Athena%20Remastered%20v1.3.0%20Fog%20of%20War%20Settings.jpg)
*The settings in CBA Addon Options, on the SERVER tab. Two values are an example, not the default: GUER is shown within range, and last known positions are kept for 30 seconds.*

![Athena Remastered map of Stratis with vehicles of all four sides and the VISIBILITY block set to always](https://raw.githubusercontent.com/SgtFoose/AthenaRemastered/main/Images/Athena%20Remastered%20v1.3.0%20All%20Sides%20Visible.jpg)
*The map of Stratis with Show other sides on Always: WEST in blue, EAST in red, GUER in green and CIV in purple. The VISIBILITY block on the right shows the active rules.*

## What's new in v1.3.0

- **Choose when units appear**, separately for your own side and for the others: always, when spotted (live or last known position), within a range, when spotted or within a range, or never
- **A mode per side:** give WEST, EAST, GUER or CIV its own rule, for example CIV never
- **Last known position:** a contact you lost stays where it was last seen and slowly fades out
- Choose who has to spot the enemy (your whole side or only your group) and how easily a unit counts as spotted
- Set it in **CBA Addon Options** or in your own mission's `description.ext`. CBA_A3 is optional; you only need it for the menu in the game.
- A read-only **VISIBILITY** block in the browser shows which rules are active
- Shots, kills and waypoints follow the same rules, so they don't give away hidden units

Hidden units are filtered inside Arma and never reach the server, so no browser or tablet can show them.

**Good to know:** seeing an enemy yourself is not always enough. Arma has to register him as known first, and that takes longer at a distance. Lower the detection threshold to show units sooner.

Guides: [visibility settings with copy-paste examples](https://github.com/SgtFoose/AthenaRemastered/blob/main/docs/MISSION_SETTINGS.md) · [user guide](https://github.com/SgtFoose/AthenaRemastered/blob/main/docs/USER_GUIDE.md)

## Also in Athena: Who's Shooting

Not new, but never shown before: a unit that fires gets a red, pulsing ring for 2 to 3 seconds after each shot. You see at a glance who is shooting, on both sides.

![Athena Remastered map during a firefight: every unit that is firing has a red ring around its marker](https://raw.githubusercontent.com/SgtFoose/AthenaRemastered/main/Images/Athena%20Remastered%20v1.3.0%20Whos%20Shooting.jpg)
*Who's Shooting in a firefight on Stratis: the red rings show who is firing right now, on both sides.*

## What's fixed

- The map could disappear during a mission, when the server received nothing from the game for more than 30 seconds, and did not come back. It now stays, and is cleared when the mission ends.
- After a restart of the server during a mission, the browser kept "waiting for a mission"
- `ATH_showEast`, `ATH_showGuer` and `ATH_showCiv` only disabled the ORBAT tab. They now really hide that side.
- Units and vehicles that a mission removed stayed on the map forever
- Groups without visible members were still counted in the left panel
- Captive or unconscious units could show up as civilians
- Fire Control listed soldiers who only fired a rifle, the Katiba

Requested by a player in [#16](https://github.com/SgtFoose/AthenaRemastered/issues/16). Thank you!

> **Do not load Bus's original Athena mod** (*Athena - An Arma 2nd Screen Application*) at the same time as Athena Remastered. Both use the same internal name and get in each other's way.

## Quick Start

### What you need

- A Windows 10/11 PC that runs Arma 3
- Optional: a phone or tablet on the same Wi-Fi/network as the PC
- Optional: **Athena Desktop** by Bus. If a map was ever exported with it, Athena Remastered uses that export for the forest overlay.

The easiest way to install is the [Steam Workshop item](https://steamcommunity.com/sharedfiles/filedetails/?id=3687225607). Use the download below if you don't use the Workshop.

### Install from this release

1. Scroll down to **Assets** and download **AthenaRemastered-v1.3.0.zip**.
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

The `AthenaServer_x64.dll` extension is not on BattlEye's allowlist. Use **`-noBE`** for singleplayer and LAN, or play on servers without BattlEye. The DLL is unchanged since v1.1.5.

### Troubleshooting

| Problem | What to do |
|---|---|
| The page does not load | Make sure the server console is open, wait a few seconds, then refresh. |
| The map stays on the welcome screen | Start or join a mission. The map only appears while a mission is running (not in the main menu or editor). |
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

- Fog of war is tested in Arma in singleplayer only. Not tested yet: multiplayer, the settings in `description.ext`, the range modes, and Arma in the background for more than 30 seconds. Tell us in [#16](https://github.com/SgtFoose/AthenaRemastered/issues/16) what you find.
- BattlEye: use `-noBE` (singleplayer / LAN / servers without BattlEye)
- Projectile tracking with a laze works well. Without a laze, the first shot of a fire mission is still a fixed-range guess; real in-flight tracking is planned.
- Map styles Ground and Pilot are being reworked
