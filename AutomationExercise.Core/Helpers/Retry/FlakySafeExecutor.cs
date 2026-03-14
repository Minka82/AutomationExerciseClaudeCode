using NUnit.Framework;
using Polly;

namespace AutomationExercise.Helpers.Retry;

/// <summary>
/// Wraps Playwright and HttpClient operations with Polly retry pipelines.
/// Logs every retry attempt to NUnit output so failures are visible and diagnosable.
///
/// IMPORTANT – use sparingly:
///   Wrap only operations known to be transiently flaky on automationexercise.com
///   (e.g. overlay dismissal, first navigation after a cold start).
///   Do NOT wrap assertions – a retried assertion is a hidden false positive.
/// </summary>
public static class FlakySafeExecutor
{
    // Shared pipeline instances – stateless, safe for concurrent use across tests.
    private static readonly ResiliencePipeline UiPipeline  = RetryPolicy.CreateUiRetry();
    private static readonly ResiliencePipeline ApiPipeline = RetryPolicy.CreateApiRetry();

    // ──────────────────────────────────────────────────────────────────────────
    // UI (Playwright) operations
    // ──────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Executes a Playwright action with UI retry logic.
    /// Logs each retry attempt to NUnit output.
    /// </summary>
    /// <param name="action">The Playwright operation to execute.</param>
    /// <param name="operationDescription">
    /// Human-readable description written to test output on retry.
    /// Example: "click Add to Cart button on product #1".
    /// </param>
    public static async Task ExecuteUiAsync(Func<Task> action, string operationDescription = "")
    {
        var attempt = 0;
        await UiPipeline.ExecuteAsync(async ct =>
        {
            attempt++;
            if (attempt > 1)
                TestContext.WriteLine(
                    $"[RETRY] Attempt {attempt}/{RetryConstants.MaxUiRetries + 1} " +
                    $"for: {operationDescription}");

            await action();
        }, CancellationToken.None);
    }

    /// <summary>
    /// Executes a Playwright operation that returns a value with UI retry logic.
    /// </summary>
    public static async Task<T> ExecuteUiAsync<T>(Func<Task<T>> action, string operationDescription = "")
    {
        var attempt = 0;
        return await UiPipeline.ExecuteAsync(async ct =>
        {
            attempt++;
            if (attempt > 1)
                TestContext.WriteLine(
                    $"[RETRY] Attempt {attempt}/{RetryConstants.MaxUiRetries + 1} " +
                    $"for: {operationDescription}");

            return await action();
        }, CancellationToken.None);
    }

    // ──────────────────────────────────────────────────────────────────────────
    // API (HttpClient) operations
    // ──────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Executes an HttpClient call with API retry logic.
    /// </summary>
    public static async Task<T> ExecuteApiAsync<T>(Func<Task<T>> action)
    {
        return await ApiPipeline.ExecuteAsync(
            async ct => await action(),
            CancellationToken.None);
    }

    /// <summary>
    /// Executes an HttpClient call that returns no value with API retry logic.
    /// </summary>
    public static async Task ExecuteApiAsync(Func<Task> action)
    {
        await ApiPipeline.ExecuteAsync(
            async ct => await action(),
            CancellationToken.None);
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Internal constants (mirrors RetryPolicy defaults)
    // ──────────────────────────────────────────────────────────────────────────
    private static class RetryConstants
    {
        public const int MaxUiRetries  = 1;
        public const int MaxApiRetries = 1;
    }
}
