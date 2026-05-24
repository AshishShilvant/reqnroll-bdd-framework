using Serilog;

namespace DSG.Automation.Core.Utilities;

/// <summary>
/// File system helpers used across DSG provider test scenarios.
/// Handles common patterns: date-suffixed filenames, output comparison,
/// directory cleanup, and safe file reads with retry.
/// </summary>
public static class FileHelper
{
    /// <summary>
    /// Resolves a filename that may contain a {CURRENT_DATE} placeholder.
    /// Example: "output_{CURRENT_DATE}.csv" → "output_2026-05-24.csv"
    /// </summary>
    public static string ResolveDateSuffix(string fileNameTemplate, DateTime? date = null)
    {
        var effectiveDate = date ?? DateTime.UtcNow;
        return fileNameTemplate.Replace(
            "{CURRENT_DATE}",
            effectiveDate.ToString("yyyy-MM-dd"),
            StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Reads all lines from a file, retrying on transient I/O errors.
    /// </summary>
    public static string[] ReadAllLines(string filePath, int retryCount = 3, int delaySeconds = 2)
    {
        string[]? result = null;
        RetryHelper.Execute(
            () => result = File.ReadAllLines(filePath),
            maxAttempts: retryCount,
            delaySeconds: delaySeconds,
            context: $"ReadAllLines:{Path.GetFileName(filePath)}");
        return result!;
    }

    /// <summary>
    /// Compares two files line-by-line, ignoring trailing whitespace.
    /// Returns list of differences (empty = files match).
    /// </summary>
    public static IReadOnlyList<FileDifference> CompareFiles(
        string expectedPath,
        string actualPath,
        bool ignoreHeaderRow = false)
    {
        var expected = ReadAllLines(expectedPath);
        var actual   = ReadAllLines(actualPath);

        var differences = new List<FileDifference>();
        int startLine   = ignoreHeaderRow ? 1 : 0;
        int maxLines    = Math.Max(expected.Length, actual.Length);

        for (int i = startLine; i < maxLines; i++)
        {
            var exp = i < expected.Length ? expected[i].TrimEnd() : "<missing>";
            var act = i < actual.Length   ? actual[i].TrimEnd()   : "<missing>";

            if (!string.Equals(exp, act, StringComparison.Ordinal))
            {
                differences.Add(new FileDifference(LineNumber: i + 1, Expected: exp, Actual: act));
            }
        }

        if (differences.Count > 0)
            Log.Warning("File comparison found {Count} difference(s) between '{Expected}' and '{Actual}'",
                differences.Count, Path.GetFileName(expectedPath), Path.GetFileName(actualPath));

        return differences;
    }

    /// <summary>Cleans a directory, recreating it empty. Safe to call if dir doesn't exist.</summary>
    public static void CleanDirectory(string directoryPath)
    {
        if (Directory.Exists(directoryPath))
        {
            Directory.Delete(directoryPath, recursive: true);
            Log.Debug("Cleaned directory: {Dir}", directoryPath);
        }
        Directory.CreateDirectory(directoryPath);
    }

    /// <summary>Waits for a file to appear within a timeout window.</summary>
    public static bool WaitForFile(string filePath, int timeoutSeconds = 30, int pollIntervalSeconds = 2)
    {
        return RetryHelper.WaitUntil(
            () => File.Exists(filePath),
            timeoutSeconds: timeoutSeconds,
            pollIntervalSeconds: pollIntervalSeconds,
            context: $"WaitForFile:{Path.GetFileName(filePath)}");
    }
}

/// <summary>Represents a single line-level difference between two files.</summary>
public sealed record FileDifference(int LineNumber, string Expected, string Actual);
