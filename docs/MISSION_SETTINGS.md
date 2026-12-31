# Visibility settings (fog of war)

For mission makers and players who want to control which units appear on the Athena map.

Hidden units are filtered inside Arma. They are never sent to the Athena server, so no browser or tablet can show them.

> **Changed in the version after 1.2.1:** without any settings, the map shows your own side completely and other sides **only when your group has spotted them**. To see everything again, set `ATH_visOthers` to `0`.

## Where to set it

| Way | For whom |
|---|---|
| **Mission parameters** in `description.ext` | Mission makers. Always win over CBA. |
| **CBA Addon Options** → *Athena Remastered* | Players and server admins, when [CBA_A3](https://github.com/CBATeam/CBA_A3) is loaded. Works in missions you did not make. In multiplayer the server's values apply to everyone. |

CBA is optional. The browser shows the active settings under **VISIBILITY** but cannot change them.

## Settings

| Name | Meaning | Default |
|---|---|---|
| `ATH_visOwn` | Mode for your own side | `0` |
| `ATH_visOthers` | Mode for all other sides, including friendly GUER and civilians | `1` |
| `ATH_visRange` | Distance in metres for modes 3 and 4 | `1000` |
| `ATH_visMemory` | Mode 2: seconds a marker stays after contact is lost | `120` |
| `ATH_showWest`, `ATH_showEast`, `ATH_showGuer`, `ATH_showCiv` | `0` = never show this side | `1` |

| Mode | A unit is shown... |
|---|---|
| `0` | always |
| `1` | while your group knows about it, at its live position |
| `2` | at its live position while in sight, then at its last known position until `ATH_visMemory` runs out |
| `3` | within `ATH_visRange` metres of you |
| `4` | when mode 1 or mode 3 applies |
| `5` | never |

Good to know:

- You, your own group and everyone in your vehicle are always shown.
- The `ATH_show...` switches never hide your **own** side.
- "Spotted" uses Arma's own knowledge: what the game thinks your group knows, including what your AI group members see.
- Shots, kills and waypoints of hidden units are not shown either. For a side with a mode other than `0`, waypoints are only shown for your own group.
- When you kill a unit you had not spotted, the kill feed says "Unknown unit".

## Example: play EAST, see only the EAST and GUER units you are aware of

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
| Realistic: contacts stay where you last saw them for 5 minutes | `ATH_visOthers = 2`, `ATH_visMemory = 300` |
| Only friendly forces | `ATH_visOthers = 5` |
| Only your own group | `ATH_visOwn = 5`, `ATH_visOthers = 5` |
| Everything within 500 m | `ATH_visOwn = 3`, `ATH_visOthers = 3`, `ATH_visRange = 500` |

## For scripters

- Without CBA, a mission script can set the same names: `missionNamespace setVariable ["ATH_visOthers", 2];`. Changes apply within a few seconds.
- `player setVariable ["ATHENA_SCOPE", 64];` turns the filter off and shows exactly the units you put in the player variable `ATHENA_SCOPE_UNITS`.
- `missionNamespace setVariable ["ATHENA_SPOTTED_MIN", 1.5];` makes "spotted" stricter (Arma's `knowsAbout` scale, 0 to 4; default 0.5).
- `missionNamespace setVariable ["ATHENA_DEBUG_VIS", true];` writes one `ATHENA_VISDBG` line per unit to the RPT log every 2 seconds. Only use it for testing.
