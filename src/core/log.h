#pragma once

#include <memory>
#include <string>

#include <spdlog/fmt/ostr.h>
#include <spdlog/spdlog.h>

namespace counterstrikesharp {
class Log
{
  public:
    static void Init();
    static void Close();

    // Attaches a file sink writing to <logDirectory>/counterstrikesharp.log. Safe to
    // call after the addons root is resolved; on any failure (e.g. permissions) it
    // logs a warning and leaves the logger console-only instead of throwing.
    static void AttachFileSink(const std::string& logDirectory);

    // Sets the core logger level from a config string. Accepts spdlog and Serilog
    // spellings (verbose/trace, debug, information/info, warning/warn, error,
    // critical/fatal, off). Unknown values fall back to info.
    static void SetLevelFromString(const std::string& level);
    // How console lines look, from the core config's "ConsoleLogFormat": "classic" keeps
    // "18:16:06.040 [INF] (cssharp:native)   message", anything else is the compact
    // "18:16:06.040 CSS | message" (the level shown only from warning up). Mirrors
    // CoreLogging.SetConsoleFormat on the managed side; the log file is the same in both.
    static void SetConsoleFormat(const std::string& format);

    static std::shared_ptr<spdlog::logger>& GetCoreLogger() { return m_core_logger; }

  private:
    static std::shared_ptr<spdlog::logger> m_core_logger;
};
} // namespace counterstrikesharp

#define CSSHARP_CORE_TRACE(...)    ::counterstrikesharp::Log::GetCoreLogger()->trace(__VA_ARGS__)
#define CSSHARP_CORE_DEBUG(...)    ::counterstrikesharp::Log::GetCoreLogger()->debug(__VA_ARGS__)
#define CSSHARP_CORE_INFO(...)     ::counterstrikesharp::Log::GetCoreLogger()->info(__VA_ARGS__)
#define CSSHARP_CORE_WARN(...)     ::counterstrikesharp::Log::GetCoreLogger()->warn(__VA_ARGS__)
#define CSSHARP_CORE_ERROR(...)    ::counterstrikesharp::Log::GetCoreLogger()->error(__VA_ARGS__)
#define CSSHARP_CORE_CRITICAL(...) ::counterstrikesharp::Log::GetCoreLogger()->critical(__VA_ARGS__)
