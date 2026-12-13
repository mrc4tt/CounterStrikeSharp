// The feed manifest's "binaries" sets against this server's files (core/gamedata_binaries.h):
// when an update is for these binaries, when it is for others, and when there is nothing to go by.

#include "catch_amalgamated.hpp"

#include <map>

#include "core/gamedata_binaries.h"

using counterstrikesharp::gamedata_binaries::ChangedOffsets;
using counterstrikesharp::gamedata_binaries::Compare;
using counterstrikesharp::gamedata_binaries::HoldBack;
using counterstrikesharp::gamedata_binaries::SafePath;
using counterstrikesharp::gamedata_binaries::Unchanged;
using counterstrikesharp::gamedata_binaries::Verdict;
using nlohmann::json;

namespace {

const std::string kServer = "game/csgo/bin/linuxsteamrt64/libserver.so";
const std::string kEngine = "game/bin/linuxsteamrt64/libengine2.so";
const std::string kServerDll = "game/csgo/bin/win64/server.dll";

std::string Sha(char c) { return std::string(64, c); }

auto Files(std::map<std::string, std::string> files)
{
    return [files = std::move(files)](const std::string& path) {
        auto it = files.find(path);
        return it == files.end() ? std::string() : it->second;
    };
}

json Manifest(json binaries)
{
    return { { "schemaVersion", 1 }, { "gameVersion", "14201" }, { "binaries", std::move(binaries) }, { "files", json::array() } };
}

json Analysed()
{
    return { { "source", "analysed" },
             { "linux", { { kServer, Sha('a') }, { kEngine, Sha('b') } } },
             { "windows", { { kServerDll, Sha('c') } } } };
}

json Rebuild() { return { { "source", "rebuild" }, { "linux", { { kServer, Sha('d') }, { kEngine, Sha('e') } } } }; }

} // namespace

TEST_CASE("a manifest without binary sets says nothing", "[gamedata_binaries]")
{
    const auto files = Files({ { kServer, Sha('a') } });
    CHECK(Compare(json{ { "gameVersion", "14201" } }, "linux", files).verdict == Verdict::Unknown);
    CHECK(Compare(Manifest(json::array()), "linux", files).verdict == Verdict::Unknown);
    CHECK(Compare(Manifest("nope"), "linux", files).verdict == Verdict::Unknown);
    CHECK(Compare(json::array(), "linux", files).verdict == Verdict::Unknown);
}

TEST_CASE("the analysed set matches the binaries it was made on", "[gamedata_binaries]")
{
    const auto result = Compare(Manifest({ Analysed(), Rebuild() }), "linux", Files({ { kServer, Sha('a') }, { kEngine, Sha('b') } }));
    CHECK(result.verdict == Verdict::Match);
    CHECK(result.detail == "analysed");
}

TEST_CASE("a verified rebuild matches too", "[gamedata_binaries]")
{
    const auto result = Compare(Manifest({ Analysed(), Rebuild() }), "linux", Files({ { kServer, Sha('d') }, { kEngine, Sha('e') } }));
    CHECK(result.verdict == Verdict::Match);
    CHECK(result.detail == "rebuild");
}

TEST_CASE("binaries in no listed set differ, and the first set's difference is named", "[gamedata_binaries]")
{
    // The server kept the old libserver.so, the feed moved on to a newer rebuild's analysis.
    const auto result = Compare(Manifest({ Analysed(), Rebuild() }), "linux", Files({ { kServer, Sha('f') }, { kEngine, Sha('b') } }));
    CHECK(result.verdict == Verdict::Differ);
    CHECK(result.detail == kServer + " is ffffffffffff, the feed lists aaaaaaaaaaaa");
}

TEST_CASE("a set must match in every file the server has, not in one", "[gamedata_binaries]")
{
    // libserver.so of the analysed set with libengine2.so of the rebuild is neither.
    CHECK(Compare(Manifest({ Analysed(), Rebuild() }), "linux", Files({ { kServer, Sha('a') }, { kEngine, Sha('e') } })).verdict ==
          Verdict::Differ);
}

TEST_CASE("files the server does not have are left out of the comparison", "[gamedata_binaries]")
{
    // No libengine2.so readable here: the set is judged on libserver.so alone.
    CHECK(Compare(Manifest({ Analysed() }), "linux", Files({ { kServer, Sha('a') } })).verdict == Verdict::Match);
    // Nothing readable at all: no verdict, rather than a refusal on no evidence.
    CHECK(Compare(Manifest({ Analysed() }), "linux", Files({})).verdict == Verdict::Unknown);
}

TEST_CASE("only this platform's files count", "[gamedata_binaries]")
{
    const auto files = Files({ { kServer, Sha('a') }, { kEngine, Sha('b') }, { kServerDll, Sha('z') } });
    CHECK(Compare(Manifest({ Analysed() }), "linux", files).verdict == Verdict::Match);
    CHECK(Compare(Manifest({ Analysed() }), "windows", files).verdict == Verdict::Differ);
    // The rebuild was recorded for linux only: on windows there is one set to go by.
    CHECK(Compare(Manifest({ Rebuild() }), "windows", files).verdict == Verdict::Unknown);
}

TEST_CASE("a path outside game/ is never read", "[gamedata_binaries]")
{
    CHECK(SafePath(kServer));
    CHECK(SafePath("game/bin/linuxsteamrt64/libSDL3.so.0"));
    CHECK_FALSE(SafePath("/etc/passwd"));
    CHECK_FALSE(SafePath("game/../../etc/passwd"));
    CHECK_FALSE(SafePath("game\\csgo\\bin"));
    CHECK_FALSE(SafePath("csgo/bin/linuxsteamrt64/libserver.so"));
    CHECK_FALSE(SafePath("game/csgo/bin/lib server.so"));

    int asked = 0;
    const json manifest =
        Manifest({ { { "source", "analysed" }, { "linux", { { "game/../secret", Sha('a') }, { "/etc/passwd", Sha('a') } } } } });
    const auto result = Compare(manifest, "linux", [&](const std::string&) {
        ++asked;
        return Sha('a');
    });
    CHECK(asked == 0);
    CHECK(result.verdict == Verdict::Unknown);
}

TEST_CASE("malformed sets are skipped, not trusted", "[gamedata_binaries]")
{
    const auto files = Files({ { kServer, Sha('a') } });
    const json manifest = Manifest(
        { "text", 7, { { "source", "analysed" }, { "linux", "nope" } }, { { "source", "analysed" }, { "linux", { { kServer, 12 } } } } });
    CHECK(Compare(manifest, "linux", files).verdict == Verdict::Unknown);
}

namespace {

json Offset(int linuxValue, int windowsValue) { return { { "offsets", { { "linux", linuxValue }, { "windows", windowsValue } } } }; }

json Signature(const std::string& linuxSig)
{
    return { { "signatures", { { "library", "server" }, { "linux", linuxSig }, { "windows", "WIN" } } } };
}

} // namespace

TEST_CASE("changed offsets are this platform's, on keys both files have", "[gamedata_binaries]")
{
    const json current = { { "A", Offset(10, 11) }, { "B", Offset(20, 21) }, { "Gone", Offset(1, 1) }, { "Sig", Signature("55 48") } };
    const json incoming = { { "A", Offset(10, 99) }, { "B", Offset(24, 21) }, { "New", Offset(5, 5) }, { "Sig", Signature("55 49") } };

    CHECK(ChangedOffsets(current, incoming, "linux") == std::vector<std::string>{ "B" });
    CHECK(ChangedOffsets(current, incoming, "windows") == std::vector<std::string>{ "A" });
    CHECK(ChangedOffsets(current, current, "linux").empty());
    CHECK(ChangedOffsets(json(), incoming, "linux").empty());
    CHECK(ChangedOffsets(current, json::array(), "linux").empty());
}

TEST_CASE("an update is held back only for other binaries of the same game version, and only over offsets", "[gamedata_binaries]")
{
    const json current = { { "A", Offset(10, 11) }, { "Sig", Signature("55 48") } };
    const json otherOffsets = { { "A", Offset(12, 11) }, { "Sig", Signature("55 48") } };
    const json otherSignatures = { { "A", Offset(10, 11) }, { "Sig", Signature("55 49") } };

    // The feed moved on to a rebuild this server does not run.
    CHECK(HoldBack(Verdict::Differ, true, current, otherOffsets, "linux") == std::vector<std::string>{ "A" });
    // Signatures are checked by scanning these binaries; they are no reason to hold back.
    CHECK(HoldBack(Verdict::Differ, true, current, otherSignatures, "linux").empty());
    // Only the other platform's offset moved.
    CHECK(HoldBack(Verdict::Differ, true, current, otherOffsets, "windows").empty());
    // The server just moved to this game version: its file is from another one, the feed's is better.
    CHECK(HoldBack(Verdict::Differ, false, current, otherOffsets, "linux").empty());
    // Vouched for, or nothing to go by: as before.
    CHECK(HoldBack(Verdict::Match, true, current, otherOffsets, "linux").empty());
    CHECK(HoldBack(Verdict::Unknown, true, current, otherOffsets, "linux").empty());
}

TEST_CASE("a vouch stands only while the compared binaries are still those files", "[gamedata_binaries]")
{
    const json recorded = { { kServer, { { "size", 100 }, { "modified", -5 } } }, { kEngine, { { "size", 200 }, { "modified", 7 } } } };
    auto disk = [](std::uint64_t serverSize, std::int64_t serverModified, bool engine = true) {
        return [=](const std::string& path, std::uint64_t& size, std::int64_t& modified) {
            if (path == kServer) size = serverSize, modified = serverModified;
            else if (path == kEngine && engine)
                size = 200, modified = 7;
            else
                return false;
            return true;
        };
    };

    CHECK(Unchanged(recorded, disk(100, -5)));
    // A game update under the same version rewrote libserver.so.
    CHECK_FALSE(Unchanged(recorded, disk(100, -4)));
    CHECK_FALSE(Unchanged(recorded, disk(101, -5)));
    CHECK_FALSE(Unchanged(recorded, disk(100, -5, false)));

    // Nothing recorded: as before this existed.
    CHECK(Unchanged(json(), disk(1, 1)));
    CHECK(Unchanged(json::object(), disk(1, 1)));
    // A record that cannot be read is not a vouch.
    CHECK_FALSE(Unchanged(json{ { kServer, "text" } }, disk(100, -5)));
    CHECK_FALSE(Unchanged(json{ { "/etc/passwd", { { "size", 1 }, { "modified", 1 } } } }, disk(100, -5)));
}
