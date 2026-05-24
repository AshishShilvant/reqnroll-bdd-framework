using DSG.Automation.Core.Config;
using Serilog;
using Serilog.Events;

namespace DSG.Automation.Core.Utilities;

/// <summary>
/// Centralised Serilog logger factory.
/// Writes to console and optionally to a rolling file.
/// Configured from FrameworkConfig — call Initialise() once in AssemblyHook.
/// </summary>
public static class FrameworkLogger
{
    private static bool _initialised;

    public static void Initialise(FrameworkConfig config)
    {
        if (_initialised) return;

        var level = config.Logging.LogLevel switch
        {
            "Debug"   => LogEventLevel.Debug,
            "Warning" => LogEventLevel.Warning,
            "Error"   => LogEventLevel.Error,
            _         => LogEventLevel.Information
        };

        var logConfig = new LoggerConfiguration()
            .MinimumLevel.Is(level)
            .WriteTo.Console(outputTemplate:
                "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}");

        if (config.Logging.LogToFile)
        {
            var logPath = Path.Combine(
                config.Logging.LogDirectory,
                config.Logging.LogFileName);

            logConfig = logConfig.WriteTo.File(
                logPath,
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 7,
                outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}");
        }

        Log.Logger = logConfig.CreateLogger();
        _initialised = true;

        Log.Information("Framework logger initialised. Environment: {Env}", config.Environment);
    }

    public static void CloseAndFlush() => Log.CloseAndFlush();
}
