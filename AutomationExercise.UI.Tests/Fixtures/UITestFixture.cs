using NUnit.Framework;

// ── Assembly-level parallelism configuration ──────────────────────────────────
// ParallelScope.Fixtures = each test CLASS runs in its own thread.
// Individual test methods within one class run sequentially (they share one IBrowserContext).
// This matches the architecture: one IBrowserContext per test CLASS is safer than per-method
// because Playwright context creation has overhead. BaseTest creates one context per [SetUp].
[assembly: Parallelizable(ParallelScope.Fixtures)]
[assembly: LevelOfParallelism(2)]

namespace AutomationExercise.UI.Tests.Fixtures;

/// <summary>
/// Suite-level setup and teardown for all UI tests.
/// Runs once before any test in the assembly starts.
///
/// Responsibilities:
///   - Verify that Playwright browsers are installed (fail fast with a clear message).
///   - Log suite start/end times to aid CI diagnostics.
/// </summary>
[SetUpFixture]
public sealed class UITestFixture
{
    [OneTimeSetUp]
    public async Task SuiteSetUpAsync()
    {
        TestContext.WriteLine("[Suite] AutomationExercise UI Test Suite starting...");
        TestContext.WriteLine($"[Suite] Time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");

        // Verify Playwright browsers are installed.
        // If this fails in CI, the pipeline step 'playwright install chromium' was skipped.
        await VerifyPlaywrightInstallationAsync();
    }

    [OneTimeTearDown]
    public void SuiteTearDown()
    {
        TestContext.WriteLine($"[Suite] AutomationExercise UI Test Suite finished at {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Private helpers
    // ──────────────────────────────────────────────────────────────────────────

    private static async Task VerifyPlaywrightInstallationAsync()
    {
        try
        {
            using var playwright = await Microsoft.Playwright.Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(
                new Microsoft.Playwright.BrowserTypeLaunchOptions { Headless = true });
            await browser.CloseAsync();
            TestContext.WriteLine("[Suite] Playwright Chromium: OK");
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                "[Suite] Playwright Chromium is not installed. " +
                "Run 'playwright install chromium' before executing UI tests. " +
                $"Inner error: {ex.Message}", ex);
        }
    }
}
