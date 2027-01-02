#pragma once
/*
 * server_monitor.h — knows whether the Athena server is running, without ever
 * making the game wait for the answer.
 *
 * Place in the pipeline: SQF → dllmain.cpp (put/get) → [this check] → backend.
 *
 * Why this exists: callExtension blocks Arma's main thread. With no server
 * listening, Windows retries the refused connection and one call takes about
 * 2 seconds to fail (measured 2029-2108 ms, 2027-01-02; a shorter WinHTTP connect
 * timeout makes no difference). The addon makes many calls per second, so the
 * game was unplayable until the player started the server. Now a background
 * thread does the waiting, and put/get return at once while the server is down.
 */

#include "config.h"
#include "http_client.h"
#include <atomic>
#include <string>
#include <thread>

class ServerMonitor {
public:
    explicit ServerMonitor(const Config& cfg) : m_cfg(cfg) {}

    ServerMonitor(const ServerMonitor&)            = delete;
    ServerMonitor& operator=(const ServerMonitor&) = delete;

    /// Starts the background check. Call once.
    /// The thread runs until Arma exits. It is never joined, so the DLL is pinned in
    /// memory first: otherwise "freeExtension" could unload the code under the thread.
    void Start() {
        HMODULE self = nullptr;  // any static function marks this DLL as the one to pin
        GetModuleHandleExW(GET_MODULE_HANDLE_EX_FLAG_FROM_ADDRESS | GET_MODULE_HANDLE_EX_FLAG_PIN,
                           reinterpret_cast<LPCWSTR>(&ServerMonitor::IsAthenaReply), &self);
        std::thread(&ServerMonitor::ThreadMain, this).detach();
    }

    /// True when the server answered last time. Never blocks.
    bool IsUp() const { return m_up.load(); }

    /// Game thread: tell the monitor how a put/get ended.
    /// No connection means that the server is gone, so stop sending right away. Other
    /// failures only count after several in a row: skipping calls after one short
    /// hiccup could leave holes in a map export that the server then caches as complete.
    /// An HTTP error is an answer, so the server is running.
    ///
    /// A server that accepts calls but never answers them still passes the background
    /// check. After kMaxFailures it therefore stays "down" for a while, and longer after
    /// each new failure, so the game isn't frozen by one attempt after another.
    void ReportResult(HttpResult result) {
        if (result == HttpResult::NoConnection) {
            m_up = false;
        } else if (result == HttpResult::Failed) {
            if (++m_failures >= kMaxFailures) {
                const ULONGLONG pause = m_pauseMs.load();
                m_pausedUntil = GetTickCount64() + pause;
                m_pauseMs     = pause * 2 < kMaxPauseMs ? pause * 2 : kMaxPauseMs;
                m_up          = false;
            }
        } else {
            m_failures = 0;
            m_pauseMs  = kFirstPauseMs;
        }
    }

private:
    static constexpr int   kMaxFailures    = 3;     // failed calls in a row before "down"
    static constexpr DWORD kPollDownMs     = 1000;  // pause between checks while waiting for the server
    static constexpr DWORD kPollUpMs       = 2000;  // pause between checks while it is running
    static constexpr ULONGLONG kFirstPauseMs = 30 * 1000;   // first pause after a hanging server
    static constexpr ULONGLONG kMaxPauseMs   = 300 * 1000;  // longest pause between two attempts

    const Config&     m_cfg;
    std::atomic<bool> m_up{false};      // "down" until the first check succeeded
    std::atomic<int>  m_failures{0};
    std::atomic<ULONGLONG> m_pauseMs{kFirstPauseMs};  // length of the next pause
    std::atomic<ULONGLONG> m_pausedUntil{0};          // GetTickCount64 time; stay "down" until then

    /// Background loop. Uses its own HttpClient: instances must not be shared
    /// between threads (see http_client.h).
    void ThreadMain() {
        HttpClient http(m_cfg);
        for (;;) {
            // exportstatus exists in every server version and has no side effects.
            // Don't use /api/game/request here: that would take requests out of the queue.
            std::string body;
            const HttpResult result = http.Get("/api/game/exportstatus", body);

            if (result == HttpResult::Ok && IsAthenaReply(body)) {
                // m_failures is left alone: only a successful put/get proves that those work.
                // Otherwise a server that hangs on put but answers here never counts as down.
                if (GetTickCount64() >= m_pausedUntil.load()) m_up = true;
            } else if (result != HttpResult::Failed) {
                // No connection, or another program answers on this port.
                // A timeout is left to ReportResult: the server may just be busy.
                m_up = false;
                // The hanging server was closed, so the next one starts with a clean slate.
                m_failures    = 0;
                m_pauseMs     = kFirstPauseMs;
                m_pausedUntil = 0;
            }
            Sleep(m_up ? kPollUpMs : kPollDownMs);
        }
    }

    /// Another program can use port 5000 too and answer any URL with a page.
    /// The Athena server returns the JSON export status, which has a "phase".
    static bool IsAthenaReply(const std::string& body) {
        return !body.empty() && body.front() == '{' && body.find("\"phase\"") != std::string::npos;
    }
};
