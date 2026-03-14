using AutomationExercise.Configuration;
using AutomationExercise.Helpers.Browser;
using Microsoft.Playwright;

namespace AutomationExercise.Helpers.Api;

/// <summary>
/// Provides authenticated IBrowserContext instances without going through the
/// UI login flow inside a test class.
///
/// WHY this does not violate the "API state injection" rule:
///   This helper is infrastructure, not the system under test.
///   It performs a rapid programmatic login (invisible to the test), saves the
///   resulting browser session, and returns a fresh context that already has
///   valid cookies. The login UI is never exercised as part of a test assertion.
///
/// Selectors used here are marked [ASSUMED] and MUST be verified during
/// Step 0 site inspection before any test that calls this helper runs.
/// BUGS.md entry: [MAINT] AUTH-001 – verify login selectors in Step 0.
/// </summary>
public static class AuthHelper
{
    // [ASSUMED] – selector verification required during Step 0 inspection.
    // Priority: data-qa attribute (highest priority per architecture rules).
    private const string EmailSelector    = "[data-qa='login-email']";
    private const string PasswordSelector = "[data-qa='login-password']";
    private const string LoginBtnSelector = "[data-qa='login-button']";

    /// <summary>
    /// Creates a browser context that is pre-authenticated with <paramref name="email"/> /
    /// <paramref name="password"/>.
    ///
    /// Steps:
    ///   1. Create a temporary isolated browser context.
    ///   2. Navigate to /login and fill credentials programmatically.
    ///   3. Wait for successful navigation (away from /login).
    ///   4. Save session state (cookies + localStorage) to a temp file.
    ///   5. Close the temporary context.
    ///   6. Create and return a new context loaded from the saved session.
    ///
    /// The returned context has default timeouts applied from <paramref name="testSettings"/>.
    /// The caller is responsible for closing the context in [TearDown].
    /// </summary>
    public static async Task<IBrowserContext> CreateAuthenticatedContextAsync(
        IBrowser         browser,
        BrowserSettings  browserSettings,
        TestSuiteSettings testSettings,
        string           email,
        string           password)
    {
        ArgumentNullException.ThrowIfNull(browser);
        ArgumentNullException.ThrowIfNull(browserSettings);
        ArgumentNullException.ThrowIfNull(testSettings);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(password);

        var storageStatePath = Path.Combine(
            Path.GetTempPath(),
            $"auth_state_{Guid.NewGuid():N}.json");

        // Step 1: Temporary context – used only for login, then discarded
        var tempContext = await browser.NewContextAsync(new BrowserNewContextOptions
        {
            ViewportSize = new ViewportSize
            {
                Width  = browserSettings.Viewport.Width,
                Height = browserSettings.Viewport.Height
            }
        });

        try
        {
            var tempPage = await tempContext.NewPageAsync();
            tempContext.SetDefaultTimeout(testSettings.DefaultTimeoutMs);
            tempContext.SetDefaultNavigationTimeout(testSettings.NavigationTimeoutMs);

            // Step 2: Navigate and fill credentials
            // [ASSUMED] URL path verified; selectors must be confirmed in Step 0
            await tempPage.GotoAsync(
                $"{testSettings.BaseUrl}/login",
                new PageGotoOptions
                {
                    WaitUntil = WaitUntilState.NetworkIdle,
                    Timeout   = testSettings.NavigationTimeoutMs
                });

            await tempPage.Locator(EmailSelector)
                .FillAsync(email, new LocatorFillOptions
                {
                    Timeout = testSettings.DefaultTimeoutMs
                });

            await tempPage.Locator(PasswordSelector)
                .FillAsync(password, new LocatorFillOptions
                {
                    Timeout = testSettings.DefaultTimeoutMs
                });

            await tempPage.Locator(LoginBtnSelector)
                .ClickAsync(new LocatorClickOptions
                {
                    Timeout = testSettings.DefaultTimeoutMs
                });

            // Step 3: Wait until login completes (URL changes away from /login)
            await tempPage.WaitForURLAsync(
                url => !url.Contains("/login", StringComparison.OrdinalIgnoreCase),
                new PageWaitForURLOptions { Timeout = testSettings.NavigationTimeoutMs });

            await tempPage.WaitForLoadStateAsync(
                LoadState.NetworkIdle,
                new PageWaitForLoadStateOptions { Timeout = testSettings.NavigationTimeoutMs });

            // Step 4: Persist session state
            await tempContext.StorageStateAsync(new BrowserContextStorageStateOptions
            {
                Path = storageStatePath
            });
        }
        finally
        {
            // Step 5: Always close the temp context regardless of success or failure
            await tempContext.CloseAsync();
        }

        // Step 6: Create authenticated context from saved session
        var authContext = await ContextFactory.CreateWithStorageAsync(
            browser, browserSettings, storageStatePath);

        authContext.SetDefaultTimeout(testSettings.DefaultTimeoutMs);
        authContext.SetDefaultNavigationTimeout(testSettings.NavigationTimeoutMs);

        // Clean up the temp file – Playwright has already read it into memory
        try { File.Delete(storageStatePath); }
        catch { /* non-critical – OS will clean up temp files eventually */ }

        return authContext;
    }
}
