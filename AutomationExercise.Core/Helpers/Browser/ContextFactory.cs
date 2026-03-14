using AutomationExercise.Configuration;
using Microsoft.Playwright;

namespace AutomationExercise.Helpers.Browser;

/// <summary>
/// Creates IBrowserContext instances with consistent options from BrowserSettings.
///
/// Two variants:
///   CreateAsync         – clean incognito context (no cookies, no localStorage).
///   CreateWithStorageAsync – context pre-loaded with a saved session state (for API state injection).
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
    public static Task<IBrowserContext> CreateAsync(IBrowser browser, BrowserSettings settings)
        => browser.NewContextAsync(BuildOptions(settings, storageStatePath: null));

    /// <summary>
    /// Creates a browser context pre-loaded with a previously saved storage state.
    /// Use in AuthHelper to inject an authenticated session without going through the UI login flow.
    /// </summary>
    /// <param name="storageStatePath">
    /// Absolute path to the JSON file produced by IBrowserContext.StorageStateAsync().
    /// The file is read once during context creation; it can safely be deleted afterwards.
    /// </param>
    public static Task<IBrowserContext> CreateWithStorageAsync(
        IBrowser browser,
        BrowserSettings settings,
        string storageStatePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(storageStatePath);
        if (!File.Exists(storageStatePath))
            throw new FileNotFoundException(
                $"Storage state file not found: {storageStatePath}. " +
                "Ensure AuthHelper.CreateAuthenticatedContextAsync() completed successfully.");

        return browser.NewContextAsync(BuildOptions(settings, storageStatePath));
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Private helpers
    // ──────────────────────────────────────────────────────────────────────────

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
