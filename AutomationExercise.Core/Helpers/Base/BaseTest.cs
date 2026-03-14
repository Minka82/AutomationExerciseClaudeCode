using AutomationExercise.Configuration;
using AutomationExercise.Helpers.Api;
using AutomationExercise.Helpers.Browser;
using AutomationExercise.Helpers.Logging;
using Microsoft.Playwright;
using NUnit.Framework;

namespace AutomationExercise.Helpers.Base;

/// <summary>
/// Base class for ALL UI test classes.
///
/// Responsibilities:
///   – Browser + context lifecycle:  one IBrowserContext (incognito) per test.
///   – Screenshot on failure:         captured before the browser is closed.
///   – Account cleanup:               deletes any accounts registered via RegisterForCleanup().
///   – Step logging:                  wraps TestLogger for convenience.
///
/// Architecture rules enforced here:
///   – Thread.Sleep is FORBIDDEN – only Playwright built-in waits are used.
///   – No assertions (FluentAssertions / NUnit Assert) live in this class.
///   – Each test gets a fresh IBrowserContext – no shared cookies or state.
///   – Tests that create accounts MUST call RegisterForCleanup(email, password)
///     at the point of creation so TearDown can delete them even on failure.
/// </summary>
[TestFixture]
public abstract class BaseTest
{
    // ── Exposed to subclasses ─────────────────────────────────────────────────
    protected IPage           Page    { get; private set; } = null!;
    protected IBrowserContext Context { get; private set; } = null!;
    protected TestSettings    Config  { get; private set; } = null!;

    // ── Internal – not accessible from test classes ───────────────────────────
    private IPlaywright _playwright = null!;
    private IBrowser    _browser    = null!;

    // Tracks (email, password) pairs that must be deleted on TearDown.
    // Using a struct to keep email + password together avoids positional bugs.
    private readonly List<CleanupEntry> _accountsToCleanup = [];

    private readonly record struct CleanupEntry(string Email, string Password);

    // ──────────────────────────────────────────────────────────────────────────
    // NUnit lifecycle
    // ──────────────────────────────────────────────────────────────────────────

    [SetUp]
    public async Task SetUpAsync()
    {
        Config = TestSettings.Load();

        TestLogger.Info($"Starting test: {TestContext.CurrentContext.Test.FullName}");

        // Use BrowserFactory so all launch options come from BrowserSettings (appsettings.json)
        _playwright = await Playwright.CreateAsync();
        _browser    = await BrowserFactory.CreateAsync(_playwright, Config.Browser);

        // Use ContextFactory so all context options are consistent across tests
        Context = await ContextFactory.CreateAsync(_browser, Config.Browser);

        // Apply timeouts from TestSuiteSettings – never hardcode timeout values
        Context.SetDefaultTimeout(Config.Test.DefaultTimeoutMs);
        Context.SetDefaultNavigationTimeout(Config.Test.NavigationTimeoutMs);

        Page = await Context.NewPageAsync();

        // Allow subclasses to perform additional setup after the browser is ready
        await OnSetUpAsync();
    }

    [TearDown]
    public async Task TearDownAsync()
    {
        var testStatus = TestContext.CurrentContext.Result.Outcome.Status;

        // Capture screenshot BEFORE closing browser – page must still be open
        if (testStatus == NUnit.Framework.Interfaces.TestStatus.Failed
            && Config?.Test.ScreenshotOnFailure == true)
        {
            await CaptureFailureScreenshotAsync();
        }

        // Allow subclasses to clean up their own state before accounts are deleted
        await OnTearDownAsync();

        // Delete all registered test accounts via API (not UI)
        await CleanupAccountsAsync();

        // Dispose browser resources in reverse creation order
        await Context.CloseAsync();
        await _browser.CloseAsync();
        _playwright.Dispose();

        TestLogger.Info(
            $"Test finished: {TestContext.CurrentContext.Test.FullName} " +
            $"[{testStatus}]");
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Extension points for subclasses
    // ──────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Override to run code after the browser context is ready.
    /// Common use: navigate to the home page, dismiss initial overlays.
    /// </summary>
    protected virtual Task OnSetUpAsync() => Task.CompletedTask;

    /// <summary>
    /// Override to run code before accounts are deleted and browser is closed.
    /// </summary>
    protected virtual Task OnTearDownAsync() => Task.CompletedTask;

    // ──────────────────────────────────────────────────────────────────────────
    // Authenticated context injection
    // ──────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Replaces the current unauthenticated context with one pre-authenticated
    /// via Playwright storage state.  Call from <see cref="OnSetUpAsync"/> overrides
    /// when the test under-test requires an already-logged-in session.
    ///
    /// The old (unauthenticated) context is disposed before the new one is created.
    ///
    /// Usage in a test class:
    /// <code>
    ///   protected override async Task OnSetUpAsync()
    ///   {
    ///       await UseAuthenticatedContextAsync(_sharedUser.Email, _sharedUser.Password);
    ///   }
    /// </code>
    /// </summary>
    protected async Task UseAuthenticatedContextAsync(string email, string password)
    {
        // Dispose the unauthenticated context that BaseTest already created
        await Context.CloseAsync();

        // AuthHelper creates a brand-new context that carries the login storage state
        Context = await AuthHelper.CreateAuthenticatedContextAsync(
            _browser, Config.Browser, Config.Test, email, password);

        Context.SetDefaultTimeout(Config.Test.DefaultTimeoutMs);
        Context.SetDefaultNavigationTimeout(Config.Test.NavigationTimeoutMs);

        Page = await Context.NewPageAsync();
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Account cleanup registration
    // ──────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Registers an account for deletion in TearDown.
    /// Call this immediately after creating an account – before any assertions –
    /// so cleanup runs even when the test fails mid-way.
    /// </summary>
    protected void RegisterForCleanup(string email, string password)
    {
        if (!string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(password))
            _accountsToCleanup.Add(new CleanupEntry(email, password));
    }

    private async Task CleanupAccountsAsync()
    {
        if (_accountsToCleanup.Count == 0) return;

        using var cleanupClient = new HttpClient
        {
            BaseAddress = new Uri(Config.Api.BaseUrl),
            Timeout     = TimeSpan.FromSeconds(Config.Api.TimeoutSeconds)
        };

        var helper = new AccountApiHelper(cleanupClient);

        foreach (var entry in _accountsToCleanup)
        {
            try
            {
                TestLogger.Info($"[Cleanup] Deleting account: {entry.Email}");
                var result = await helper.DeleteAccountAsync(entry.Email, entry.Password);

                if (!result.IsSuccess)
                    TestLogger.Warning(
                        $"[Cleanup] Delete account returned non-success: {result}. " +
                        "Account may need manual cleanup.");
            }
            catch (Exception ex)
            {
                // Cleanup failure must NOT mask the original test result
                TestLogger.Warning($"[Cleanup] Exception deleting {entry.Email}: {ex.Message}");
            }
        }

        _accountsToCleanup.Clear();
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Screenshot on failure
    // ──────────────────────────────────────────────────────────────────────────

    private async Task CaptureFailureScreenshotAsync()
    {
        try
        {
            var testName     = TestContext.CurrentContext.Test.FullName;
            var safeTestName = string.Concat(testName.Split(Path.GetInvalidFileNameChars()));
            var timestamp    = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            var directory    = Config.Test.ScreenshotDirectory;
            var filePath     = Path.Combine(directory, $"FAIL_{safeTestName}_{timestamp}.png");

            Directory.CreateDirectory(directory);

            await Page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path     = filePath,
                FullPage = true
            });

            // Attach to NUnit output so it appears in Test Explorer and CI artifacts
            TestContext.AddTestAttachment(filePath, "Failure Screenshot");
            TestLogger.Info($"[Screenshot] Saved: {filePath}");
        }
        catch (Exception ex)
        {
            // Screenshot failure must never mask the original test failure
            TestLogger.Warning($"[Screenshot] Failed to capture: {ex.Message}");
        }
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Convenience logging delegate (so test classes do not need a using directive)
    // ──────────────────────────────────────────────────────────────────────────

    /// <summary>Writes a step description to NUnit output.</summary>
    protected static void LogStep(string description) => TestLogger.Step(description);
}
