/*
 * test_server_down.cpp — checks that AthenaServer_x64.dll never blocks the game for
 * long while the Athena server is not running. Loads the DLL as Arma 3 does.
 *
 * Build (from a VS x64 prompt):
 *   cl /std:c++17 /EHsc /O2 test_server_down.cpp
 *
 * Usage:
 *   test_server_down.exe <dll> status               print status and serverpath
 *   test_server_down.exe <dll> burst <n>            n "put" calls and one "get"; print the times
 *   test_server_down.exe <dll> watch <seconds>      4 "put" calls per second; print every
 *                                                   status change and every slow call
 *   test_server_down.exe <dll> mission              wait for the server, send a mission
 *   test_server_down.exe <dll> unload               unload the DLL like freeExtension does
 *   test_server_down.exe <dll> echo                 JSON for a set of messages, to compare two DLLs
 *
 * The host and port come from AthenaServerSettings.txt next to the DLL, so a test can
 * use another port than a server that is already running.
 */

#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#include <stdio.h>
#include <stdlib.h>
#include <string>
#include <vector>

typedef void (__stdcall *FnVersion)(char*, int);
typedef int  (__stdcall *FnArgs)(char*, int, const char*, const char**, int);

static FnArgs g_call = nullptr;

/// One callExtension call: return code, output and how long it blocked the caller.
struct Result { int rc; std::string out; double ms; };

static Result Call(const char* function, std::vector<const char*> args = {}) {
    static char output[20480];  // the buffer size Arma 3 uses
    LARGE_INTEGER freq, t0, t1;
    QueryPerformanceFrequency(&freq);
    QueryPerformanceCounter(&t0);
    const int rc = g_call(output, sizeof(output), function, args.data(), (int)args.size());
    QueryPerformanceCounter(&t1);
    return { rc, output, (t1.QuadPart - t0.QuadPart) * 1000.0 / freq.QuadPart };
}

/// Calls slower than this would be a visible hitch in the game.
static const double kSlowMs = 50.0;

int main(int argc, char* argv[]) {
    if (argc < 3) { printf("usage: see the top of test_server_down.cpp\n"); return 2; }
    SetConsoleOutputCP(CP_UTF8);

    HMODULE dll = LoadLibraryA(argv[1]);
    if (!dll) { printf("LoadLibrary failed (%lu)\n", GetLastError()); return 1; }
    auto version = (FnVersion)GetProcAddress(dll, "RVExtensionVersion");
    g_call       = (FnArgs)GetProcAddress(dll, "RVExtensionArgs");
    if (!version || !g_call) { printf("missing exports\n"); return 1; }

    char name[64] = {};
    version(name, sizeof(name));  // loads the settings and starts the background check
    const std::string mode  = argv[2];
    const int         count = argc > 3 ? atoi(argv[3]) : 0;

    if (mode == "status") {
        Sleep(4000);  // longer than one failed check
        const Result s = Call("status"), p = Call("serverpath");
        printf("%s | status=%s rc=%d | serverpath=[%s]\n", name, s.out.c_str(), s.rc, p.out.c_str());
    } else if (mode == "burst") {
        double total = 0, worst = 0;
        int    rc = 0;
        for (int i = 0; i < count; ++i) {
            const Result r = Call("put", { "\"updateend\"" });
            total += r.ms; rc = r.rc;
            if (r.ms > worst) worst = r.ms;
        }
        const Result g = Call("get", { "\"request\"" });
        printf("%s | %d puts: total %.2f ms, worst %.2f ms, last rc=%d | get %.2f ms rc=%d out=%s\n",
               name, count, total, worst, rc, g.ms, g.rc, g.out.c_str());
    } else if (mode == "watch") {
        std::string last;
        const ULONGLONG start = GetTickCount64();
        while (GetTickCount64() - start < (ULONGLONG)count * 1000) {
            const std::string status = Call("status").out;
            const double at = (GetTickCount64() - start) / 1000.0;
            if (status != last) { printf("%6.2f s  status=%s\n", at, status.c_str()); last = status; }
            const Result r = Call("put", { "\"updateend\"" });
            if (r.ms > kSlowMs) printf("%6.2f s  SLOW put %.0f ms rc=%d %s\n", at, r.ms, r.rc, r.out.c_str());
            fflush(stdout);
            Sleep(250);  // the addon's update interval
        }
        printf("%6.2f s  end\n", (GetTickCount64() - start) / 1000.0);
    } else if (mode == "mission") {
        for (int i = 0; i < 40 && Call("status").out != "up"; ++i) Sleep(250);
        const Result r = Call("put", { "\"mission\"", "\"DLL test\"", "\"Author\"", "\"VR\"", "\"\"", "false", "\"Player\"", "\"1\"", "true" });
        printf("put mission rc=%d %s\n", r.rc, r.out.c_str());
    } else if (mode == "unload") {
        // The background thread must survive this: a crash here would close the game.
        FreeLibrary(dll);
        Sleep(4000);
        printf("still running after FreeLibrary\n");
    } else if (mode == "echo") {
        const std::vector<std::vector<const char*>> messages = {
            { "\"mission\"", "\"My \\ Mission\"", "\"Author\"", "\"Altis\"", "\"Line1\nLine2\t\"", "false", "\"Player\"", "\"76561198000000000\"", "true" },
            { "\"missionend\"" }, { "\"updateend\"" }, { "\"healthcheck\"" },
            { "\"time\"", "2035", "6", "15", "14", "30" },
            { "\"group\"", "\"2:1\"", "\"Alpha 1-1\"", "\"2:2\"", "\"WEST\"", "1200.5", "-3.25", "\"\"" },
            { "\"unit\"", "\"2:2\"", "\"2:1\"", "\"\"", "\"J\xC3\xB6rg\"", "\"B_Soldier_F\"", "1", "true" },
            { "\"vehicle\"", "\"2:9\"", "\"B_MRAP_01_F\"", "\"2:2\"", "\"[]\"" },
            { "\"updateunit\"", "\"2:2\"", "\"2:1\"", "", "100.5", "200.3", "15.0", "90", "5.2", "1e-005" },
            { "\"updatevehicle\"", "\"2:9\"", "-1.5", "0", "3", "359.9", "12" },
            { "\"fired\"", "\"2:2\"", "\"arifle_Katiba_F\"", "\"B_65x39\"", "1", "2", "3" },
            { "\"fired_impact\"", "\"2:2\"", "\"w\"", "10", "20", "30" },
            { "\"killed\"", "\"2:2\"", "\"\"", "\"\"" },
            { "\"world\"", "\"Altis\"", "\"Altis\"", "\"BI\"", "30720", "\"a\"\"b\"" },
            { "\"road\"", "1", "\"MAIN ROAD\"", "false", "true", "1.25", "2.5" },
            { "\"forest\"", "1", "150", "300", "2" },
            { "\"treeBatch\"", "0", "\"[[1,2,3],[4,5,6]]\"" },
            { "\"location\"", "\"NameCity\"", "\"x\"", "\"Kavala\"", "300", "200", "0", "3600", "13000" },
            { "\"structure\"", "\"Land_i_House\"", "1", "2", "3" },
            { "\"elevation\"", "0", "100", "200", "-5.5" },
            { "\"roadsComplete\"", "0" },
            { "\"settings\"", "\"true\"", "\"true\"", "\"true\"", "0", "1", "1000", "\"true\"", "0", "1.5", "0", "1", "1", "1", "\"WEST\"" },
        };
        for (const auto& m : messages) {
            const Result r = Call("echo", m);
            printf("%d %s\n", r.rc, r.out.c_str());
        }
        const Result p = Call("ping");
        printf("%d %s\n", p.rc, p.out.c_str());
    } else {
        printf("unknown mode %s\n", mode.c_str());
        return 2;
    }
    fflush(stdout);
    ExitProcess(0);  // as when Arma closes: the background thread simply ends
}
