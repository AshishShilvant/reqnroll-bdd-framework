namespace DSG.Automation.Core.Config;

/// <summary>
/// Strongly-typed representation of appsettings.json.
/// Loaded once at framework startup via ConfigurationManager.
/// </summary>
public sealed class FrameworkConfig
{
    public string Environment { get; init; } = "DEV";
    public DataSourceConfig DataSource { get; init; } = new();
    public ProvidersConfig Providers { get; init; } = new();
    public LoggingConfig Logging { get; init; } = new();
    public TestExecutionConfig TestExecution { get; init; } = new();
}

public sealed class DataSourceConfig
{
    public string BaseUrl { get; init; } = string.Empty;
    public int TimeoutSeconds { get; init; } = 30;
    public int RetryCount { get; init; } = 3;
    public int RetryDelaySeconds { get; init; } = 2;
}

public sealed class ProvidersConfig
{
    public string DefaultProvider { get; init; } = "FileProvider";
    public List<string> SupportedProviders { get; init; } = new();
}

public sealed class LoggingConfig
{
    public string LogLevel { get; init; } = "Information";
    public bool LogToFile { get; init; } = true;
    public string LogDirectory { get; init; } = "logs";
    public string LogFileName { get; init; } = "dsg-automation-.log";
}

public sealed class TestExecutionConfig
{
    public int ParallelWorkers { get; init; } = 2;
    public bool TakeScreenshotOnFailure { get; init; } = false;
    public bool CleanOutputOnStart { get; init; } = true;
}
