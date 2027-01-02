#pragma once
/*
 * local_host.h — makes sure that the extension only talks to this PC or the home network.
 *
 * Place in the pipeline: AthenaServerSettings.txt → [this check] → http_client.h.
 *
 * Why: the DLL sends positions from the game. With this check in the DLL itself, no
 * settings file can make it send them to a computer on the internet. Only numeric IPv4
 * addresses are accepted: a name is looked up by DNS and could point anywhere.
 */

#include <cstdio>
#include <string>

/// Turns the "host" setting into the address to connect to.
/// @param setting  "localhost" or a numeric IPv4 address
/// @param address  the checked address, written by us; unchanged when the result is false
/// @return true for this PC (127.x) or a private network address (10.x, 172.16-31.x,
///         192.168.x, and 169.254.x for two PCs connected without a router)
inline bool ResolveLocalHost(const std::string& setting, std::wstring& address) {
    if (setting == "localhost") {
        address = L"127.0.0.1";  // the address itself: avoids DNS and IPv6 delays
        return true;
    }

    // Exactly four decimal numbers of 1 to 3 digits. Short, octal and hexadecimal
    // notations are refused, because Windows reads some of those as another address.
    int    part[4] = {};
    size_t pos     = 0;
    for (int i = 0; i < 4; ++i) {
        const size_t start = pos;
        while (pos < setting.size() && pos - start < 3 && setting[pos] >= '0' && setting[pos] <= '9')
            part[i] = part[i] * 10 + (setting[pos++] - '0');
        const size_t digits = pos - start;
        if (digits == 0 || part[i] > 255 || (digits > 1 && setting[start] == '0')) return false;
        if (i < 3 && (pos >= setting.size() || setting[pos++] != '.')) return false;
    }
    if (pos != setting.size()) return false;

    const bool local = part[0] == 127 || part[0] == 10
        || (part[0] == 172 && part[1] >= 16 && part[1] <= 31)
        || (part[0] == 192 && part[1] == 168)
        || (part[0] == 169 && part[1] == 254);
    if (!local) return false;

    wchar_t text[16];  // "255.255.255.255" and the terminator
    swprintf_s(text, L"%d.%d.%d.%d", part[0], part[1], part[2], part[3]);
    address = text;
    return true;
}
