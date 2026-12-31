// Athena Remastered — Which visibility mode applies to the units of one side?
//
// Pipeline: used by filterVisible.sqf (units), getGroups.sqf (waypoints) and
// sendSettings.sqf (the browser's status block), so all three follow the same rule:
//   own side              -> ATH_visOwn
//   WEST, EAST, GUER, CIV -> that side's own mode (ATH_visWest, ...), or ATH_visOthers
//   anything else         -> ATH_visOthers
//
// Parameters:
//   0: SIDE   side of the unit's GROUP ("side _unit" turns CIV for dead, unconscious
//             or captive units)
//   1: ARRAY  settings from ATH_fnc_VisibilitySettings; [] = no filter (scope 64)
// Returns: NUMBER mode 0..5, see getVisibilitySettings.sqf
// Side effects: none

params ["_side", "_settings"];

if (_settings isEqualTo []) exitWith { 0 };
if (_side isEqualTo (side (group player))) exitWith { _settings select 0 };

// Same order as the side modes in getVisibilitySettings.sqf.
private _index = [west, east, independent, civilian] find _side;
if (_index < 0) exitWith { _settings select 1 };

(_settings select 4) select _index
