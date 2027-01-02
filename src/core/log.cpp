#include "core/log.h"

#include <cctype>
#include <chrono>
#include <filesystem>
#include <string_view>

#include <spdlog/async.h>
#include <spdlog/pattern_formatter.h>
#include <spdlog/sinks/basic_file_sink.h>
#include <spdlog/sinks/stdout_color_sinks.h>
#include <spdlog/cfg/env.h>

namespace counterstrikesharp {
std::shared_ptr<spdlog::logger> Log::m_core_logger;

namespace {
// %* in the patterns below: the three-letter level token the managed Serilog output uses
// (VRB/DBG/INF/WRN/ERR/FTL), so native and managed lines share one format on the console.
class Level3Flag : public spdlog::custom_flag_formatter
{
  public:
    void format(const spdlog::details::log_msg& msg, const std::tm&, spdlog::memory_buf_t& dest) override
    {
        static constexpr const char* names[] = { "VRB", "DBG", "INF", "WRN", "ERR", "FTL", "OFF" };
        const char* name = names[static_cast<int>(msg.level)];
        dest.append(name, name + 3);
    }

    std::unique_ptr<custom_flag_formatter> clone() const override { return std::make_unique<Level3Flag>(); }
};

// Head of a compact console line: nothing for an info line, the coloured level for the rest,
// so warnings and errors are the lines that stand out (CoreLogging.FormatCompactHead).
class CompactLevelFlag : public spdlog::custom_flag_formatter
{
  public:
    void format(const spdlog::details::log_msg& msg, const std::tm&, spdlog::memory_buf_t& dest) override
    {
        std::string_view text;
        switch (msg.level)
        {
            case spdlog::level::trace:
                text = "\x1b[90mVRB\x1b[0m ";
                break;
            case spdlog::level::debug:
                text = "\x1b[90mDBG\x1b[0m ";
                break;
            case spdlog::level::warn:
                text = "\x1b[33mWRN\x1b[0m ";
                break;
            case spdlog::level::err:
                text = "\x1b[91mERR\x1b[0m ";
                break;
            case spdlog::level::critical:
                text = "\x1b[97;41mFTL\x1b[0m ";
                break;
            default:
                break;
        }
        dest.append(text.data(), text.data() + text.size());
    }
    std::unique_ptr<custom_flag_formatter> clone() const override { return std::make_unique<CompactLevelFlag>(); }
};

std::unique_ptr<spdlog::formatter> MakeFormatter(const std::string& pattern)
{
    auto formatter = std::make_unique<spdlog::pattern_formatter>();
    formatter->add_flag<Level3Flag>('*').add_flag<CompactLevelFlag>('!').set_pattern(pattern);
    return formatter;
}

// Mirrors the managed console template (CoreLogging.cs): time, colored level, cyan source
// tag padded to CoreLogging.SourceTagWidth (26), message.
constexpr const char* kClassicConsolePattern = "%H:%M:%S.%e [%^%*%$] \x1b[36m(cssharp:native)          \x1b[0m %v";
// Mirrors CoreLogging.CompactConsoleTemplate: time, level from warning up, "CSS |", message.
constexpr const char* kCompactConsolePattern = "%H:%M:%S.%e %!\x1b[36mCSS\x1b[0m \x1b[90m|\x1b[0m %v";

std::shared_ptr<spdlog::sinks::sink> s_console_sink;
} // namespace

void Log::Init()
{
    // `meta unload` + `meta load`: the .so stays mapped (see CDotNetManager::Initialize), so the
    // logger from the first load is still registered. Building a second one replaced spdlog's
    // thread pool under it ("async flush: thread pool doesn't exist anymore" every 2 s) and
    // register_logger threw "logger with name 'CSSharp' already exists". Keep the first one.
    if (m_core_logger) return;

    // Console sink only. The file sink is attached later via AttachFileSink once
    // the addons root is known — Init() runs before the engine interfaces (and
    // thus the root directory) are available, and a relative log path here would
    // resolve against the engine's working directory, which the server user may
    // not own (the cause of the historical "Permission denied" startup crash).
    auto color_sink = std::make_shared<spdlog::sinks::stderr_color_sink_mt>();
#if _WIN32
    color_sink->set_color(spdlog::level::trace, 6);
#else
    color_sink->set_color(spdlog::level::trace, color_sink->yellow);
#endif
    // Compact until the core config says otherwise (SetConsoleFormat), as on the managed side.
    color_sink->set_formatter(MakeFormatter(kCompactConsolePattern));
    s_console_sink = color_sink;

    // Async logging so disk/console IO never runs on the caller (game) thread.
    // A synchronous logger with flush_on(info) wrote+fsync'd on whatever thread
    // logged -- any info-level line on the per-tick path stalled the game thread
    // for the duration of the write => frame spikes. The async_logger hands the
    // formatted message to a background worker instead.
    //
    // overrun_oldest: if the queue ever fills, drop the OLDEST queued message
    // rather than block the producer. Blocking here would reintroduce the exact
    // stall we are removing, so we trade (rare, only-under-flood) lost log lines
    // for a game thread that never waits on logging.
    spdlog::init_thread_pool(8192, 1);
    m_core_logger =
        std::make_shared<spdlog::async_logger>("CSSharp", color_sink, spdlog::thread_pool(), spdlog::async_overflow_policy::overrun_oldest);
    spdlog::register_logger(m_core_logger);
    m_core_logger->set_level(spdlog::level::info);
    // Flush only on warn+ instead of every info line. Combined with the periodic
    // flush below, info still reaches disk within ~2s without an fsync per line.
    m_core_logger->flush_on(spdlog::level::warn);
    spdlog::flush_every(std::chrono::seconds(2));

    spdlog::cfg::load_env_levels();
}

void Log::AttachFileSink(const std::string& logDirectory)
{
    if (!m_core_logger) return;

    // Once per process: the logger survives `meta unload` (see Init), and a second sink with
    // truncate=true cut the file the first one was still writing.
    static bool s_attached = false;
    if (s_attached) return;
    s_attached = true;

    // A failure to open the log file must NOT take down the server. Degrade to
    // console-only logging and warn, rather than letting spdlog's exception
    // propagate into std::terminate.
    try
    {
        std::filesystem::create_directories(logDirectory);
        const std::string path = logDirectory + "/counterstrikesharp.log";

        auto file_sink = std::make_shared<spdlog::sinks::basic_file_sink_mt>(path, true);
        file_sink->set_formatter(MakeFormatter("%Y-%m-%d %H:%M:%S.%e %z [%*] (cssharp:native) %v"));
        m_core_logger->sinks().push_back(file_sink);

        CSSHARP_CORE_DEBUG("Logging to file: {}", path);
    }
    catch (const std::exception& ex)
    {
        CSSHARP_CORE_WARN("Could not open log file in '{}' ({}). Continuing with console logging only.", logDirectory, ex.what());
    }
}

void Log::SetLevelFromString(const std::string& level)
{
    if (!m_core_logger) return;

    std::string l;
    l.reserve(level.size());
    for (char c : level)
        l.push_back((char)std::tolower((unsigned char)c));

    spdlog::level::level_enum parsed;
    if (l == "verbose" || l == "trace") parsed = spdlog::level::trace;
    else if (l == "debug")
        parsed = spdlog::level::debug;
    else if (l == "information" || l == "info")
        parsed = spdlog::level::info;
    else if (l == "warning" || l == "warn")
        parsed = spdlog::level::warn;
    else if (l == "error")
        parsed = spdlog::level::err;
    else if (l == "critical" || l == "fatal")
        parsed = spdlog::level::critical;
    else if (l == "off" || l == "none")
        parsed = spdlog::level::off;
    else
        parsed = spdlog::level::info;

    m_core_logger->set_level(parsed);
    // Keep flush trigger at warn+ regardless of verbosity. flush_on(parsed) at
    // info/debug/trace would fsync on (almost) every line, defeating the async
    // logger. The periodic flush_every set in Init() still drains lower levels.
    m_core_logger->flush_on(parsed < spdlog::level::warn ? spdlog::level::warn : parsed);
}

void Log::SetConsoleFormat(const std::string& format)
{
    if (!s_console_sink) return;

    std::string f;
    for (char c : format)
        if (!std::isspace((unsigned char)c)) f.push_back((char)std::tolower((unsigned char)c));

    s_console_sink->set_formatter(MakeFormatter(f == "classic" ? kClassicConsolePattern : kCompactConsolePattern));
}

void Log::Close()
{
    // Flush the async queue and join the worker thread BEFORE dropping the
    // logger. Otherwise the background worker could still be writing into sinks
    // that are being torn down on unload -> use-after-free. shutdown() drains
    // the thread pool and stops the worker.
    if (m_core_logger) m_core_logger->flush();
    spdlog::shutdown();
    m_core_logger = nullptr;
    s_console_sink = nullptr;
}
} // namespace counterstrikesharp
