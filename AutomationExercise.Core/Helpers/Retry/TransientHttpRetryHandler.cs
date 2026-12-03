using System.Net;
using NUnit.Framework;

namespace AutomationExercise.Helpers.Retry;

/// <summary>
/// Retries HTTP calls that fail for a transient reason, so one network blip
/// against the live site does not fail a test.
///
/// What is retried:
///   - The connection could not be established (any method – the request never reached the server).
///   - Any other network error, and HTTP 502 / 503 / 504 – only for idempotent methods
///     (GET, HEAD, OPTIONS, PUT, DELETE). POST is not retried on these, because the server
///     may already have processed it (for example, created the account).
///   - The site's "under heavy load (queue full)" page (any method, any status code).
///     The site rejected the request before processing it, so resending POST is safe.
///
/// What is NOT retried:
///   - Timeouts. HttpClient.Timeout covers the call including its retries, so a call that
///     hangs fails with a timeout error, not after several long waits.
///   - Any other status code. Assertions always see the real response.
///
/// Every retry is written to the test output as [RETRY], so a flaky endpoint stays visible.
/// The pause doubles on each retry: firstDelay, 2 × firstDelay, 4 × firstDelay, …
/// </summary>
public sealed class TransientHttpRetryHandler : DelegatingHandler
{
    private static readonly HttpStatusCode[] TransientStatusCodes =
        [HttpStatusCode.BadGateway, HttpStatusCode.ServiceUnavailable, HttpStatusCode.GatewayTimeout];

    /// <summary>
    /// Text of the page the site returns instead of the API response when its request queue
    /// is full [VERIFIED 2026-12-03 – comes with HTTP 503 from Cloudflare; seen on GET and POST].
    /// </summary>
    private const string QueueFullMarker = "under heavy load (queue full)";

    private readonly int      _maxRetries;
    private readonly TimeSpan _firstDelay;

    public TransientHttpRetryHandler(int maxRetries, TimeSpan firstDelay, HttpMessageHandler innerHandler)
        : base(innerHandler)
    {
        _maxRetries = Math.Max(0, maxRetries);
        _firstDelay = firstDelay;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        for (var attempt = 0; ; attempt++)
        {
            string? reason;
            try
            {
                var response = await base.SendAsync(request, cancellationToken);

                reason = attempt < _maxRetries
                    ? await GetRetryReasonAsync(request.Method, response, cancellationToken)
                    : null;

                if (reason is null)
                    return response;

                response.Dispose();
            }
            catch (HttpRequestException ex) when (attempt < _maxRetries && IsRetryable(ex, request.Method))
            {
                reason = $"{ex.HttpRequestError}: {ex.Message}";
            }

            var delay = _firstDelay * (1 << attempt);
            TestContext.WriteLine(
                $"[RETRY] {request.Method} {request.RequestUri} – attempt {attempt + 2}/{_maxRetries + 1} " +
                $"in {delay.TotalSeconds:0.##} s ({reason})");

            await Task.Delay(delay, cancellationToken);
        }
    }

    /// <summary>Returns why the response should be retried, or null to return it to the caller.</summary>
    private static async Task<string?> GetRetryReasonAsync(
        HttpMethod method, HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var status = (int)response.StatusCode;

        // ReadAsStringAsync buffers the content, so the caller can still read it afterwards.
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        if (body.Contains(QueueFullMarker, StringComparison.OrdinalIgnoreCase))
            return $"queue full page, HTTP {status}";

        if (IsIdempotent(method) && TransientStatusCodes.Contains(response.StatusCode))
            return $"HTTP {status}";

        return null;
    }

    private static bool IsRetryable(HttpRequestException ex, HttpMethod method) =>
        ex.HttpRequestError is HttpRequestError.ConnectionError or HttpRequestError.NameResolutionError
        || IsIdempotent(method);

    private static bool IsIdempotent(HttpMethod method) =>
        method == HttpMethod.Get
        || method == HttpMethod.Head
        || method == HttpMethod.Options
        || method == HttpMethod.Put
        || method == HttpMethod.Delete;
}
