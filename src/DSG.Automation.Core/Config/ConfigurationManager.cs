using Microsoft.Extensions.Configuration;

namespace DSG.Automation.Core.Config;

/// <summary>
/// Loads framework configuration from appsettings.json with optional
/// environment-specific overrides (appsettings.{env}.json) and
/// environment variable support for CI pipelines.
///
/// Usage:
///   var config = ConfigurationManager.Load();
///   var url = config.DataSource.BaseUrl;
/// </summary>
public static class ConfigurationManager
{
    private static FrameworkConfig? _instance;
    private static readonly object _lock = new();

    public static FrameworkConfig Load(string? environment = null)
    {
        if (_instance is not null)
            return _instance;

        lock (_lock)
        {
            if (_instance is not null)
                return _instance;

            var env = environment
                ?? System.Environment.GetEnvironmentVariable("TEST_ENVIRONMENT")
                ?? "DEV";

            var builder = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                .AddJsonFile($"appsettings.{env.ToLower()}.json", optional: true, reloadOnChange: false)
                .AddEnvironmentVariables(prefix: "DSG_");

            var config = builder.Build();

            _instance = new FrameworkConfig
            {
                Environment      = config["Environment"] ?? env,
                DataSource       = config.GetSection("DataSource").Get<DataSourceConfig>() ?? new(),
                Providers        = config.GetSection("Providers").Get<ProvidersConfig>() ?? new(),
                Logging          = config.GetSection("Logging").Get<LoggingConfig>() ?? new(),
                TestExecution    = config.GetSection("TestExecution").Get<TestExecutionConfig>() ?? new(),
            };

            return _instance;
        }
    }

    /// <summary>Reset singleton — used in test teardown to allow config reload.</summary>
    internal static void Reset() => _instance = null;
}
