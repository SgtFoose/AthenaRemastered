// Athena Remastered — Report a kill to the backend (kill feed, removal from the map).
//
// Called by the MPKilled handler that loopEvents.sqf adds to ALL units, on every
// client. Fog of war: only kills the player can know about are reported (a visible
// victim, or the player's own kill), and a killer the player can't see is sent as ""
// (shown as "?" in the feed).
//
// Parameters: 0: victim, 1: killer, 2: instigator (OBJECTs, may be objNull)

params ["_victim", "_killer", "_instigator"];

// True when the unit's live position is on the map (ATH_frozen: only its last known one).
private _isVisible = {
        params ["_unit"];
        (_unit in (player getVariable ["ATHENA_SCOPE_UNITS", []]))
                && {(_unit getVariable ["ATH_frozen", []]) isEqualTo []}
};
private _byPlayer = !(isNull player) && {player in [_killer, _instigator]};
if !(_byPlayer || {[_victim] call _isVisible}) exitWith {};

private ["_idVictim", "_idKiller", "_idInstigator"];

_idVictim     = "";
_idKiller     = "";
_idInstigator = "";

if (!(isNil "_victim") && {_victim isKindOf "man"}) then { _idVictim = _victim call BIS_fnc_netID };
if (!(isNil "_killer") && {_killer isKindOf "man"} && {[_killer] call _isVisible}) then { _idKiller = _killer call BIS_fnc_netID };
if (!(isNil "_instigator") && {_instigator isKindOf "man"} && {[_instigator] call _isVisible}) then { _idInstigator = _instigator call BIS_fnc_netID };

//push killed event to backend
"AthenaServer" callExtension ["put", ["killed", _idVictim, _idKiller, _idInstigator]];
