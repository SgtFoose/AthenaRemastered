// Athena Remastered — Read the unit visibility ("fog of war") settings.
//
// Pipeline: this script -> monitorScope.sqf (filters the tracked units with it)
// and sendSettings.sqf (reports it to the backend for the browser's status line).
//
// Every setting has ONE name, used in three places. The first that exists wins:
//   1. mission parameter      class <name> in "class Params" of description.ext
//   2. missionNamespace value set by CBA Addon Options (initSettings.sqf), or by a
//                             mission script when CBA is not loaded
//   3. the default below
// Full documentation for mission makers: docs/MISSION_SETTINGS.md
//
// Visibility modes (ATH_visOwn, ATH_visOthers, and ATH_visWest/East/Guer/Civ per side):
//   0 always | 1 spotted, live position | 2 spotted, last known position
//   3 within range | 4 spotted or within range, live position | 5 never
//
// Parameters: none
// Returns: ARRAY [visOwn, visOthers, visRange (m), visMemory (s),
//                 [modeWest, modeEast, modeGuer, modeCiv],
//                 spottedBy (0 = whole side, 1 = own group), threshold (0..4)]
//          The modes per side are final: "same as other sides" is already filled in.
//          Use ATH_fnc_VisibilityMode to look one up; it also handles the own side.
// Side effects: none

// Reads one setting as a number. CBA checkboxes are BOOLs, mission params are numbers.
private _read = {
        params ["_name", "_default"];
        private _value = if (isClass (missionConfigFile >> "Params" >> _name)) then {
                _name call BIS_fnc_getParamValue
        } else {
                missionNamespace getVariable [_name, _default]
        };
        if (_value isEqualType true) then { _value = [0, 1] select _value; };
        // A mission script may have stored something unusable; fall back to the default.
        if !(_value isEqualType 0) then { _value = _default; };
        _value
};

// Clamp the modes, so a typo in description.ext can't select a mode that doesn't exist.
private _visOwn    = ((round (["ATH_visOwn", 0] call _read)) max 0) min 5;
private _visOthers = ((round (["ATH_visOthers", 1] call _read)) max 0) min 5;

// Mode per side. -1 (default) = same as ATH_visOthers. ATH_show<side> = 0 is the older
// on/off switch for mission makers (v1.2.1 and before) and always means "never".
private _sideModes = [
        ["ATH_visWest", "ATH_showWest"],
        ["ATH_visEast", "ATH_showEast"],
        ["ATH_visGuer", "ATH_showGuer"],
        ["ATH_visCiv",  "ATH_showCiv"]
] apply {
        _x params ["_modeName", "_switchName"];
        private _mode = round ([_modeName, -1] call _read);
        if (_mode < 0) then { _mode = _visOthers; };
        if (([_switchName, 1] call _read) <= 0) then { _mode = 5; };
        _mode min 5
};

// Minimum knowsAbout value (engine scale 0..4) that counts as "spotted". Mission
// parameters are meant for whole numbers, so anything above 4 is read as tenths:
// 15 = 1.5. Default 1.5 as proposed in GitHub issue #16.
private _threshold = ["ATH_visThreshold", 1.5] call _read;
if (_threshold > 4) then { _threshold = _threshold / 10; };
_threshold = (_threshold max 0) min 4;

[
        _visOwn,
        _visOthers,
        (["ATH_visRange", 1000] call _read) max 0,
        (["ATH_visMemory", 120] call _read) max 0,
        _sideModes,
        [0, 1] select ((["ATH_visSpottedBy", 0] call _read) > 0),
        _threshold
]
