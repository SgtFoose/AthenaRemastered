// Athena Remastered — Send the visibility settings to the backend.
//
// Pipeline: ATH_fnc_VisibilitySettings -> "put settings" -> GameController ->
// SignalR "ServerSettings" -> ORBAT tabs and the browser's read-only visibility
// status. The filtering itself happens in game (Mission\filterVisible.sqf); these
// values only explain to the user what the map shows.
//
// Called once from init.sqf and on every monitorScope.sqf pass; it only sends when
// a value changed. How to set the parameters: docs/MISSION_SETTINGS.md
//
// Parameters: none. Returns: nothing.
// Side effects: remembers the last sent values in ATH_lastSentSettings.
//
// "put settings" arguments:
//   [0] showEast, [1] showGuer, [2] showCiv  (BOOL as text; all that v1.2.1 sent)
//   [3] visOwn, [4] visOthers  (mode 0..5; -1 = units hand-picked by a mission script)
//   [5] visRange (m), [6] showWest
//   [7] spottedBy (0 = whole side, 1 = own group), [8] threshold (knowsAbout, 0..4)

([] call ATH_fnc_VisibilitySettings) params ["_visOwn", "_visOthers", "_visRange", "_visMemory", "_showWest", "_showEast", "_showGuer", "_showCiv", "_spottedBy", "_threshold"];

if ((player getVariable ["ATHENA_SCOPE", 1]) == 64) then {
        _visOwn = -1;
        _visOthers = -1;
        _showWest = true; _showEast = true; _showGuer = true; _showCiv = true;
};

// What the player really gets to see: the own side is never switched off, and mode 5
// (never) hides every other side.
private _ownSide = side (group player);
private _isShown = {
        params ["_side", "_switch"];
        (_side isEqualTo _ownSide) || {_switch && {_visOthers != 5}}
};

private _values = [
        str ([east, _showEast] call _isShown),
        str ([independent, _showGuer] call _isShown),
        str ([civilian, _showCiv] call _isShown),
        _visOwn,
        _visOthers,
        _visRange,
        str ([west, _showWest] call _isShown),
        _spottedBy,
        _threshold
];

if (_values isEqualTo (missionNamespace getVariable ["ATH_lastSentSettings", []])) exitWith {};

// Only remember the values when the backend accepted them, so a failed call is retried.
private _response = "AthenaServer" callExtension ["put", ["settings"] + _values];
if ((_response param [1, -1]) == 0) then {
        missionNamespace setVariable ["ATH_lastSentSettings", _values];
};
