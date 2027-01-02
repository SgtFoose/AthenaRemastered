// Athena Remastered - Tell the player that the Athena server is not running and where it is.
//
// Called by init.sqf (server not started yet, repeated as a reminder) and by
// monitorRequests.sqf (server closed during the mission).
//
// Parameters: none. Returns: nothing.
// Side effects: shows a hint and a chat line, writes the path to the RPT.

// Full path of the server EXE next to the DLL. Empty with an older DLL, or when the EXE is
// not in the mod folder; then point to the folder in general.
private _path = ("AthenaServer" callExtension ["serverpath", []]) param [0, ""];
if (_path == "") then { _path = "@AthenaRemastered\Server\AthenaRemastered.Server.exe (in the mod folder)"; };

diag_log format ["Athena: server not running, expected at %1", _path];
systemChat format ["Athena: Server is not running. Start: %1", _path];

// The path goes in as plain text, not through parseText: a folder name can contain
// "&", which structured text would read as markup.
hint composeText [
	parseText "<t size='1.1' color='#FF8800'>Athena Remastered</t>", lineBreak,
	"The Athena server is not running.", lineBreak, lineBreak,
	"Start this program:", lineBreak,
	_path, lineBreak, lineBreak,
	"The map connects automatically."
];
