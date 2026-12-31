# Fog of war test build 2

**This is a test build.** Tested in Arma in singleplayer: hidden and spotted enemies, and changing **Show other sides** in CBA Addon Options. Not tested yet: multiplayer, `description.ext` and most of the other modes, so expect bugs. If you just want to play, use [v1.2.1](https://github.com/SgtFoose/AthenaRemastered/releases/tag/v1.2.1) or the [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3687225607).

Requested in [#16](https://github.com/SgtFoose/AthenaRemastered/issues/16): only see the units you are aware of.

## What's new

- **The map no longer shows every unit by default.** You see your whole own side. Units of other sides appear only when your side has spotted them.
- You choose, for your own side and for the other sides: always, when spotted (live or last known position), within range, when spotted or within range, or never.
- You choose who has to spot the enemy (your whole side or only your group) and how easily (detection threshold on Arma's `knowsAbout` scale, default 1.5).
- Set it in **CBA Addon Options** (CBA_A3 is optional) or in `description.ext`.
- `ATH_showEast`, `ATH_showGuer` and `ATH_showCiv` now really hide that side on the map. Before, they only disabled its ORBAT tab. `ATH_showWest` is new.
- The right panel shows the active rules under **VISIBILITY**.
- Units and vehicles that a mission removes no longer stay on the map.

To see everything again: set **Show other sides** to **Always**, or `ATH_visOthers = 0` in the mission.

## Install

1. Under **Assets**, download the zip. Right-click it → **Properties** → tick **Unblock** (if shown), then extract it.
2. Move `@AthenaRemastered` to your Arma 3 folder. If that folder already exists there, rename the old one first.
3. In the Arma 3 Launcher: **Mods** → **...** → **Add local mod...** → select the folder. **Untick the Workshop version of Athena Remastered.**
4. Start `@AthenaRemastered\Server\AthenaRemastered.Server.exe` **from this download**, not the one from the Workshop.
5. Start Arma 3 with `-noBE` and play a mission.

Check that the bottom of the left panel shows `v1.2.1-test (__SHA__)`.

The addon is **not signed**: use it in singleplayer or on your own LAN, not on servers that check signatures.

Full instructions: [user guide](https://github.com/SgtFoose/AthenaRemastered/blob/fog-of-war-test-2/docs/USER_GUIDE.md) · [all settings, with `description.ext` examples](https://github.com/SgtFoose/AthenaRemastered/blob/fog-of-war-test-2/docs/MISSION_SETTINGS.md)

## What to test

1. Start a mission with enemies far away. They should not be on the map.
2. Spot one. It appears once Arma registers it as known, which can take longer than your own eyes need. Too early or too late? Try another detection threshold.
3. Break contact. When does it disappear? Is that too soon or too late?
4. Let another group of your side spot an enemy. It should appear for you too, unless **Spotted by** is set to only your group.
5. Try "last known position": the marker should stay where you last saw the unit, then disappear after 2 minutes.
6. Try "when spotted" for your own side. Do nearby friendly groups appear, and distant ones not?
7. Multiplayer: does it also work when another player leads your group, and for enemies spotted by other players on your side?

## Report back

Post in [#16](https://github.com/SgtFoose/AthenaRemastered/issues/16): your side, singleplayer or multiplayer, your settings (the **VISIBILITY** block), what you expected and what you saw.

Extra detail helps a lot. Run this in the debug console, play for a minute, and add the `ATHENA_VISDBG` lines from the newest `.rpt` file in `%LOCALAPPDATA%\Arma 3`:

```sqf
missionNamespace setVariable ["ATHENA_DEBUG_VIS", true];
```

Remove your Windows user name, player names and server names before you post a log.
