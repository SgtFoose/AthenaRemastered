# Visibility settings (fog of war)

For mission makers and players who want to control which units appear on the Athena map.

Hidden units are filtered inside Arma. They are never sent to the Athena server, so no browser or tablet can show them.

> **Changed in the version after 1.2.1:** without any settings, the map shows your own side completely and other sides **only when your side has spotted them**. To see everything again, set `ATH_visOthers` to `0`.

## Where to set it

| Way | For whom |
|---|---|
| **Mission parameters** in `description.ext` | Mission makers. Always win over CBA. |
| **CBA Addon Options** → *Athena Remastered* | Players and server admins, when [CBA_A3](https://github.com/CBATeam/CBA_A3) is loaded. Works in missions you did not make. In multiplayer the server's values apply to everyone. |

The browser shows the active settings under **VISIBILITY** but cannot change them.

## With or without CBA_A3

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

## Settings

| Name | Meaning | Default |
|---|---|---|
| `ATH_visOwn` | Mode for your own side | `0` |
| `ATH_visOthers` | Mode for all other sides, including friendly GUER and civilians | `1` |
| `ATH_visWest`, `ATH_visEast`, `ATH_visGuer`, `ATH_visCiv` | Mode for that side only. `-1` = same as `ATH_visOthers`. Ignored for your own side, which follows `ATH_visOwn` | `-1` |
| `ATH_visSpottedBy` | Who has to spot units of other sides: `0` = your whole side, `1` = only your group | `0` |
| `ATH_visThreshold` | How well a unit must be known before it counts as spotted: Arma's `knowsAbout` scale, 0 to 4. Higher = harder to spot. As a mission parameter, use tenths: `15` = 1.5 | `1.5` |
| `ATH_visRange` | Distance in metres for modes 3 and 4 | `1000` |
| `ATH_visMemory` | Mode 2: seconds a marker stays after contact is lost | `120` |
| `ATH_showWest`, `ATH_showEast`, `ATH_showGuer`, `ATH_showCiv` | Older switch, not in the CBA menu: `0` = never show this side, whatever its mode is | `1` |

| Mode | A unit is shown... |
|---|---|
| `0` | always |
| `1` | while it is spotted, at its live position |
| `2` | at its live position while in sight, then at its last known position, fading out until `ATH_visMemory` runs out |
| `3` | within `ATH_visRange` metres of you |
| `4` | when mode 1 or mode 3 applies |
| `5` | never |

Good to know:

- You, your own group and everyone in your vehicle are always shown.
- The `ATH_show...` switches never hide your **own** side.
- "Spotted" uses Arma's own knowledge (`knowsAbout`): what the game thinks your side or group knows, including what AI units see.
- **Seeing an enemy yourself is not always enough**, not even through binoculars. The unit appears when the game rates it as known well enough (`ATH_visThreshold`), and that takes longer at a distance. If your difficulty shows known enemies on the in-game map, compare the two: a contact can be there earlier as a purple icon, while the game does not know its side yet. In our first test with the default threshold, the unit appeared in Athena when it turned red on the in-game map. A lower threshold shows units sooner, but Athena may then show their side before the game does.
- Units of your **own** side always count as spotted by your group, whatever `ATH_visSpottedBy` says. A side knows its own units, so otherwise they would all be shown.
- Athena and the in-game map are not identical. In our test, a civilian was in Athena but not on the in-game map. Set `ATH_visCiv` to `5` if you don't want civilians.
- Shots, kills and waypoints of hidden units are not shown either. For a side with a mode other than `0`, waypoints are only shown for your own group.
- When you kill a unit that was not on your map, the kill feed says "Unknown unit".

## Example: play EAST, see only the EAST and GUER units you are aware of

Here "aware of" means known to your own group. Set `ATH_visSpottedBy` to `0` to also see what the rest of your side has spotted.

Put this in `description.ext` in your mission folder. If the file already has a `class Params`, add the inner classes to it; a second `class Params` causes an error.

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

In multiplayer the admin can change these in the lobby under *Parameters*. In singleplayer the `default` values are used.

The other settings work the same way:

```cpp
    class ATH_visCiv // also: ATH_visWest, ATH_visEast, ATH_visGuer
    {
        title = "Athena: show CIV";
        values[] = {-1, 0, 1, 2, 3, 4, 5};
        texts[] = {"Same as other sides", "Always", "Spotted (live)", "Spotted (last known position)", "Within range", "Spotted or within range", "Never"};
        default = 5;
    };
    class ATH_visThreshold
    {
        title = "Athena: detection threshold";
        values[] = {5, 10, 15, 20, 30, 40}; // above 4 = tenths: 15 is 1.5
        texts[] = {"0.5", "1.0", "1.5 (default)", "2.0", "3.0", "4.0"};
        default = 15;
    };
    class ATH_visRange
    {
        title = "Athena: range (m)";
        values[] = {250, 500, 1000, 2000, 5000};
        texts[] = {"250", "500", "1000", "2000", "5000"};
        default = 1000;
    };
    class ATH_visMemory
    {
        title = "Athena: keep last known position (s)";
        values[] = {30, 60, 120, 300, 600};
        texts[] = {"30 s", "1 min", "2 min", "5 min", "10 min"};
        default = 120;
    };
```

## More examples

| Goal | Settings |
|---|---|
| Everything visible, as in 1.2.1 and older | `ATH_visOthers = 0` |
| Stricter: only what your own group sees clearly | `ATH_visSpottedBy = 1`, `ATH_visThreshold = 25` |
| Realistic: contacts stay where you last saw them for 5 minutes | `ATH_visOthers = 2`, `ATH_visMemory = 300` |
| Only your own side | `ATH_visOthers = 5` |
| No civilians, the rest when spotted | `ATH_visCiv = 5` |
| Friendly GUER always, enemies when spotted | `ATH_visGuer = 0` |
| EAST at its last known position, GUER within range | `ATH_visEast = 2`, `ATH_visGuer = 3` |
| Only your own group | `ATH_visOwn = 5`, `ATH_visOthers = 5` |
| Everything within 500 m | `ATH_visOwn = 3`, `ATH_visOthers = 3`, `ATH_visRange = 500` |

## For scripters

- Without CBA, a mission script can set the same names: `missionNamespace setVariable ["ATH_visOthers", 2];`. Changes apply within a few seconds.
- `player setVariable ["ATHENA_SCOPE", 64];` turns the filter off and shows exactly the units you put in the player variable `ATHENA_SCOPE_UNITS`.
- `missionNamespace setVariable ["ATHENA_DEBUG_VIS", true];` writes one `ATHENA_VISDBG` line per unit to the RPT log every 2 seconds. Only use it for testing.
