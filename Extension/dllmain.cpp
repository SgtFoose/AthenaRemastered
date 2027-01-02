/*
 * AthenaServer_x64.dll  -  Arma 3 Extension  -  Athena Remastered
 *
 * Implements the Arma 3 callExtension interface:
 *   "AthenaServer" callExtension ["put",  [fn, arg0, arg1, ...]]
 *   "AthenaServer" callExtension ["get",  ["request"]]
 *   "AthenaServer" callExtension ["status", []]      "up" (code 0) or "down" (code 1)
 *   "AthenaServer" callExtension ["serverpath", []]  full path of the server EXE
 *   "AthenaServer" callExtension "version"           version of this DLL
 *
 * What it does outside the game: HTTP requests to the Athena server on this PC or the
 * home network (local_host.h refuses every other address), and reading
 * AthenaServerSettings.txt from its own folder. Nothing else.
 *
 * "put" and "get" are synchronous: they block Arma's main thread for the duration of
 * one local HTTP request (a few ms). Without a server such a request takes about 2 s
 * to fail, so a background thread (server_monitor.h) tracks whether the server runs,
 * and put/get return ERR:SERVER_DOWN (code 2) at once while it doesn't (since 1.3.1).
 *
 * Build: MSVC x64, /MT, /std:c++17
 * Link:  winhttp.lib, kernel32.lib
 */

#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#include <string>
#include <vector>
#include <fstream>
#include <sstream>

#include "config.h"
#include "http_client.h"
#include "json_builder.h"
#include "local_host.h"
#include "server_monitor.h"

static Config       g_cfg;
static HttpClient*  g_httpPut      = nullptr;  // persistent — reused for all PUT calls (fast road export)
static HttpClient*  g_httpGet      = nullptr;  // persistent — reused for all GET polls
static ServerMonitor* g_monitor    = nullptr;  // background check whether the server is running
static ArmaCallback g_armaCallback = nullptr;

// Return codes of "put", "get" and "status" that the addon relies on (0 = success).
static constexpr int kRcFailed     = 1;  // request failed / status "down"
static constexpr int kRcServerDown = 2;  // not sent, because the server is not running
static constexpr int kRcBadHost    = 3;  // the host setting is not on this PC or the home network

// Location of the server EXE, relative to the mod folder that holds this DLL.
static const wchar_t kServerExe[] = L"Server\\AthenaRemastered.Server.exe";

/// Folder of this DLL with a backslash at the end, or "" when Windows doesn't tell.
/// Uses the wide API: a Steam library or user folder can contain any character.
static std::wstring ModuleFolder() {
    static constexpr DWORD kMaxLongPath = 32768;  // longest path Windows supports, in characters

    HMODULE self = NULL;
    GetModuleHandleExW(
        GET_MODULE_HANDLE_EX_FLAG_FROM_ADDRESS |
        GET_MODULE_HANDLE_EX_FLAG_UNCHANGED_REFCOUNT,
        reinterpret_cast<LPCWSTR>(&ModuleFolder), &self);
    std::wstring path(kMaxLongPath, L'\0');
    path.resize(GetModuleFileNameW(self, &path[0], kMaxLongPath));

    const auto slash = path.find_last_of(L"\\/");
    return slash == std::wstring::npos ? L"" : path.substr(0, slash + 1);
}

/// Full path of the server EXE as UTF-8, or "" when it is not there (for example when
/// the server runs on another PC).
static std::string FindServerExe() {
    std::wstring path = ModuleFolder();
    if (path.empty()) return "";
    path += kServerExe;

    const DWORD attributes = GetFileAttributesW(path.c_str());
    if (attributes == INVALID_FILE_ATTRIBUTES || (attributes & FILE_ATTRIBUTE_DIRECTORY)) return "";

    const int size = WideCharToMultiByte(CP_UTF8, 0, path.c_str(), (int)path.size(), NULL, 0, NULL, NULL);
    std::string utf8(size, '\0');
    WideCharToMultiByte(CP_UTF8, 0, path.c_str(), (int)path.size(), &utf8[0], size, NULL, NULL);
    return utf8;
}

/// Reads host and port from AthenaServerSettings.txt next to the DLL. Without the file,
/// or with an unusable port, the defaults of Config stay in place.
static void LoadConfig() {
    auto trim = [](std::string s) {
        while (!s.empty() && (s.back() == '\r' || s.back() == '\n' || s.back() == ' '))
            s.pop_back();
        return s;
    };

    std::ifstream f(ModuleFolder() + L"AthenaServerSettings.txt");
    std::string line;
    while (std::getline(f, line)) {
        line = trim(line);
        if (line.empty() || line[0] == '#') continue;
        auto eq = line.find('=');
        if (eq == std::string::npos) continue;
        std::string key = trim(line.substr(0, eq));
        std::string val = trim(line.substr(eq + 1));
        while (!val.empty() && val.front() == ' ') val.erase(0, 1);
        if (key == "host") g_cfg.hostAllowed = ResolveLocalHost(val, g_cfg.host);
        if (key == "port") {
            // atoi returns 0 for text; std::stoi would throw and close the game.
            const int port = atoi(val.c_str());
            if (port > 0 && port <= 65535) g_cfg.port = port;
        }
    }
}

extern "C" {

__declspec(dllexport) void __stdcall RVExtensionVersion(char* output, int outputSize) {
    LoadConfig();
    g_httpPut = new HttpClient(g_cfg);   // persistent — reused for all PUT calls
    g_httpGet = new HttpClient(g_cfg);   // persistent — reused for all GET polls
    if (!g_monitor && g_cfg.hostAllowed) {
        g_monitor = new ServerMonitor(g_cfg);  // lives until Arma exits
        g_monitor->Start();
    }
    strncpy_s(output, outputSize, "AthenaServer " ATHENA_DLL_VERSION, _TRUNCATE);
}

/// The basic call with one string: "AthenaServer" callExtension "version". The addon only
/// uses RVExtensionArgs; the examples on the BI wiki all have this one as well.
__declspec(dllexport) void __stdcall RVExtension(char* output, int outputSize, const char* function) {
    const bool version = function && strcmp(function, "version") == 0;
    strncpy_s(output, outputSize, version ? "AthenaServer " ATHENA_DLL_VERSION : "", _TRUNCATE);
}

__declspec(dllexport) void __stdcall RVExtensionRegisterCallback(ArmaCallback cb) {
    g_armaCallback = cb;
}

__declspec(dllexport) int __stdcall RVExtensionArgs(
    char*        output,
    int          outputSize,
    const char*  function,
    const char** args,
    int          argCount)
{
    output[0] = '\0';
    if (!function) return -1;

    std::string fn(function);

    // "status" — is the server running? Answers from memory, so it is safe to call often.
    // "badhost": the host setting was refused, so nothing will ever be sent.
    if (fn == "status") {
        if (!g_cfg.hostAllowed) {
            strncpy_s(output, outputSize, "badhost", _TRUNCATE);
            return kRcBadHost;
        }
        const bool up = g_monitor && g_monitor->IsUp();
        strncpy_s(output, outputSize, up ? "up" : "down", _TRUNCATE);
        return up ? 0 : kRcFailed;
    }

    // "serverpath" — where the player can find the server EXE ("" when it is not there)
    if (fn == "serverpath") {
        strncpy_s(output, outputSize, FindServerExe().c_str(), _TRUNCATE);
        return 0;
    }

    // "ping" — returns "host:port" so you can verify config was loaded correctly.
    // It does NOT contact the server; use "status" for that.
    if (fn == "ping") {
        std::string host;
        host.reserve(g_cfg.host.size());
        for (wchar_t wc : g_cfg.host) host += static_cast<char>(wc);
        std::string result = host + ":" + std::to_string(g_cfg.port);
        strncpy_s(output, outputSize, result.c_str(), _TRUNCATE);
        return 0;
    }

#ifdef ATHENA_TEST_CALLS  // only for the test programs, not in the released DLL
    // "echo" — returns the JSON body that "put" would send, without sending it
    if (fn == "echo") {
        if (argCount < 1) return -1;
        std::string subFn(args[0] ? args[0] : "");
        std::vector<std::string> subArgs;
        for (int i = 1; i < argCount; ++i)
            subArgs.emplace_back(args[i] ? args[i] : "");
        std::string body = Json::BuildPut(subFn, subArgs);
        strncpy_s(output, outputSize, body.c_str(), _TRUNCATE);
        return 0;
    }

    // "puttest" — does PUT then immediately GETs /api/game/state; returns state JSON
    if (fn == "puttest") {
        if (argCount < 1) return -1;
        std::string subFn(args[0] ? args[0] : "");
        std::vector<std::string> subArgs;
        for (int i = 1; i < argCount; ++i)
            subArgs.emplace_back(args[i] ? args[i] : "");
        std::string body = Json::BuildPut(subFn, subArgs);
        std::string postResponse;
        bool postOk = g_httpPut->Post("/api/game/put", body, &postResponse) == HttpResult::Ok;
        // Get state immediately after
        std::string state;
        HttpClient httpGet(g_cfg);
        httpGet.Get("/api/game/state", state);
        std::string result = (postOk ? "OK:" : "FAIL:") + state;
        strncpy_s(output, outputSize, result.c_str(), _TRUNCATE);
        return 0;
    }

#endif

    if (fn == "put" || fn == "get") {
        if (!g_cfg.hostAllowed) {
            strncpy_s(output, outputSize, "ERR:HOST_NOT_ALLOWED", _TRUNCATE);
            return kRcBadHost;
        }
        // Don't touch the network while the server is down: that would freeze the game.
        if (!g_monitor || !g_monitor->IsUp()) {
            strncpy_s(output, outputSize, "ERR:SERVER_DOWN", _TRUNCATE);
            return kRcServerDown;
        }
    }

    if (fn == "put") {
        if (argCount < 1 || !g_httpPut) return -1;
        std::string subFn(args[0] ? args[0] : "");
        std::vector<std::string> subArgs;
        for (int i = 1; i < argCount; ++i)
            subArgs.emplace_back(args[i] ? args[i] : "");

        std::string body = Json::BuildPut(subFn, subArgs);
        std::string postResp;
        const HttpResult result = g_httpPut->Post("/api/game/put", body, &postResp);
        const DWORD err = GetLastError();  // read before any other call can change it
        g_monitor->ReportResult(result);
        if (result != HttpResult::Ok) {
            // Return WinHTTP error so we can see it from Arma debug console
            char buf[64];
            sprintf_s(buf, "ERR:POST_FAILED(%lu)", err);
            strncpy_s(output, outputSize, buf, _TRUNCATE);
            return kRcFailed;
        }
        return 0;
    }

    if (fn == "get") {
        if (!g_httpGet) return -1;
        std::string body;
        const HttpResult result = g_httpGet->Get("/api/game/request", body);
        g_monitor->ReportResult(result);
        if (result == HttpResult::Ok) {
            if (!body.empty() && body != "null")
                strncpy_s(output, outputSize, body.c_str(), _TRUNCATE);
            return 0;  // HTTP succeeded (even if queue was empty)
        }
        return kRcFailed;  // HTTP failed — server unreachable
    }

    return -1;
}

} // extern "C"

BOOL APIENTRY DllMain(HMODULE, DWORD, LPVOID) {
    return TRUE;
}