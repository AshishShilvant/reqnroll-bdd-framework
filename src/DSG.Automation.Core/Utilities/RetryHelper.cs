using Serilog;

namespace DSG.Automation.Core.Utilities;

/// <summary>
/// Simple retry helper for flaky operations — file I/O, API calls, service polling.
/// Configured from FrameworkConfig.DataSource.RetryCount / RetryDelaySeconds.
/// </summary>
public static class RetryHelper
{
    /// <summary>
    /// Executes <paramref name="action"/> up to <paramref name="maxAttempts"/> times.
    /// Waits <paramref name="delaySeconds"/> between attempts.
    /// Throws the last exception if all attempts fail.
    /// </summary>
    public static void Execute(
        Action action,
        int maxAttempts = 3,
        int delaySeconds = 2,
        string? context = null)
    {
        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                action();
                return;
            }
            catch (Exception ex) when (attempt < maxAttempts)
            {
                Log.Warning(
                    "Attempt {Attempt}/{Max} failed{Context}: {Message}. Retrying in {Delay}s...",
                    attempt, maxAttempts,
                    context is null ? "" : $" [{context}]",
                    ex.Message,
                    delaySeconds);

                Thread.Sleep(TimeSpan.FromSeconds(delaySeconds));
            }
        }
    }

    /// <summary>Async variant with configurable delay.</summary>
    public static async Task ExecuteAsync(
        Func<Task> action,
        int maxAttempts = 3,
        int delaySeconds = 2,
        string? context = null)
    {
        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                await action();
                return;
            }
            catch (Exception ex) when (attempt < maxAttempts)
            {
                Log.Warning(
                    "Async attempt {Attempt}/{Max} failed{Context}: {Message}. Retrying in {Delay}s...",
                    attempt, maxAttempts,
                    context is null ? "" : $" [{context}]",
                    ex.Message,
                    delaySeconds);

                await Task.Delay(TimeSpan.FromSeconds(delaySeconds));
            }
        }
    }

    /// <summary>
    /// Polls <paramref name="condition"/> until it returns true or timeout is reached.
    /// Useful for waiting on async service state changes.
    /// </summary>
    public static bool WaitUntil(
        Func<bool> condition,
        int timeoutSeconds = 30,
        int pollIntervalSeconds = 2,
        string? context = null)
    {
        var deadline = DateTime.UtcNow.AddSeconds(timeoutSeconds);

        while (DateTime.UtcNow < deadline)
        {
            if (condition()) return true;

            Log.Debug("Waiting for condition{Context}...", context is null ? "" : $" [{context}]");
            Thread.Sleep(TimeSpan.FromSeconds(pollIntervalSeconds));
        }

        Log.Warning("WaitUntil timed out after {Timeout}s{Context}", timeoutSeconds,
            context is null ? "" : $" [{context}]");
        return false;
    }
}
