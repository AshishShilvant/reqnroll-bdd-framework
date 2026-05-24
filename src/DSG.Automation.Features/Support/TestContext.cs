using DSG.Automation.Core.Config;
using Reqnroll;

namespace DSG.Automation.Features.Support;

/// <summary>
/// Shared scenario state container — injected via Reqnroll's DI into any step class.
/// Avoids raw ScenarioContext.Set/Get dictionary lookups in step definitions.
///
/// Register in a Reqnroll DI extension if using custom containers;
/// otherwise Reqnroll auto-creates one instance per scenario.
/// </summary>
public sealed class TestContext
{
    public FrameworkConfig Config { get; } = ConfigurationManager.Load();

    // Provider execution state
    public string ProviderName   { get; set; } = string.Empty;
    public string InputFile      { get; set; } = string.Empty;
    public string OutputFilePath { get; set; } = string.Empty;
    public bool   ProviderFailed { get; set; }
    public string ErrorMessage   { get; set; } = string.Empty;

    // Timing
    public DateTime ScenarioStart { get; set; } = DateTime.UtcNow;

    // Execution order tracking (for ordering assertions)
    public List<string> ExecutionOrder { get; } = new();

    // Arbitrary key-value bag for step-to-step data passing
    private readonly Dictionary<string, object> _bag = new();

    public void Set<T>(string key, T value) where T : notnull => _bag[key] = value;

    public T Get<T>(string key) => (T)_bag[key];

    public bool Has(string key) => _bag.ContainsKey(key);
}
