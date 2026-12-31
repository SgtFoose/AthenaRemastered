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
_settings params ["_visOwn", "_visOthers", "_visRange", "_visMemory", "_showWest", "_showEast", "_showGuer", "_showCiv"];

// Minimum knowsAbout value (engine scale 0..4) that counts as "spotted". Starting
// value, to be tuned in game; override with
//   missionNamespace setVariable ["ATHENA_SPOTTED_MIN", <number>];
private _spottedMin = missionNamespace getVariable ["ATHENA_SPOTTED_MIN", 0.5];
// Mode 2: a target seen at most this many seconds ago counts as in sight. Must be
// longer than the 2 s loop of monitorScope.sqf, or markers would flicker.
private _freshContactS = 5;
// Per-unit RPT lines for tuning (ATHENA_VISDBG). Off by default; enable with
//   missionNamespace setVariable ["ATHENA_DEBUG_VIS", true];
private _debug = missionNamespace getVariable ["ATHENA_DEBUG_VIS", false];

private _ownGroup = group player;
private _ownSide = side _ownGroup;
private _groupUnits = units _ownGroup;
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

        // Knowledge is asked of the player: the commands only work properly for a
        // LOCAL unit, and the player is the one unit that is always local.
        private _known = false;
        if (_mode in [1, 2, 4]) then {
                private _knowledge = player targetKnowledge _target;
                _known = ((_knowledge param [0, false]) || {_knowledge param [1, false]})
                        && {(player knowsAbout _target) >= _spottedMin};
        };

        private _show = false;
        private _frozen = [];
        switch (_mode) do {
                case 0: { _show = true; };
                case 1: { _show = _known; };
                case 2: {
                        private _lastKnown = _unit getVariable ["ATH_lastKnown", []];
                        // Newest sighting by anyone in the group ("time" scale; negative = never seen).
                        private _lastSeen = -1;
                        if (_known) then {
                                {
                                        _lastSeen = _lastSeen max ((_x targetKnowledge _target) param [2, -1]);
                                } forEach _groupUnits;
                        };
                        private _inSight = _known && {_lastSeen >= 0} && {(time - _lastSeen) <= _freshContactS};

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
                diag_log format ["ATHENA_VISDBG|unit=%1|side=%2|mode=%3|dist=%4|knowsAbout=%5|targetKnowledge=%6|time=%7|show=%8|frozen=%9",
                        _unit, _side, _mode, round (player distance2D _target), player knowsAbout _target,
                        player targetKnowledge _target, time, _show, !(_frozen isEqualTo [])];
        };
} forEach _units;

_visible
