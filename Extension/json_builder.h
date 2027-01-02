#pragma once
#include <cstdio>
#include <string>
#include <vector>
#include <sstream>

// ─────────────────────────────────────────────────────────────────────────────
//  Minimal JSON builder — enough for our fixed message shapes.
//  We avoid nlohmann/json to keep the extension dependency-free.
// ─────────────────────────────────────────────────────────────────────────────

namespace Json {

// Escape a string value for JSON embedding
inline std::string Escape(const std::string& s) {
    std::string out;
    out.reserve(s.size() + 2);
    for (char c : s) {
        switch (c) {
            case '"':  out += "\\\""; break;
            case '\\': out += "\\\\"; break;
            case '\n': out += "\\n";  break;
            case '\r': out += "\\r";  break;
            case '\t': out += "\\t";  break;
            default:
                // JSON doesn't allow other control characters inside a string.
                if (static_cast<unsigned char>(c) < 0x20) {
                    char code[7];
                    sprintf_s(code, "\\u%04x", static_cast<unsigned>(c));
                    out += code;
                } else {
                    out += c;
                }
                break;
        }
    }
    return out;
}

// Arma 3 passes string values in callExtension arg arrays WITH surrounding
// double-quotes (e.g. args[0] == "\"mission\""). Strip them before use.
inline std::string StripArmaStr(const std::string& s) {
    if (s.size() >= 2 && s.front() == '"' && s.back() == '"')
        return s.substr(1, s.size() - 2);
    return s;
}

/// True when the text is a number as JSON writes it: -?(0|[1-9]digits)(.digits)?
/// Anything else, such as "1-1", "007" or "-", has to be sent as a string, otherwise the
/// server refuses the whole message. Exponents (1e-005) are sent as a string, as before.
inline bool IsNumber(const std::string& s) {
    const auto digit = [&s](size_t i) { return i < s.size() && s[i] >= '0' && s[i] <= '9'; };
    size_t i = (!s.empty() && s[0] == '-') ? 1 : 0;
    if (!digit(i)) return false;
    if (s[i] == '0') ++i;
    else while (digit(i)) ++i;
    if (i < s.size() && s[i] == '.') {
        if (!digit(++i)) return false;
        while (digit(i)) ++i;
    }
    return i == s.size();
}

// Build the JSON body for POST /api/game/put
// fn: "mission", "group", "unit", etc. (may arrive with surrounding Arma quotes)
// args: raw string values from Arma (may arrive with surrounding Arma quotes)
inline std::string BuildPut(const std::string& fn,
                             const std::vector<std::string>& args)
{
    std::ostringstream oss;
    oss << "{\"fn\":\"" << Escape(StripArmaStr(fn)) << "\",\"args\":[";
    for (size_t i = 0; i < args.size(); ++i) {
        if (i) oss << ',';
        std::string val = StripArmaStr(args[i]);
        // Try numeric — if it parses cleanly, emit without quotes
        if (IsNumber(val))
            oss << val;
        else
            oss << '"' << Escape(val) << '"';
    }
    oss << "]}";
    return oss.str();
}

} // namespace Json
