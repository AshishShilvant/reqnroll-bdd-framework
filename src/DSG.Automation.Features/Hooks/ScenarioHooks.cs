using DSG.Automation.Core.Config;
using Reqnroll;
using Serilog;

namespace DSG.Automation.Features.Hooks;

/// <summary>
/// Scenario-level hooks — run before and after every scenario.
///
/// Responsibilities:
///   - Log scenario start / end with tags and status
///   - Inject shared ScenarioContext data (config, timestamps)
///   - Capture failure diagnostics for triage
/// </summary>
[Binding]
public sealed class ScenarioHooks
{
    private readonly ScenarioContext _scenarioContext;
    private readonly FrameworkConfig _config;

    public ScenarioHooks(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
        _config = ConfigurationManager.Load();
    }

    [BeforeScenario(Order = 10)]
    public void BeforeScenario()
    {
        var tags = string.Join(", ", _scenarioContext.ScenarioInfo.Tags);

        Log.Information("───────────────────────────────────────────────");
        Log.Information("SCENARIO : {Title}", _scenarioContext.ScenarioInfo.Title);
        Log.Information("TAGS     : {Tags}", string.IsNullOrEmpty(tags) ? "(none)" : tags);
        Log.Information("ENV      : {Env}", _config.Environment);

        // Expose config and start time to step definitions via context
        _scenarioContext.Set(_config, "FrameworkConfig");
        _scenarioContext.Set(DateTime.UtcNow, "ScenarioStartTime");
    }

    [AfterScenario(Order = 10)]
    public void AfterScenario()
    {
        var startTime = _scenarioContext.Get<DateTime>("ScenarioStartTime");
        var duration  = DateTime.UtcNow - startTime;
        var status    = _scenarioContext.TestError is null ? "PASSED" : "FAILED";

        Log.Information("STATUS   : {Status} ({Duration:F1}s)",
            status, duration.TotalSeconds);

        if (_scenarioContext.TestError is not null)
        {
            Log.Error("FAILURE  : {Error}", _scenarioContext.TestError.Message);
            CaptureFailureDiagnostics();
        }

        Log.Information("───────────────────────────────────────────────");
    }

    private void CaptureFailureDiagnostics()
    {
        // Extension point: add output file capture, API response dumps,
        // or any provider-specific diagnostics here.
        Log.Debug("Failure diagnostics captured for scenario: {Title}",
            _scenarioContext.ScenarioInfo.Title);
    }
}
