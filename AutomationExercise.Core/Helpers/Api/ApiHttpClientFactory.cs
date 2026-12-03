using AutomationExercise.Configuration;
using AutomationExercise.Helpers.Retry;

namespace AutomationExercise.Helpers.Api;

/// <summary>
/// The one place that builds HttpClient instances for the automationexercise.com API.
/// Every client gets the base URL, the timeout and transient-error retry from ApiSettings
/// (Api section in appsettings.json). Never create an API HttpClient with "new HttpClient".
/// </summary>
public static class ApiHttpClientFactory
{
    /// <summary>Pause before the first retry. It doubles on each next retry.</summary>
    private static readonly TimeSpan FirstRetryDelay = TimeSpan.FromSeconds(1);

    public static HttpClient Create(ApiSettings settings)
    {
        var handler = new TransientHttpRetryHandler(
            settings.RetryCount, FirstRetryDelay, new HttpClientHandler());

        return new HttpClient(handler)
        {
            BaseAddress = new Uri(settings.BaseUrl),
            // Covers one call including its retries. Retries only follow fast failures,
            // so a call that hangs still fails after this time with a timeout error.
            Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds)
        };
    }
}
