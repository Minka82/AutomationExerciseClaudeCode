using AutomationExercise.Configuration;
using AutomationExercise.Constants;
using Microsoft.Playwright;

namespace AutomationExercise.Helpers.Browser;

/// <summary>
/// Creates IBrowserContext instances with consistent options from BrowserSettings.
///
/// Two variants:
///   CreateAsync         – clean incognito context (no cookies, no localStorage).
///   CreateWithStorageAsync – context pre-loaded with a saved session state (for API state injection).
///
/// Every context blocks Google's cookie consent dialog (see BlockConsentDialogAsync),
/// so always create test contexts here – never with browser.NewContextAsync directly.
///
/// After creation the caller is responsible for setting default timeouts via
/// context.SetDefaultTimeout() and context.SetDefaultNavigationTimeout().
/// </summary>
public static class ContextFactory
{
    /// <summary>
    /// Creates a clean, isolated browser context.
    /// Use for every UI test that starts without a pre-existing session.
    /// </summary>
    public static async Task<IBrowserContext> CreateAsync(IBrowser browser, BrowserSettings settings)
    {
        var context = await browser.NewContextAsync(BuildOptions(settings, storageStatePath: null));
        await BlockConsentDialogAsync(context);
        return context;
    }

    /// <summary>
    /// Creates a browser context pre-loaded with a previously saved storage state.
    /// Use in AuthHelper to inject an authenticated session without going through the UI login flow.
    /// </summary>
    /// <param name="storageStatePath">
    /// Absolute path to the JSON file produced by IBrowserContext.StorageStateAsync().
    /// The file is read once during context creation; it can safely be deleted afterwards.
    /// </param>
    public static async Task<IBrowserContext> CreateWithStorageAsync(
        IBrowser browser,
        BrowserSettings settings,
        string storageStatePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(storageStatePath);
        if (!File.Exists(storageStatePath))
            throw new FileNotFoundException(
                $"Storage state file not found: {storageStatePath}. " +
                "Ensure AuthHelper.CreateAuthenticatedContextAsync() completed successfully.");

        var context = await browser.NewContextAsync(BuildOptions(settings, storageStatePath));
        await BlockConsentDialogAsync(context);
        return context;
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Private helpers
    // ──────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Blocks Google's cookie consent dialog. For EU visitors adsbygoogle.js loads it from
    /// <see cref="TestConstants.Urls.ConsentDialogHost"/>; it covers the page and every click
    /// times out (BUGS.md MAINT-037). It has no "reject" button on its first screen, so
    /// blocking it is more reliable than closing it. The dialog is a third-party script,
    /// not part of the site under test.
    /// </summary>
    private static Task BlockConsentDialogAsync(IBrowserContext context)
        => context.RouteAsync(
            url => new Uri(url).Host.Equals(TestConstants.Urls.ConsentDialogHost, StringComparison.OrdinalIgnoreCase),
            route => route.AbortAsync());

    private static BrowserNewContextOptions BuildOptions(BrowserSettings settings, string? storageStatePath)
    {
        return new BrowserNewContextOptions
        {
            ViewportSize = new ViewportSize
            {
                Width  = settings.Viewport.Width,
                Height = settings.Viewport.Height
            },
            // null means no pre-loaded state (clean context).
            // Non-null means Playwright restores cookies + localStorage from the file.
            StorageStatePath = storageStatePath,

            // Ignore HTTPS errors so tests run against sites with self-signed certs (e.g. staging).
            IgnoreHTTPSErrors = false
        };
    }
}
