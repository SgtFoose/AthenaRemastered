private ["_name", "_desc", "_author", "_world", "_player", "_steamID", "_isMulti"];

//initialize map render completion tracking
ATHENA_ROADS_DONE    = false;
ATHENA_FORESTS_DONE  = false;
ATHENA_LOCS_DONE     = false;

systemChat "Athena Remastered: Connected. Requesting map data...";

//mission
_name = getText (missionConfigFile >> "OnLoadName");
_author = getText (missionConfigFile >> "Author");
_world = worldName;
_desc = getText (missionConfigFile >> "OnLoadMission");

//player
_player = profileName;
_steamID = getPlayerUID player;

//state
_isMulti = isMultiplayer;

//Report the end of the mission: the mission display (IDD 46) closes when it ends, is
//aborted or restarts. This lets the backend tell "ended" (clear the map) from "paused"
//(keep it), because in both cases the updates stop. Once per display: this script runs
//again when the backend asks for the mission.
private _missionDisplay = findDisplay 46;
if !(_missionDisplay isEqualTo (uiNamespace getVariable ["ATH_endReportDisplay", displayNull])) then {
        _missionDisplay displayAddEventHandler ["Unload", { "AthenaServer" callExtension ["put", ["missionend"]]; }];
        uiNamespace setVariable ["ATH_endReportDisplay", _missionDisplay];
};

//push mission; the last argument tells the backend that "missionend" will follow
"AthenaServer" callExtension ["put", ["mission", _name, _author, _world, _desc, _isMulti, _player, _steamID, true]];
