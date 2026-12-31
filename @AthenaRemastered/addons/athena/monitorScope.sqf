// Athena Remastered — Decide which units, groups and vehicles are tracked.
//
// Runs as a loop from init.sqf. The result goes into player variables read by the
// exporters (getUnits/getGroups/getVehicles/getUpdates) and event handlers:
//   ATHENA_SCOPE_UNITS, ATHENA_SCOPE_GROUPS, ATHENA_SCOPE_VEHICLES
// Two steps: the scope (ATHENA_SCOPE, see init.sqf) collects units, then the
// visibility settings (fog of war) remove the ones the player may not see.

private ["_scope", "_units", "_groups", "_vehicles", "_liveVehicles", "_settings"];

// Seconds between passes. Was 5 before the fog of war; a spotted unit should show up
// quickly. Keep it below _freshContactS in Mission\filterVisible.sqf.
private _scopeIntervalS = 2;

//enter loop
while {true} do {
        //populate variables
        _scope = player getVariable ["ATHENA_SCOPE", 1];
        _units = player getVariable ["ATHENA_SCOPE_UNITS", []];
        _groups = [];
        _vehicles = [];
        _liveVehicles = [];

        //check scope
        if(_scope != 64) then { _units = [] };

        //collect units based on scope
        switch (_scope) do {
                case 1:  { _units pushBack player };
                case 2:  { _units = units player };
                case 4:  { { if((side _x) == (side player)) then { _units pushBack _x; } } forEach allUnits; };
                case 8:  { { if((side _x) == (side player)) then { _units pushBack leader _x; } } forEach allGroups; };
                case 16: { { _units pushBack _x; } forEach allUnits; };
                case 32: { { _units pushBack leader _x; } forEach allGroups; };
                //case 64: { }; //the variable ATHENA_SCOPE_UNITS should already be populated
        };

        //fog of war. Settings are read again on every pass, so a change in CBA Addon
        //Options applies during the mission. Scope 64 is hand-picked by a mission
        //script and stays exactly as supplied (ATH_visActive = [] means "no filter").
        _settings = [];
        if (_scope != 64) then {
                _settings = [] call ATH_fnc_VisibilitySettings;
                _units = [_units, _settings] call ATH_fnc_FilterVisible;
        } else {
                { _x setVariable ["ATH_frozen", []]; } forEach _units;
        };
        missionNamespace setVariable ["ATH_visActive", _settings]; //read by getGroups.sqf

        //check scope again to see if it contains the player
        _units pushBackUnique player;

        //update public unit list
        player setVariable ["ATHENA_SCOPE_UNITS", _units, false];

        //iterate through units
        {
                //check if unit group is in groups array and if not, add it
                _groups pushBackUnique (group _x);

                //check if unit is in a vehicle. A unit drawn at its last known position
                //keeps the vehicle it was seen in, even if it got out since.
                private _frozen = _x getVariable ["ATH_frozen", []];
                private _vehicle = if (_frozen isEqualTo []) then { objectParent _x } else { _frozen select 2 };
                if (!isNull _vehicle) then {
                        _vehicles pushBackUnique _vehicle;
                        if (_frozen isEqualTo []) then {
                                _liveVehicles pushBackUnique _vehicle;
                        } else {
                                _vehicle setVariable ["ATH_frozen", _frozen];
                        };
                };
        } forEach _units;

        //one visible occupant is enough to show the vehicle's live position
        { _x setVariable ["ATH_frozen", []]; } forEach _liveVehicles;

        //collect placed mines so they show on the map
        { _vehicles pushBackUnique _x; } forEach allMines;

        //update public lists
        player setVariable ["ATHENA_SCOPE_GROUPS", _groups, false];
        player setVariable ["ATHENA_SCOPE_VEHICLES", _vehicles, false];

        //tell the backend when a setting changed (sends nothing otherwise)
        [] call ATH_fnc_SendSettings;

        //wait a tick and do it all over again
        sleep _scopeIntervalS;
};
