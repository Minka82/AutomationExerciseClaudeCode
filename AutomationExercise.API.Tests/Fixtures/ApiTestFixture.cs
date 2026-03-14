using NUnit.Framework;

// ── Assembly-level parallelism configuration ──────────────────────────────────
// ParallelScope.All = test methods within a class also run in parallel.
// Safe for API tests because they are stateless (no shared browser/context).
[assembly: Parallelizable(ParallelScope.All)]
[assembly: LevelOfParallelism(4)]

namespace AutomationExercise.API.Tests.Fixtures;

/// <summary>
/// Suite-level setup for all API tests.
/// Runs once before any test in the assembly starts.
///
/// Responsibilities:
///   - Verify that the base URL is reachable (fail fast with a clear message).
///   - Log suite start/end times.
/// </summary>
[SetUpFixture]
public sealed class ApiTestFixture
{
    private const string BaseUrl = "https://automationexercise.com";

    [OneTimeSetUp]
    public async Task SuiteSetUpAsync()
    {
        TestContext.WriteLine("[Suite] AutomationExercise API Test Suite starting...");
        TestContext.WriteLine($"[Suite] Target: {BaseUrl}");
        TestContext.WriteLine($"[Suite] Time:   {DateTime.Now:yyyy-MM-dd HH:mm:ss}");

        await VerifyConnectivityAsync();
    }

    [OneTimeTearDown]
    public void SuiteTearDown()
    {
        TestContext.WriteLine($"[Suite] API Test Suite finished at {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Private helpers
    // ──────────────────────────────────────────────────────────────────────────

    private static async Task VerifyConnectivityAsync()
    {
        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
            var response = await client.GetAsync(BaseUrl);

            TestContext.WriteLine(
                $"[Suite] Connectivity check: {BaseUrl} → HTTP {(int)response.StatusCode}");
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                $"[Suite] Cannot reach {BaseUrl}. " +
                "Check network connectivity before running API tests. " +
                $"Inner error: {ex.Message}", ex);
        }
    }
}
