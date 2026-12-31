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
        ["Show other sides", "When units of all other sides appear on the Athena map. For who has to spot them, see Spotted by."],
        _category, [+_modes, +_modeNames, 1], _isGlobal] call CBA_fnc_addSetting;
["ATH_visSpottedBy", "LIST",
        ["Spotted by", "Who has to spot units of other sides. Units of your own side always count as spotted by your group."],
        _category, [[0, 1], ["My whole side", "Only my group"], 0], _isGlobal] call CBA_fnc_addSetting;
["ATH_visThreshold", "SLIDER",
        ["Spotted: detection threshold", "How well a unit must be known (Arma's knowsAbout scale, 0 to 4). Higher = harder to spot."],
        _category, [0, 4, 1.5, 1], _isGlobal] call CBA_fnc_addSetting;
["ATH_visRange", "SLIDER",
        ["Range (m)", "Distance for the modes that use a range."],
        _category, [0, 10000, 1000, 0], _isGlobal] call CBA_fnc_addSetting;
["ATH_visMemory", "SLIDER",
        ["Last known position: keep for (s)", "How long a marker stays on the map after contact is lost."],
        _category, [0, 1800, 120, 0], _isGlobal] call CBA_fnc_addSetting;

// A mode per side, for example "EAST when spotted, CIV never". The player's own side
// ignores it and follows "Show own side". Replaces the on/off switches ATH_showWest etc.
// in this menu; those keep working as mission parameters.
{
        _x params ["_name", "_label"];
        [_name, "LIST",
                [_label, "When units of this side appear, if that differs from Show other sides. Ignored for your own side."],
                _category, [[-1] + _modes, ["Same as Show other sides"] + _modeNames, 0], _isGlobal] call CBA_fnc_addSetting;
} forEach [
        ["ATH_visWest", "Show WEST (BLUFOR)"],
        ["ATH_visEast", "Show EAST (OPFOR)"],
        ["ATH_visGuer", "Show GUER (Independent)"],
        ["ATH_visCiv", "Show CIV (Civilian)"]
];
