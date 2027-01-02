private ["_name", "_function", "_data"];

diag_log "Athena Init: script started";

//check for dedicated server
if (!hasInterface) exitWith { diag_log "Athena Init: no interface, exiting"; };

//Only run in a real mission. This script is a postInit function, so Arma also
//runs it in the Eden editor and in the main menu's background scene. There it
//connected to the backend and triggered a full world export of the editor or
//menu world (seen live on Stratis in Eden and on Malden in the main menu,
//2026-11-22), which stalled the game and showed a map although no mission
//was being played.
//Diagnostics for verifying the checks in the RPT: is3DEN, the main menu
//display (IDD 0) and the mission display (IDD 46).
diag_log format ["Athena Init: context is3DEN=%1 mainMenu=%2 missionDisplay=%3 missionName=%4",
	is3DEN, !isNull (findDisplay 0), !isNull (findDisplay 46), missionName];
//Eden editor: editing, not playing (an editor preview does play the mission, and is3DEN is false there).
if (is3DEN) exitWith { diag_log "Athena Init: Eden editor, not starting"; };
//Main menu background scene vs. a real mission: wait for the mission display
//(RscDisplayMission, IDD 46), which only exists while a mission is being played
//(singleplayer, editor preview, multiplayer client). The main menu's background
//scene never gets it, so there this script just waits harmlessly until the scene
//ends.
//v1.2.0 instead exited when the main menu display (IDD 0) was open. That display
//is still open while a real mission initialises (postInit runs before IDD 46
//exists), so Athena never started in any mission (RPT, Malden, 2026-11-22:
//"context is3DEN=false mainMenu=true missionDisplay=false missionName=Editor...").
if (isNull (findDisplay 46)) then { diag_log "Athena Init: waiting for the mission display (IDD 46)"; };
waitUntil { sleep 0.5; !isNull (findDisplay 46) };
//Safety net in case a background scene does create IDD 46: the menu scenes are
//named like "introExp" / "Malden_intro" and run with the main menu display open.
if (!isNull (findDisplay 0) && {((toLower missionName) find "intro") >= 0}) exitWith {
	diag_log format ["Athena Init: main menu background scene (%1), not starting", missionName];
};
diag_log format ["Athena Init: mission display found, starting (mainMenu=%1 missionName=%2)", !isNull (findDisplay 0), missionName];

//check for player
diag_log "Athena Init: waiting for player...";
waitUntil {!isNull player};
diag_log "Athena Init: player found";

//we maintain a list of available scopes
//1 - Player
//2 - Units in Player Group (including player)
//4 - Units on Player Side (including player)
//8 - Player + Group Leaders on Player Side
//16 - All Units (including player)
//32 - Player + Group Leaders on All Sides
//64 - Specific Units (No automated collection of units, manually supplied by mission editor/scripters)

//set scope variables
player setVariable ["ATHENA_SCOPES", 63, true]; //this is the sum of the scopes you want to be available to the player
player setVariable ["ATHENA_SCOPE", 16, true]; //this is the selected scope
player setVariable ["ATHENA_SCOPE_UNITS", [], false];
player setVariable ["ATHENA_SCOPE_GROUPS", [], false];
player setVariable ["ATHENA_SCOPE_VEHICLES", [], false];

//set whether or not the player is athena 'enabled'
player setVariable ["ATHENA_ENABLED", true, true];

//sleep
sleep 1;

//Wait until the Athena server is running before starting any data flow, and tell the
//player where to find it. Until then nothing may be sent: before 1.3.1 this loop used
//"ping", which succeeds without a server, so the exports started and every call froze
//the game for about 2 seconds.
//"status" answers from the DLL's memory (a background thread checks the server), so
//polling it never makes the game wait.
private _serverReady = false;
private _attempts = 0;
//Seconds between two checks, and between two reminders while the player has not started the server.
private _checkIntervalS = 1;
private _reminderIntervalS = 60;
private _nextReminder = 0; //diag_tickTime of the next reminder; 0 = show the first one at once
private _warnedExtension = false;
private _warnedHost = false;
diag_log "Athena Init: starting handshake loop";
while {!_serverReady} do {
	_attempts = _attempts + 1;
	private _status = ("AthenaServer" callExtension ["status", []]) param [0, ""];
	if (_attempts == 1) then { diag_log format ["Athena Init: server status=%1", _status]; };

	switch (_status) do {
		case "up": {
			_serverReady = true;
			diag_log format ["Athena Init: server is running (attempt %1)", _attempts];
		};

		case "down": {
			//The DLL's first check can still be running: give it a moment before warning.
			if (_attempts > 3 && {diag_tickTime >= _nextReminder}) then {
				_nextReminder = diag_tickTime + _reminderIntervalS;
				[] call ATH_fnc_ServerHint;
			};
		};

		//DLL 2.0.0 and later: AthenaServerSettings.txt points outside this PC and the home network.
		//The setting is only read when Arma starts, so one message is enough.
		case "badhost": {
			if (!_warnedHost) then {
				_warnedHost = true;
				diag_log "Athena Init: the host in AthenaServerSettings.txt is not allowed";
				systemChat "Athena: The host in AthenaServerSettings.txt is not allowed. Use an IP address on this PC or your home network, then restart Arma.";
				hint parseText "<t size='1.1' color='#FF8800'>Athena Remastered</t><br/>The host in AthenaServerSettings.txt is not allowed.<br/>Use 127.0.0.1 (this PC) or the IP address of a PC in your home network, for example 192.168.1.20.<br/>Then restart Arma.";
			};
		};

		//No usable answer: an older DLL without "status", or the DLL did not load at all.
		default {
			private _ping = ("AthenaServer" callExtension ["ping", []]) param [0, ""];
			if (_ping != "") then {
				//Older DLL: the only real check is a request. It blocks the game while
				//the server is down, so don't repeat it as often.
				private _probe = "AthenaServer" callExtension ["put", ["healthcheck"]];
				_serverReady = (_probe param [1, -999]) isEqualTo 0;
				diag_log format ["Athena Init: DLL without status, probe response=%1", _probe];
				if (!_serverReady) then {
					[] call ATH_fnc_ServerHint;
					sleep 30;
				};
			} else {
				if (!_warnedExtension && {_attempts >= 5}) then {
					_warnedExtension = true;
					diag_log "Athena Init: the extension AthenaServer_x64.dll does not answer";
					systemChat "Athena: Extension handshake still failing. If BattlEye is enabled, it may be blocking AthenaServer_x64.dll.";
					hint parseText "<t size='1.1' color='#FF8800'>Athena Remastered</t><br/>Extension handshake failed.<br/>If BattlEye is enabled, it may be blocking AthenaServer_x64.dll.<br/>Check Arma RPT for: BattlEye: Blocked loading of file ...\\AthenaServer_x64.dll";
				};
			};
		};
	};

	if (!_serverReady) then { sleep _checkIntervalS; };
};

systemChat "Athena: Backend server connected!";
hint parseText "<t size='1.1' color='#00FF80'>Athena Remastered</t><br/>Backend server connected!";
//read by monitorArma.sqf, kept up to date by monitorRequests.sqf
ATH_serverUp = true;
sleep 1;

diag_log "Athena Init: calling ATH_fnc_Mission";
//start athena extension process
[] call ATH_fnc_Mission;

diag_log "Athena Init: calling ATH_fnc_SendSettings";
//send server admin settings to backend
[] call ATH_fnc_SendSettings;

diag_log "Athena Init: spawning monitor scripts";
//start routines
[] execVM "\athena\monitorScope.sqf";
[] execVM "\athena\monitorRequests.sqf";
[] execVM "\athena\monitorArma.sqf";
[] execVM "\athena\loopEvents.sqf";

diag_log "Athena Init: all scripts launched";
