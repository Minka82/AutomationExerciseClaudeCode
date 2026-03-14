using AutomationExercise.Configuration;
using Microsoft.Playwright;

namespace AutomationExercise.Helpers.Browser;

/// <summary>
/// Creates IBrowser instances from BrowserSettings.
/// Centralises all launch options so BaseTest and AuthHelper use identical configuration.
///
/// Design: static factory – no singleton, no pooling.
/// Each test creates and disposes its own IBrowser to guarantee full isolation.
/// </summary>
public static class BrowserFactory
{
    /// <summary>
    /// Launches a browser according to <paramref name="settings"/>.
    /// Supports chromium (default), firefox, and webkit via the Channel property.
    /// </summary>
    public static async Task<IBrowser> CreateAsync(IPlaywright playwright, BrowserSettings settings)
    {
        ArgumentNullException.ThrowIfNull(playwright);
        ArgumentNullException.ThrowIfNull(settings);

        var launchOptions = BuildLaunchOptions(settings);

        return settings.Channel.ToLowerInvariant() switch
        {
            "firefox" => await playwright.Firefox.LaunchAsync(launchOptions),
            "webkit"  => await playwright.Webkit.LaunchAsync(launchOptions),
            _         => await playwright.Chromium.LaunchAsync(launchOptions)  // "chromium" or unrecognised
        };
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Private helpers
    // ──────────────────────────────────────────────────────────────────────────

    private static BrowserTypeLaunchOptions BuildLaunchOptions(BrowserSettings settings)
    {
        return new BrowserTypeLaunchOptions
        {
            Headless = settings.Headless,
            // SlowMo is Playwright's float? (milliseconds between actions).
            // A value of 0 means no delay, so we pass null to avoid Playwright
            // allocating a sleep on every action.
            SlowMo = settings.SlowMo > 0 ? (float?)settings.SlowMo : null
        };
    }
}
