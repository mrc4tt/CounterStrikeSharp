using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using Serilog.Sinks.SystemConsole.Themes;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace CounterStrikeSharp.API.Core.Logging;

public static class CoreLogging
{
    /// <summary>
    /// Width the "(cssharp:Foo)" / "(plugin:Foo)" tag is padded to in console output so
    /// messages start in the same column across framework and plugin lines. 26 fits the
    /// longest framework source ("(cssharp:GameDataProvider)"); longer plugin names simply
    /// overflow rather than being truncated.
    /// </summary>
    public const int SourceTagWidth = 26;

    /// <summary>Cyan — the framework's own "(cssharp:...)" tag.</summary>
    public const string TagColorCore = "\x1b[36m";

    /// <summary>Magenta — a plugin's "(plugin:...)" tag.</summary>
    public const string TagColorPlugin = "\x1b[35m";

    /// <summary>
    /// Renders a console source tag: pads to <see cref="SourceTagWidth"/> and *then* wraps
    /// the result in ANSI color.
    ///
    /// Both halves have to happen here rather than in the output template. Serilog's themed
    /// console sink emits its own style-set + reset around every token, so a raw \x1b[36m
    /// written into the template is cancelled by the sink's reset before the property is
    /// even printed (the tag came out theme-grey). And padding via the template's alignment
    /// ({Tag,-26}) has to run on the uncolored text, otherwise the escape bytes count toward
    /// the width and the column goes ragged. Escapes are always emitted — panels like
    /// pterodactyl read the pipe and render them; a plain terminal shows them as color too.
    /// </summary>
    public static string FormatSourceTag(string tag, string color) =>
        color + tag.PadRight(SourceTagWidth) + "\x1b[0m";

    /// <summary>
    /// Level token as it appears in console + file output: three upper-case chars
    /// (VRB/DBG/INF/WRN/ERR/FTL). Fixed width, unlike the u4/u5 forms which produced
    /// ragged, half-truncated words ("INFOR", "WARNI", "EROR").
    /// </summary>
    public const string LevelToken = "{Level:u3}";

    /// <summary>
    /// Shared console theme. Serilog's built-in themes leave Information uncoloured and
    /// Debug/Verbose the same grey as ordinary text, which makes a warning easy to miss in
    /// a wall of boot output. Written as raw ANSI (not <see cref="SystemConsoleTheme"/>) so
    /// the colors survive docker / screen / pterodactyl pipes, where the Windows console
    /// API path emits nothing.
    /// </summary>
    public static readonly AnsiConsoleTheme ConsoleTheme = new(
        new Dictionary<ConsoleThemeStyle, string>
        {
            [ConsoleThemeStyle.Text] = "\x1b[0m",
            [ConsoleThemeStyle.SecondaryText] = "\x1b[90m",
            [ConsoleThemeStyle.TertiaryText] = "\x1b[90m",
            [ConsoleThemeStyle.Invalid] = "\x1b[33m",
            [ConsoleThemeStyle.Null] = "\x1b[94m",
            [ConsoleThemeStyle.Name] = "\x1b[37m",
            [ConsoleThemeStyle.String] = "\x1b[96m",
            [ConsoleThemeStyle.Number] = "\x1b[95m",
            [ConsoleThemeStyle.Boolean] = "\x1b[94m",
            [ConsoleThemeStyle.Scalar] = "\x1b[96m",
            [ConsoleThemeStyle.LevelVerbose] = "\x1b[90m",
            [ConsoleThemeStyle.LevelDebug] = "\x1b[90m",
            [ConsoleThemeStyle.LevelInformation] = "\x1b[32m",
            [ConsoleThemeStyle.LevelWarning] = "\x1b[33m",
            [ConsoleThemeStyle.LevelError] = "\x1b[91m",
            [ConsoleThemeStyle.LevelFatal] = "\x1b[97;41m",
        });

    /// <summary>
    /// Name of the pre-rendered head of a compact console line, set by
    /// <see cref="SourceContextEnricher"/> and <see cref="PluginNameEnricher"/>: see
    /// <see cref="FormatCompactHead"/>.
    /// </summary>
    public const string CompactHeadPropertyName = "ConsoleHead";

    /// <summary>What a framework line is headed with in the compact console format.</summary>
    public const string CompactCoreName = "CSS";

    /// <summary>
    /// The console line of the compact format: time, <see cref="FormatCompactHead"/>, message.
    /// </summary>
    public const string CompactConsoleTemplate =
        "{Timestamp:HH:mm:ss.fff} {" + CompactHeadPropertyName + ":l} {Message:lj}{NewLine}{Exception}";

    /// <summary>
    /// Whether the console shows the compact format ("14:02:11.305 CSS | message",
    /// "14:02:11.412 WRN MatchZy | message") or the classic one
    /// ("14:02:11.305 [INF] (cssharp:Core)   message"). Set from the core config's
    /// "ConsoleLogFormat"; both formats' sinks exist from the start and each event goes to the
    /// one this selects, so css_core_reload switches without a restart. The log files are
    /// the same in both.
    /// </summary>
    public static bool CompactConsole { get; private set; } = true;

    /// <summary>"classic" selects the classic console format; anything else the compact one.</summary>
    public static void SetConsoleFormat(string? format) => CompactConsole = ParseConsoleFormat(format);

    /// <summary>True for the compact format. Pure — no side effects.</summary>
    public static bool ParseConsoleFormat(string? format) =>
        !string.Equals(format?.Trim(), "classic", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Head of a compact console line: who is speaking, and the level only when it is a warning
    /// or worse, so those are the lines that stand out. "CSS |" in cyan for the framework,
    /// the plugin's name in magenta for a plugin, "WRN MatchZy |" for a plugin's warning.
    /// Nothing is padded: the "|" marks where the message starts whatever the name's length.
    /// </summary>
    public static string FormatCompactHead(LogEventLevel level, string name, string color)
    {
        var levelPart = level switch
        {
            LogEventLevel.Warning => "\x1b[33mWRN\x1b[0m ",
            LogEventLevel.Error => "\x1b[91mERR\x1b[0m ",
            LogEventLevel.Fatal => "\x1b[97;41mFTL\x1b[0m ",
            LogEventLevel.Debug => "\x1b[90mDBG\x1b[0m ",
            LogEventLevel.Verbose => "\x1b[90mVRB\x1b[0m ",
            _ => "",
        };

        return levelPart + color + name + "\x1b[0m \x1b[90m|\x1b[0m";
    }

    public static ILoggerFactory Factory { get; private set; } = null!;
    private static Logger? SerilogLogger { get; set; }

    /// <summary>
    /// The single writer of logs/log-&lt;date&gt;.txt and logs/log-errors-&lt;date&gt;.txt — the
    /// framework's and every plugin's output in one place. The core logger and every plugin
    /// logger forward into it with WriteTo.Logger instead of each opening their own sink on
    /// the same path, because the two obvious alternatives are both broken:
    ///
    ///   * one FileSink per plugin with shared: false — the second plugin's sink hits a
    ///     sharing violation on the already-open file and CreateLogger() throws, taking
    ///     the plugin load with it;
    ///   * one FileSink per plugin with shared: true — Serilog's shared mode guards the
    ///     file with a *named* Mutex, which on Linux is a PAL SharedMemory object. Closing
    ///     that handle runs SharedMemoryProcessDataHeader::Close -> `delete m_data`, and
    ///     under .NET 10 libcoreclr imports plain operator new/delete from the global
    ///     scope, where libtier0.so provides them: tier0's _ZdlPv tail-calls
    ///     g_pMemAlloc->Free(), so a glibc-allocated PAL object is handed to Valve's
    ///     allocator and the server takes a SIGSEGV inside libtier0.so. (.NET 8's
    ///     libcoreclr kept those operators internal, which is why this only started with
    ///     the .NET 10 build.) Rolling is daily, so the close clustered just after
    ///     midnight — one mutex per plugin per rollover.
    ///
    /// Stays <see cref="Logger.None"/> until AddCoreLogging has run, so a plugin logger
    /// built before then forwards into a sink that drops instead of throwing.
    /// </summary>
    public static Serilog.ILogger PluginAggregateLogger { get; private set; } = Logger.None;

    /// <summary>Days of log files kept per file sink before Serilog deletes the oldest.</summary>
    public const int RetainedLogDays = 7;

    /// <summary>
    /// Name of the plain-text "cssharp:Foo" / "plugin:Foo" tag used by the file sinks, set
    /// by <see cref="SourceContextEnricher"/> and <see cref="PluginNameEnricher"/>. One
    /// property for both, because core and plugin events share the same file.
    /// </summary>
    public const string FileTagPropertyName = "FileTag";

    /// <summary>Output template shared by every file sink (and by per-plugin files).</summary>
    public const string FileOutputTemplate =
        "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [" + LevelToken + "] ({FileTag:l}) {Message:lj}{NewLine}{Exception}";

    // Live minimum-level control. Defaults to Information so the demoted boot/init
    // lines stay hidden; CoreConfig.Load() drives it from the "LogVerbosity" setting
    // and css_core_reload re-applies it without a restart.
    private static readonly LoggingLevelSwitch LevelSwitch = new(LogEventLevel.Information);

    /// <summary>
    /// Sets the framework's minimum log level from a config string. Accepts Serilog
    /// and spdlog spellings (verbose/trace, debug, information/info, warning/warn,
    /// error, fatal/critical). Unknown values fall back to Information.
    /// </summary>
    public static void SetVerbosity(string? level) => LevelSwitch.MinimumLevel = ParseVerbosity(level);

    /// <summary>
    /// Maps a config verbosity string to a Serilog level. Accepts Serilog and spdlog
    /// spellings (verbose/trace, debug, information/info, warning/warn, error,
    /// fatal/critical); null/blank/unknown fall back to Information. Pure — no side effects.
    /// </summary>
    public static LogEventLevel ParseVerbosity(string? level) =>
        (level?.Trim().ToLowerInvariant()) switch
        {
            "verbose" or "trace" => LogEventLevel.Verbose,
            "debug" => LogEventLevel.Debug,
            "information" or "info" => LogEventLevel.Information,
            "warning" or "warn" => LogEventLevel.Warning,
            "error" => LogEventLevel.Error,
            "fatal" or "critical" => LogEventLevel.Fatal,
            _ => LogEventLevel.Information,
        };

    public static void AddCoreLogging(this ILoggingBuilder builder, string contentRoot)
    {
        if (SerilogLogger == null)
        {
            // Single owner of the on-disk logs (see PluginAggregateLogger): log-<date>.txt
            // holds core + plugin lines in time order, log-errors-<date>.txt only Error+.
            // Both run through one Async wrapper so file rolls + Serilog's retention scan
            // (PathRoller regex over the log dir) happen on a background thread instead of
            // stalling the game tick — a synchronous roll was measured at ~469ms on the game
            // thread. No level floor here: the core logger and each plugin logger apply
            // their own before forwarding.
            //
            // retainedFileCountLimit is set explicitly: Serilog's default keeps 31 files per
            // sink, which with one sink per plugin filled logs/ with hundreds of files.
            var aggregate = new LoggerConfiguration()
                .MinimumLevel.Verbose()
                .WriteTo.Async(a =>
                {
                    a.File(Path.Join(new[] { contentRoot, "logs", "log-.txt" }),
                        rollingInterval: RollingInterval.Day,
                        retainedFileCountLimit: RetainedLogDays,
                        outputTemplate: FileOutputTemplate);
                    // Errors-only sink: isolates crashes/load failures (incl. plugin blame
                    // reports) into one file that can be handed to a plugin author without
                    // wading through the full info-level log.
                    a.File(Path.Join(new[] { contentRoot, "logs", "log-errors-.txt" }),
                        rollingInterval: RollingInterval.Day,
                        retainedFileCountLimit: RetainedLogDays,
                        restrictedToMinimumLevel: LogEventLevel.Error,
                        outputTemplate: FileOutputTemplate);
                })
                .CreateLogger();

            SerilogLogger = new LoggerConfiguration()
                .MinimumLevel.ControlledBy(LevelSwitch)
                .Enrich.FromLogContext()
                .Enrich.With<SourceContextEnricher>()
                // ANSI theme (raw \x1b[..m escapes) so colors survive docker/screen/
                // pterodactyl pipes — unlike SystemConsoleTheme which uses the Windows
                // console API and produces no color when redirected. SourceTag arrives
                // already colored cyan and already padded (see FormatSourceTag) so the
                // framework's own lines stand out from game-engine output and messages
                // line up in one column. Only the console sink carries escapes; the file
                // sinks stay plain text and use the uncolored FileTag instead.
                // The console sink is wrapped in Async for the same reason the file sinks
                // are, but against a different failure: Console.Out is an unbuffered
                // write(2) to stdout, and on a real server stdout is a PIPE -- docker
                // logs, pterodactyl's daemon, screen, systemd-journald. When the reader
                // falls behind, the 64 KiB pipe buffer fills and the write BLOCKS the
                // caller. Every core log line is written from the game thread, so a
                // stalled log consumer stalls the tick: the server spike-lags because
                // something outside it stopped reading its console. Async moves the write
                // to a background thread, which turns that stall into queue depth.
                //
                // blockWhenFull: false is the point of the exercise -- when the queue
                // fills (10k events) Serilog DROPS the event rather than applying
                // backpressure to the game thread. Losing console lines during a log
                // storm is strictly better than dropping ticks; the file sinks are
                // the durable record, and fatal_reporter.cpp writes crash breadcrumbs
                // with a direct write(2) to stderr that does not go through Serilog.
                //
                // Two console sinks, one per format (see CompactConsole): a template is fixed
                // when its sink is built, and the format comes from the core config, which is
                // read later and can be reloaded.
                .WriteTo.Logger(classic => classic
                    .Filter.ByIncludingOnly(_ => !CompactConsole)
                    .WriteTo.Async(a => a.Console(
                        theme: ConsoleTheme,
                        outputTemplate:
                        "{Timestamp:HH:mm:ss.fff} [" + LevelToken + "] {SourceTag:l} {Message:lj}{NewLine}{Exception}"),
                        bufferSize: 10000, blockWhenFull: false))
                .WriteTo.Logger(compact => compact
                    .Filter.ByIncludingOnly(_ => CompactConsole)
                    .WriteTo.Async(a => a.Console(
                        theme: ConsoleTheme,
                        outputTemplate: CompactConsoleTemplate),
                        bufferSize: 10000, blockWhenFull: false))
                // Framework lines go to disk through the shared combined logger above, so
                // core and plugin output land in one file in the order they happened.
                .WriteTo.Logger(aggregate)
                .CreateLogger();
            PluginAggregateLogger = aggregate;

            // Every sink is now behind an Async wrapper, so anything still sitting in a
            // queue when the process ends is lost unless the logger is disposed. Nothing
            // in the tree disposed it before (the sinks were synchronous, so there was
            // nothing to lose); ProcessExit fires on a clean `quit` and drains both
            // queues. A hard crash still bypasses this -- that is what the direct
            // write(2) breadcrumb in fatal_reporter.cpp is for.
            var logger = SerilogLogger;
            AppDomain.CurrentDomain.ProcessExit += (_, _) =>
            {
                logger.Dispose();
                aggregate.Dispose();
            };

            Factory =
                LoggerFactory.Create(builder => { builder.AddSerilog(SerilogLogger); });
        }

        builder.AddSerilog(SerilogLogger);
    }
}