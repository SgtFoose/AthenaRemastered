// Athena Remastered — Register the visibility settings in CBA Addon Options.
//
// Runs only when CBA_A3 is loaded: CBA calls it in preInit through the class
// Extended_PreInit_EventHandlers in config.cpp. Without CBA, Arma ignores that class,
// so CBA stays optional.
//
// CBA writes each value to the missionNamespace variable with the setting's name,
// where Mission\getVisibilitySettings.sqf reads it. A mission parameter with the
// same name in description.ext takes precedence.
//
// isGlobal = 1: in multiplayer all clients share the server's value, so a player
// can't switch off the fog of war for themselves.

if (isNil "CBA_fnc_addSetting") exitWith {};

private _category = "Athena Remastered";
private _isGlobal = 1;
private _modes = [0, 1, 2, 3, 4, 5];
private _modeNames = [
        "Always",
        "When spotted (live position)",
        "When spotted (last known position)",
        "Within range",
        "When spotted or within range (live position)",
        "Never"
];

// The defaults must match Mission\getVisibilitySettings.sqf. The + copies the arrays:
// CBA keeps and modifies the label array it is given.
["ATH_visOwn", "LIST",
        ["Show own side", "When units of your own side appear on the Athena map. Your own group is always visible."],
        _category, [+_modes, +_modeNames, 0], _isGlobal] call CBA_fnc_addSetting;
["ATH_visOthers", "LIST",
        ["Show other sides", "When units of all other sides appear on the Athena map. Spotted = known to your group."],
        _category, [+_modes, +_modeNames, 1], _isGlobal] call CBA_fnc_addSetting;
["ATH_visRange", "SLIDER",
        ["Range (m)", "Distance for the modes that use a range."],
        _category, [0, 10000, 1000, 0], _isGlobal] call CBA_fnc_addSetting;
["ATH_visMemory", "SLIDER",
        ["Last known position: keep for (s)", "How long a marker stays on the map after contact is lost."],
        _category, [0, 1800, 120, 0], _isGlobal] call CBA_fnc_addSetting;

// Side switches: off = never show that side, unless it is the player's own side.
{
        _x params ["_name", "_label"];
        [_name, "CHECKBOX",
                [format ["Allow %1 on the map", _label], "Off: never show this side, unless it is your own side."],
                _category, true, _isGlobal] call CBA_fnc_addSetting;
} forEach [
        ["ATH_showWest", "WEST (BLUFOR)"],
        ["ATH_showEast", "EAST (OPFOR)"],
        ["ATH_showGuer", "GUER (Independent)"],
        ["ATH_showCiv", "CIV (Civilian)"]
];
