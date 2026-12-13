#pragma once

#include <cstdint>
#include <functional>
#include <string>
#include <vector>

#include <nlohmann/json.hpp>

namespace counterstrikesharp::gamedata_binaries {

// Which binaries a feed manifest's gamedata is for, against the ones this server has.
//
// The game-version gate compares steam.inf's PatchVersion with the manifest's gameVersion. That
// is not enough: Valve ships binaries again under the same PatchVersion (1.42.0.1 was analysed
// on 2026-11-24 and rebuilt on 2026-12-07), and when such a rebuild is analysed again the feed
// serves the newer analysis under the same build number. A server still on the earlier binaries
// would take its offsets, and an offset - unlike a signature - cannot be checked by scanning.
//
// So the manifest lists the binary sets its files are vouched for:
//
//   "binaries": [
//     { "source": "analysed", "linux": { "game/csgo/bin/linuxsteamrt64/libserver.so": "<sha256>", ... },
//                             "windows": { "game/csgo/bin/win64/server.dll": "<sha256>", ... } },
//     { "source": "rebuild",  "linux": { ... } }          // a later rebuild the feed verified
//   ]
//
// A set matches when every file of it that this server has carries the listed sha256. One
// matching set is enough. The verdict is deliberately three-valued:
//
//   Unknown  the manifest lists nothing for this platform, or none of the listed files could be
//            read here: nothing to go by, the caller behaves as it did before this check
//   Match    the files are for these binaries
//   Differ   sets are listed and none is this server's: the files are for other binaries
//
// Engine-free so it can be tested without a game server: the caller supplies the hashing.

enum class Verdict
{
    Unknown,
    Match,
    Differ,
};

struct Result
{
    Verdict verdict = Verdict::Unknown;
    // Match: the matching set's source. Differ: the first file that differs from the first set.
    std::string detail;
};

// The manifest is signed, but a path from the network still only ever names a file under game/.
inline bool SafePath(const std::string& path)
{
    if (path.rfind("game/", 0) != 0) return false;
    if (path.find("..") != std::string::npos || path.find('\\') != std::string::npos) return false;
    for (const char c : path)
    {
        const bool ok =
            (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '/' || c == '.' || c == '_' || c == '-';
        if (!ok) return false;
    }
    return true;
}

// sha256Of(path): lower-case hex of this server's file at `path` (relative to the install root,
// as the manifest spells it), or empty when the server has no such file or cannot read it.
inline Result Compare(const nlohmann::json& manifest, const char* platform, const std::function<std::string(const std::string&)>& sha256Of)
{
    Result result;
    if (!manifest.is_object() || !manifest.contains("binaries") || !manifest["binaries"].is_array()) return result;

    bool anyCompared = false;
    for (const auto& set : manifest["binaries"])
    {
        if (!set.is_object() || !set.contains(platform) || !set[platform].is_object()) continue;

        int compared = 0;
        std::string firstDifference;
        for (const auto& [path, want] : set[platform].items())
        {
            if (!want.is_string() || !SafePath(path)) continue;
            const auto have = sha256Of(path);
            if (have.empty()) continue;
            ++compared;
            if (have != want.get<std::string>() && firstDifference.empty())
            {
                firstDifference = path + " is " + have.substr(0, 12) + ", the feed lists " + want.get<std::string>().substr(0, 12);
            }
        }
        if (compared == 0) continue;
        anyCompared = true;
        if (firstDifference.empty())
        {
            result.verdict = Verdict::Match;
            result.detail = set.value("source", "listed");
            return result;
        }
        if (result.detail.empty()) result.detail = firstDifference;
    }

    if (anyCompared) result.verdict = Verdict::Differ;
    else
        result.detail.clear();
    return result;
}

// What to do with a verdict. Differ does not stop everything: a server that just moved to a new
// game version still needs that version's gamedata more than it needs the old one, and a changed
// signature is checked by scanning these very binaries either way. What Differ takes away is
// only what cannot be checked here:
//
//   - the file is not marked as vouched for (gamedata::UnverifiedGameverMarker), so its vtable
//     slots never stand in for a failed scan
//   - plugin gamedata gets signatures only, no offsets and no whole-file replacement
//   - a core gamedata.json that was already taken for this game version is not replaced by one
//     with other offsets for this platform (HoldBack): that is the feed moving on to a rebuild
//     this server does not run, and the file it has was made for a build it did run

// Keys whose "offsets.<platform>" both files have, with different values.
inline std::vector<std::string> ChangedOffsets(const nlohmann::json& current, const nlohmann::json& incoming, const char* platform)
{
    std::vector<std::string> changed;
    if (!current.is_object() || !incoming.is_object()) return changed;

    auto offsetOf = [&](const nlohmann::json& entry) -> const nlohmann::json* {
        if (!entry.is_object() || !entry.contains("offsets") || !entry["offsets"].is_object()) return nullptr;
        const auto& offsets = entry["offsets"];
        return offsets.contains(platform) ? &offsets[platform] : nullptr;
    };

    for (const auto& [key, entry] : current.items())
    {
        if (!incoming.contains(key)) continue;
        const auto* have = offsetOf(entry);
        const auto* want = offsetOf(incoming[key]);
        if (have && want && *have != *want) changed.push_back(key);
    }
    return changed;
}

// `currentIsForThisBuild`: gamedata.json on disk was taken for the server's game version
// (gamedata::GameverMarkerNamesBuild). -> the keys that hold the update back, empty to apply it.
inline std::vector<std::string>
HoldBack(Verdict verdict, bool currentIsForThisBuild, const nlohmann::json& current, const nlohmann::json& incoming, const char* platform)
{
    if (verdict != Verdict::Differ || !currentIsForThisBuild) return {};
    return ChangedOffsets(current, incoming, platform);
}

// A vouched marker says gamedata.json is for the binaries the server had when the updater last
// compared them. The updater does not get that far on every start (feed unreachable, updates
// off), and a game update under the same version would then leave the vouch standing on other
// binaries. So what was compared is recorded beside the marker, by size and modification time:
//
//   { "game/csgo/bin/linuxsteamrt64/libserver.so": { "size": 123, "modified": 456 }, ... }
//
// and the marker only counts while every one of those files is still that file. Nothing recorded
// (a manifest without binary sets, a marker from before this existed): as before.
// statOf(path, size, modified) -> false when the file cannot be read.
inline bool Unchanged(const nlohmann::json& recorded, const std::function<bool(const std::string&, std::uint64_t&, std::int64_t&)>& statOf)
{
    if (!recorded.is_object()) return true;
    for (const auto& [path, entry] : recorded.items())
    {
        if (!SafePath(path) || !entry.is_object() || !entry.contains("size") || !entry["size"].is_number_integer() ||
            !entry.contains("modified") || !entry["modified"].is_number_integer())
            return false;
        std::uint64_t size = 0;
        std::int64_t modified = 0;
        if (!statOf(path, size, modified)) return false;
        if (size != entry["size"].get<std::uint64_t>() || modified != entry["modified"].get<std::int64_t>()) return false;
    }
    return true;
}

inline const char* VerdictName(Verdict verdict)
{
    switch (verdict)
    {
        case Verdict::Match:
            return "match";
        case Verdict::Differ:
            return "differ";
        default:
            return "unknown";
    }
}

} // namespace counterstrikesharp::gamedata_binaries
