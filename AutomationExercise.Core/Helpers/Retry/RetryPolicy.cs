using Microsoft.Playwright;
using Polly;
using Polly.Retry;

namespace AutomationExercise.Helpers.Retry;

/// <summary>
/// Polly v8 resilience pipelines for use in test automation.
///
/// IMPORTANT – retry philosophy:
///   Retry must synchronise with real application state, not hide flakiness.
///   Only use retry when the failure is known to be transient (network glitch,
///   animation in progress, overlay not yet dismissed).
///   Never retry to paper over a broken selector or a missing feature.
///
/// Two pipelines:
///   CreateUiRetry  – for Playwright operations that may transiently fail on a live site.
///   CreateApiRetry – for HttpClient calls that may fail due to transient network issues.
/// </summary>
public static class RetryPolicy
{
    /// <summary>
    /// Creates a Polly v8 pipeline that retries Playwright-specific transient failures.
    /// Handles: TimeoutException, PlaywrightException.
    ///
    /// Default: 1 retry with 500 ms constant delay.
    /// nunit.runsettings also sets retry=1 at the NUnit level as a second safety net.
    /// </summary>
    public static ResiliencePipeline CreateUiRetry(int retryCount = 1, int delayMs = 500)
    {
        return new ResiliencePipelineBuilder()
            .AddRetry(new RetryStrategyOptions
            {
                MaxRetryAttempts = retryCount,
                BackoffType      = DelayBackoffType.Constant,
                Delay            = TimeSpan.FromMilliseconds(delayMs),
                ShouldHandle     = new PredicateBuilder()
                    .Handle<TimeoutException>()
                    .Handle<PlaywrightException>()
            })
            .Build();
    }

    /// <summary>
    /// Creates a Polly v8 pipeline that retries HttpClient transient failures.
    /// Handles: HttpRequestException, TaskCanceledException (timeout).
    ///
    /// Default: 1 retry with 1 000 ms constant delay.
    /// </summary>
    public static ResiliencePipeline CreateApiRetry(int retryCount = 1, int delayMs = 1_000)
    {
        return new ResiliencePipelineBuilder()
            .AddRetry(new RetryStrategyOptions
            {
                MaxRetryAttempts = retryCount,
                BackoffType      = DelayBackoffType.Constant,
                Delay            = TimeSpan.FromMilliseconds(delayMs),
                ShouldHandle     = new PredicateBuilder()
                    .Handle<HttpRequestException>()
                    .Handle<TaskCanceledException>()
            })
            .Build();
    }
}
