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
//   [9] mode WEST, [10] mode EAST, [11] mode GUER, [12] mode CIV, [13] the player's side

private _settings = [] call ATH_fnc_VisibilitySettings;
_settings params ["_visOwn", "_visOthers", "_visRange", "_visMemory", "_sideModes", "_spottedBy", "_threshold"];

private _ownSide = side (group player);
private _sides = [west, east, independent, civilian];
// Mode that applies to each side for this player; for the own side that is ATH_visOwn.
private _modes = _sides apply { [_x, _settings] call ATH_fnc_VisibilityMode };

if ((player getVariable ["ATHENA_SCOPE", 1]) == 64) then {
        _visOwn = -1;
        _visOthers = -1;
        _modes = [-1, -1, -1, -1];
};

// ORBAT tabs: a side is only switched off when it is never shown. The own side always
// keeps its tab, because the player's own group is always visible.
private _shown = [];
{
        _shown pushBack str ((_x isEqualTo _ownSide) || {(_modes select _forEachIndex) != 5});
} forEach _sides;
_shown params ["_shownWest", "_shownEast", "_shownGuer", "_shownCiv"];

private _values = [
        _shownEast,
        _shownGuer,
        _shownCiv,
        _visOwn,
        _visOthers,
        _visRange,
        _shownWest,
        _spottedBy,
        _threshold
] + _modes + [str _ownSide];

if (_values isEqualTo (missionNamespace getVariable ["ATH_lastSentSettings", []])) exitWith {};

// Only remember the values when the backend accepted them, so a failed call is retried.
private _response = "AthenaServer" callExtension ["put", ["settings"] + _values];
if ((_response param [1, -1]) == 0) then {
        missionNamespace setVariable ["ATH_lastSentSettings", _values];
};
