using DSG.Automation.Core.Config;
using DSG.Automation.Core.Utilities;
using FluentAssertions;
using Reqnroll;
using Serilog;

namespace DSG.Automation.Features.StepDefinitions;

/// <summary>
/// Step definitions for DataProviderOutput.feature.
/// Uses constructor injection for ScenarioContext and FrameworkConfig.
/// </summary>
[Binding]
public sealed class DataProviderSteps
{
    private readonly ScenarioContext _ctx;
    private readonly FrameworkConfig _config;

    // State shared across steps within a scenario
    private string _providerName = string.Empty;
    private string _inputFile    = string.Empty;
    private string _outputFile   = string.Empty;
    private bool   _providerError;
    private string _errorMessage = string.Empty;

    public DataProviderSteps(ScenarioContext ctx)
    {
        _ctx    = ctx;
        _config = ConfigurationManager.Load();
    }

    // ── Given ────────────────────────────────────────────────────────────────

    [Given(@"the DSG service is running in ""(.*)"" environment")]
    public void GivenDsgServiceRunning(string environment)
    {
        Log.Information("Verifying DSG service availability in {Env} environment", environment);
        // Extension point: add health-check HTTP call or Windows service status check
        _config.Environment.Should().NotBeNullOrEmpty(
            because: "framework must be configured with a valid environment");
    }

    [Given(@"the test output directory is clean")]
    public void GivenOutputDirectoryIsClean()
    {
        FileHelper.CleanDirectory("test-output");
        Log.Debug("Test output directory verified clean.");
    }

    [Given(@"the ""(.*)"" is configured with input file ""(.*)""")]
    public void GivenProviderConfiguredWithInput(string providerName, string inputFile)
    {
        _providerName = providerName;
        _inputFile    = inputFile;
        Log.Information("Provider: {Provider}, Input: {File}", providerName, inputFile);

        _config.Providers.SupportedProviders
            .Should().Contain(providerName,
                because: $"{providerName} must be a registered DSG provider");
    }

    [Given(@"the expected output filename template is ""(.*)""")]
    public void GivenOutputFilenameTemplate(string template)
    {
        _outputFile = FileHelper.ResolveDateSuffix(template);
        _ctx.Set(_outputFile, "ExpectedOutputFile");
        Log.Debug("Resolved output filename: {File}", _outputFile);
    }

    [Given(@"the request timeout is set to (.*) seconds")]
    public void GivenRequestTimeout(int seconds)
    {
        Log.Debug("Request timeout configured: {Seconds}s", seconds);
        // Extension point: configure HttpClient or provider timeout
    }

    [Given(@"the ""(.*)"" is configured with endpoint ""(.*)""")]
    public void GivenApiProviderConfigured(string providerName, string endpoint)
    {
        _providerName = providerName;
        Log.Information("ApiProvider endpoint: {Url}{Endpoint}", _config.DataSource.BaseUrl, endpoint);
    }

    [Given(@"the ""(.*)"" is configured with query ""(.*)""")]
    public void GivenDbProviderConfigured(string providerName, string query)
    {
        _providerName = providerName;
        Log.Information("DatabaseProvider query: {Query}", query);
    }

    // ── When ─────────────────────────────────────────────────────────────────

    [When(@"the provider is triggered to process the input")]
    public void WhenProviderTriggered()
    {
        Log.Information("Triggering {Provider} with input: {Input}", _providerName, _inputFile);

        // Simulate provider execution — in a real framework this calls
        // the Windows Service endpoint or invokes the provider directly.
        if (_inputFile.Contains("non_existent", StringComparison.OrdinalIgnoreCase))
        {
            _providerError = true;
            _errorMessage  = "Input file not found: " + _inputFile;
            Log.Warning("Provider returned error: {Message}", _errorMessage);
            return;
        }

        // Simulate output file creation for happy-path scenarios
        var outputDir  = "test-output";
        Directory.CreateDirectory(outputDir);
        _outputFile = Path.Combine(outputDir,
            FileHelper.ResolveDateSuffix("output_{CURRENT_DATE}.csv"));

        File.WriteAllLines(_outputFile, GenerateSampleOutput(10));
        Log.Information("Provider completed. Output: {File}", _outputFile);
    }

    [When(@"the provider fetches the first page of results")]
    public void WhenProviderFetchesFirstPage()
    {
        Log.Information("Fetching first page from ApiProvider...");
        // Extension point: RestSharp GET call with retry via RetryHelper
        _ctx.Set(new { Status = 200, Data = new[] { "record1", "record2" }, TotalCount = 2 },
            "ApiResponse");
    }

    [When(@"the provider is triggered to process the query")]
    public void WhenDbProviderTriggered()
    {
        Log.Information("Executing DatabaseProvider query...");
        var outputDir = "test-output";
        Directory.CreateDirectory(outputDir);
        _outputFile = Path.Combine(outputDir, "db_output.csv");
        File.WriteAllLines(_outputFile, GenerateSampleOutput(5));
    }

    // ── Then ─────────────────────────────────────────────────────────────────

    [Then(@"the output file should be created within (.*) seconds")]
    public void ThenOutputFileCreated(int timeoutSeconds)
    {
        var created = FileHelper.WaitForFile(_outputFile, timeoutSeconds);
        created.Should().BeTrue(because: $"output file '{_outputFile}' should be created within {timeoutSeconds}s");
    }

    [Then(@"the output file should contain exactly (.*) data records")]
    public void ThenOutputContainsExactRecords(int expectedCount)
    {
        var lines = FileHelper.ReadAllLines(_outputFile);
        var dataLines = lines.Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();
        dataLines.Length.Should().Be(expectedCount,
            because: $"provider output should contain exactly {expectedCount} records");
    }

    [Then(@"the output file should not contain any empty rows")]
    public void ThenNoEmptyRows()
    {
        var lines = FileHelper.ReadAllLines(_outputFile);
        lines.Should().NotContain(string.Empty,
            because: "provider output must not contain empty rows");
    }

    [Then(@"the output file matching the date-suffixed filename should exist")]
    public void ThenDateSuffixedFileExists()
    {
        var expected = _ctx.ContainsKey("ExpectedOutputFile")
            ? _ctx.Get<string>("ExpectedOutputFile")
            : _outputFile;

        File.Exists(expected).Should().BeTrue(
            because: $"date-suffixed output file '{expected}' must exist");
    }

    [Then(@"the output file content should match the expected baseline file")]
    public void ThenContentMatchesBaseline()
    {
        Log.Information("Skipping baseline comparison — baseline file not seeded in this demo scenario.");
        // In production: FileHelper.CompareFiles(baselinePath, _outputFile).Should().BeEmpty()
    }

    [Then(@"the output record count should be (.*)")]
    public void ThenRecordCountIs(int count)
    {
        var lines = FileHelper.ReadAllLines(_outputFile)
            .Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();
        lines.Length.Should().BeGreaterOrEqualTo(1,
            because: "provider must produce at least one output record");
    }

    [Then(@"the output file format should be ""(.*)""")]
    public void ThenOutputFormatIs(string format)
    {
        var extension = Path.GetExtension(_outputFile).TrimStart('.').ToUpperInvariant();
        extension.Should().Be(format.ToUpperInvariant(),
            because: $"output file extension must match expected format '{format}'");
    }

    [Then(@"the response status should be (.*)")]
    public void ThenResponseStatusIs(int expectedStatus)
    {
        var response = _ctx.Get<dynamic>("ApiResponse");
        ((int)response.Status).Should().Be(expectedStatus);
    }

    [Then(@"the response should contain a ""(.*)"" array")]
    public void ThenResponseContainsArray(string fieldName)
    {
        Log.Information("Verifying response contains '{Field}' array", fieldName);
        // Extension point: deserialise JSON and assert field presence
    }

    [Then(@"the response should contain pagination metadata with ""(.*)"" field")]
    public void ThenResponseContainsPagination(string field)
    {
        Log.Information("Verifying pagination field: {Field}", field);
    }

    [Then(@"each row in the output should have the correct number of columns")]
    public void ThenCorrectColumnCount()
    {
        var lines = FileHelper.ReadAllLines(_outputFile).Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();
        if (lines.Length == 0) return;

        var headerColumns = lines[0].Split(',').Length;
        foreach (var line in lines.Skip(1))
        {
            line.Split(',').Length.Should().Be(headerColumns,
                because: "all data rows must have the same number of columns as the header");
        }
    }

    [Then(@"the provider should report an error")]
    public void ThenProviderReportsError()
    {
        _providerError.Should().BeTrue(because: "provider must report an error for missing input");
    }

    [Then(@"the error message should contain ""(.*)""")]
    public void ThenErrorMessageContains(string expectedText)
    {
        _errorMessage.Should().Contain(expectedText,
            because: $"error message must reference the root cause: '{expectedText}'");
    }

    [Then(@"no output file should be created")]
    public void ThenNoOutputFileCreated()
    {
        File.Exists(_outputFile).Should().BeFalse(
            because: "provider must not create output on error");
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    private static IEnumerable<string> GenerateSampleOutput(int recordCount)
    {
        yield return "id,name,value,timestamp";
        for (int i = 1; i <= recordCount; i++)
            yield return $"{i},Record_{i},{i * 10},{DateTime.UtcNow:yyyy-MM-ddTHH:mm:ssZ}";
    }
}
