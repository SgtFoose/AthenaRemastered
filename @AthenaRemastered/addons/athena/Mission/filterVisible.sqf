// Athena Remastered — Fog of war: keep only the units the player may see on the map.
//
// Pipeline: monitorScope.sqf collects the units in scope -> this filter -> the
// player variable ATHENA_SCOPE_UNITS, which every exporter reads. Hidden units are
// therefore never sent to the backend, so no browser can show them.
//
// Parameters:
//   0: ARRAY of units in scope
//   1: ARRAY settings from ATH_fnc_VisibilitySettings
// Returns: ARRAY of visible units
// Side effects (local variables on the units, never broadcast):
//   ATH_lastKnown  [posASL, dir, vehicle, time] of the last contact (mode 2 only)
//   ATH_frozen     the same array while the unit must be drawn at that last known
//                  position, [] while its live position may be sent

params ["_units", "_settings"];
_settings params ["_visOwn", "_visOthers", "_visRange", "_visMemory", "_showWest", "_showEast", "_showGuer", "_showCiv", "_spottedBy", "_threshold"];

// Mode 2: a target seen at most this many seconds ago counts as in sight. Must be
// longer than the 2 s loop of monitorScope.sqf, or markers would flicker.
private _freshContactS = 5;
// Per-unit RPT lines for tuning (ATHENA_VISDBG). Off by default; enable with
//   missionNamespace setVariable ["ATHENA_DEBUG_VIS", true];
private _debug = missionNamespace getVariable ["ATHENA_DEBUG_VIS", false];

private _ownGroup = group player;
private _ownSide = side _ownGroup;
private _groupUnits = units _ownGroup;
// Who can have a target in sight (mode 2). For "spotted by the whole side" only the
// leaders of the other groups are asked: every unit against every target gets too
// expensive in large missions.
private _sideObservers = _groupUnits + ((allGroups select {
        ((side _x) isEqualTo _ownSide) && {!(_x isEqualTo _ownGroup)}
}) apply { leader _x });
private _visible = [];

{
        private _unit = _x;
        // Arma stores knowledge about the vehicle, not about the crew inside it.
        private _target = vehicle _unit;
        // Side of the GROUP: "side _unit" turns CIV for dead, unconscious or captive units.
        private _side = side (group _unit);

        private _mode = _visOthers;
        if (_side isEqualTo _ownSide) then {
                _mode = _visOwn;
        } else {
                // Side switches only apply to other sides, so a mission with
                // ATH_showEast = 0 (made for BLUFOR players) still works for an EAST player.
                private _sideShown = switch (_side) do {
                        case west:        { _showWest };
                        case east:        { _showEast };
                        case independent: { _showGuer };
                        case civilian:    { _showCiv };
                        default           { true };
                };
                if (!_sideShown) then { _mode = 5; };
        };
        // The player's own group and everyone in the player's vehicle are always visible.
        if (((group _unit) isEqualTo _ownGroup) || {_target isEqualTo (vehicle player)}) then { _mode = 0; };

        // Units of the own side are always judged by the own group: a side trivially
        // knows its own units, so "spotted by my side" would show all of them.
        private _bySide = (_spottedBy == 0) && {!(_side isEqualTo _ownSide)};

        // "player knowsAbout" gives the knowledge of the player's group. The command only
        // works properly for a LOCAL unit, and the player is the one unit that is always
        // local; so the side value (possibly incomplete on a multiplayer client) can only
        // add to it.
        private _knowledge = 0;
        if (_mode in [1, 2, 4]) then {
                _knowledge = player knowsAbout _target;
                if (_bySide) then { _knowledge = _knowledge max (_ownSide knowsAbout _target); };
        };
        // "> 0": with a threshold of 0 a target nobody knows must still stay hidden.
        private _known = (_knowledge > 0) && {_knowledge >= _threshold};

        private _show = false;
        private _frozen = [];
        switch (_mode) do {
                case 0: { _show = true; };
                case 1: { _show = _known; };
                case 2: {
                        private _lastKnown = _unit getVariable ["ATH_lastKnown", []];
                        // In sight = seen moments ago by one of the observers. targetKnowledge
                        // element 2 is the time of the last sighting (negative = never seen).
                        private _observers = if (_bySide) then { _sideObservers } else { _groupUnits };
                        private _inSight = _known && {(_observers findIf {
                                private _lastSeen = (_x targetKnowledge _target) param [2, -1];
                                (_lastSeen >= 0) && {(time - _lastSeen) <= _freshContactS}
                        }) >= 0};

                        // Record the position while in sight. A target that is known but was never
                        // seen (reported by others) gets one snapshot of where it was reported.
                        if (_inSight || {_known && {_lastKnown isEqualTo []}}) then {
                                _lastKnown = [getPosASL _target, getDir _target, objectParent _unit, time];
                                _unit setVariable ["ATH_lastKnown", _lastKnown];
                        };

                        if (_inSight) then {
                                _show = true;
                        } else {
                                if !(_lastKnown isEqualTo []) then {
                                        if ((time - (_lastKnown select 3)) <= _visMemory) then {
                                                _show = true;
                                                _frozen = _lastKnown;
                                        } else {
                                                // Expired. While the game still knows the target the old snapshot is
                                                // kept: clearing it would take a new one above and give away the
                                                // current position of a unit nobody sees.
                                                if (!_known) then { _unit setVariable ["ATH_lastKnown", []]; };
                                        };
                                };
                        };
                };
                case 3: { _show = (player distance2D _target) <= _visRange; };
                case 4: { _show = _known || {(player distance2D _target) <= _visRange}; };
        };

        // Leaving mode 2 (setting changed, unit joined the group) drops the old contact.
        if (_mode != 2 && {!((_unit getVariable ["ATH_lastKnown", []]) isEqualTo [])}) then {
                _unit setVariable ["ATH_lastKnown", []];
        };
        _unit setVariable ["ATH_frozen", _frozen];
        if (_show) then { _visible pushBack _unit; };

        if (_debug) then {
                diag_log format ["ATHENA_VISDBG|unit=%1|side=%2|mode=%3|dist=%4|groupKnows=%5|sideKnows=%6|threshold=%7|bySide=%8|targetKnowledge=%9|time=%10|show=%11|frozen=%12",
                        _unit, _side, _mode, round (player distance2D _target), player knowsAbout _target,
                        _ownSide knowsAbout _target, _threshold, _bySide,
                        player targetKnowledge _target, time, _show, !(_frozen isEqualTo [])];
        };
} forEach _units;

_visible
