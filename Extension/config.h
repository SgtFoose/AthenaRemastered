#pragma once
#include <windows.h>
#include <string>
#include <vector>
#include <queue>
#include <mutex>
#include <thread>
#include <atomic>
#include <sstream>
#include <winhttp.h>

#pragma comment(lib, "winhttp.lib")

// ─────────────────────────────────────────────────────────────────────────────
//  Version of the extension itself. It has its own number, separate from the mod:
//  raise it here and in AthenaServer.rc only when the DLL changes. BattlEye approves
//  one exact file, so releases reuse the same DLL for as long as possible.
// ─────────────────────────────────────────────────────────────────────────────
#define ATHENA_DLL_VERSION "2.0.0"

// ─────────────────────────────────────────────────────────────────────────────
//  Arma 3 extension callback type (registered via RVExtensionRegisterCallback)
// ─────────────────────────────────────────────────────────────────────────────
typedef void (*ArmaCallback)(const char* name, const char* function, const char* data);

// ─────────────────────────────────────────────────────────────────────────────
//  Configuration (override via AthenaServerSettings.txt next to DLL)
// ─────────────────────────────────────────────────────────────────────────────
struct Config {
    std::wstring host        = L"127.0.0.1"; // Checked address (local_host.h); IP avoids DNS/IPv6 delays
    bool         hostAllowed = true;         // false: the setting is not on this PC or the home network
    int          port        = 5000;         // ASP.NET backend port
};
