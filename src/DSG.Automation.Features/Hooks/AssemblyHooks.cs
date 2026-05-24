using DSG.Automation.Core.Config;
using DSG.Automation.Core.Utilities;
using Reqnroll;
using Serilog;

namespace DSG.Automation.Features.Hooks;

/// <summary>
/// Assembly-level hooks — run ONCE per test session (not per scenario).
///
/// Responsibilities:
///   - Load and validate framework configuration
///   - Initialise the Serilog logger
///   - Clean test output directories if configured
///
/// NUnit assembly fixture is wired via Reqnroll's [BeforeTestRun] / [AfterTestRun].
/// </summary>
[Binding]
public static class AssemblyHooks
{
    [BeforeTestRun]
    public static void BeforeTestRun()
    {
        var config = ConfigurationManager.Load();
        FrameworkLogger.Initialise(config);

        Log.Information("═══════════════════════════════════════════════");
        Log.Information("DSG Automation Framework — Test Run Starting");
        Log.Information("Environment : {Env}", config.Environment);
        Log.Information("Provider    : {Provider}", config.Providers.DefaultProvider);
        Log.Information("Base URL    : {Url}", config.DataSource.BaseUrl);
        Log.Information("═══════════════════════════════════════════════");

        if (config.TestExecution.CleanOutputOnStart)
        {
            FileHelper.CleanDirectory("test-output");
            Log.Information("Test output directory cleaned.");
        }
    }

    [AfterTestRun]
    public static void AfterTestRun()
    {
        Log.Information("═══════════════════════════════════════════════");
        Log.Information("DSG Automation Framework — Test Run Complete");
        Log.Information("═══════════════════════════════════════════════");
        FrameworkLogger.CloseAndFlush();
    }
}
