using Microsoft.Playwright;

namespace AutomationExercise.Helpers.Browser;

/// <summary>
/// Extension methods on ILocator and IPage that enforce the interaction rules from the architecture:
///   1. Never interact with an element without first waiting for it to be visible.
///   2. Thread.Sleep is FORBIDDEN – only Playwright built-in waits are used here.
///   3. All timeouts are explicit float? parameters (Playwright's native unit is ms as float).
///      Pass null to inherit the context default timeout set in BaseTest.SetUpAsync().
///
/// Usage in Page Objects:
///   await Page.Locator("[data-qa='login-button']").WaitAndClickAsync();
///   await Page.Locator("[data-qa='login-email']").FillSafeAsync("user@test.com");
/// </summary>
public static class PlaywrightExtensions
{
    // ──────────────────────────────────────────────────────────────────────────
    // ILocator extensions
    // ──────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Waits for the element to be visible, then clicks it.
    /// Preferred over raw ClickAsync() because it surfaces a meaningful timeout message.
    /// </summary>
    public static async Task WaitAndClickAsync(this ILocator locator, float? timeoutMs = null)
    {
        await locator.WaitForAsync(new LocatorWaitForOptions
        {
            State   = WaitForSelectorState.Visible,
            Timeout = timeoutMs
        });
        await locator.ClickAsync(new LocatorClickOptions { Timeout = timeoutMs });
    }

    /// <summary>
    /// Waits for the element to be visible, clears its current value, then fills it.
    /// Clear-before-fill prevents stale text from previous test runs bleeding into the input.
    /// </summary>
    public static async Task FillSafeAsync(this ILocator locator, string value, float? timeoutMs = null)
    {
        await locator.WaitForAsync(new LocatorWaitForOptions
        {
            State   = WaitForSelectorState.Visible,
            Timeout = timeoutMs
        });
        await locator.ClearAsync(new LocatorClearOptions { Timeout = timeoutMs });
        await locator.FillAsync(value, new LocatorFillOptions { Timeout = timeoutMs });
    }

    /// <summary>
    /// Types text character-by-character with a configurable delay between keystrokes.
    /// Use for inputs that have JS event listeners which do not fire on programmatic fill
    /// (e.g. autocomplete widgets, masked inputs).
    /// </summary>
    public static async Task TypeSlowlyAsync(this ILocator locator, string text, int delayMs = 50)
    {
        await locator.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible
        });
        await locator.PressSequentiallyAsync(text, new LocatorPressSequentiallyOptions
        {
            Delay = delayMs
        });
    }

    /// <summary>
    /// Scrolls the element into the visible viewport, then clicks it.
    /// Required for lazy-loaded product cards and footer elements that are off-screen.
    /// </summary>
    public static async Task ScrollAndClickAsync(this ILocator locator, float? timeoutMs = null)
    {
        await locator.WaitForAsync(new LocatorWaitForOptions
        {
            State   = WaitForSelectorState.Visible,
            Timeout = timeoutMs
        });
        await locator.ScrollIntoViewIfNeededAsync(new LocatorScrollIntoViewIfNeededOptions
        {
            Timeout = timeoutMs
        });
        await locator.ClickAsync(new LocatorClickOptions { Timeout = timeoutMs });
    }

    /// <summary>
    /// Returns true if the element becomes visible within <paramref name="timeoutMs"/>.
    /// Returns false on timeout – does NOT throw.
    /// Safe to use in conditional checks inside Page Objects.
    /// </summary>
    public static async Task<bool> IsVisibleWithinAsync(this ILocator locator, int timeoutMs = 3_000)
    {
        try
        {
            await locator.WaitForAsync(new LocatorWaitForOptions
            {
                State   = WaitForSelectorState.Visible,
                Timeout = timeoutMs
            });
            return true;
        }
        catch (TimeoutException)
        {
            return false;
        }
    }

    /// <summary>
    /// Waits for the element to disappear (hidden or detached).
    /// Use after dismissing a modal or completing an async operation.
    /// </summary>
    public static async Task WaitUntilHiddenAsync(this ILocator locator, float? timeoutMs = null)
    {
        await locator.WaitForAsync(new LocatorWaitForOptions
        {
            State   = WaitForSelectorState.Hidden,
            Timeout = timeoutMs
        });
    }

    /// <summary>
    /// Returns trimmed inner text of the element after waiting for visibility.
    /// </summary>
    public static async Task<string> GetVisibleTextAsync(this ILocator locator, float? timeoutMs = null)
    {
        await locator.WaitForAsync(new LocatorWaitForOptions
        {
            State   = WaitForSelectorState.Visible,
            Timeout = timeoutMs
        });
        return (await locator.InnerTextAsync()).Trim();
    }

    // ──────────────────────────────────────────────────────────────────────────
    // IPage extensions
    // ──────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Waits for the page to reach NetworkIdle load state.
    /// Call after every navigation or action that triggers a network request.
    /// </summary>
    public static async Task WaitForNetworkIdleAsync(this IPage page, float? timeoutMs = null)
    {
        await page.WaitForLoadStateAsync(
            LoadState.NetworkIdle,
            new PageWaitForLoadStateOptions { Timeout = timeoutMs });
    }

    /// <summary>
    /// Waits until the page URL contains <paramref name="urlFragment"/> (case-insensitive).
    /// This is synchronization, not an assertion – assertions stay in test classes.
    /// </summary>
    public static async Task WaitForUrlToContainAsync(this IPage page, string urlFragment, float? timeoutMs = null)
    {
        await page.WaitForURLAsync(
            url => url.Contains(urlFragment, StringComparison.OrdinalIgnoreCase),
            new PageWaitForURLOptions { Timeout = timeoutMs });
    }

    /// <summary>
    /// Scrolls to the bottom of the page.
    /// Triggers lazy-loaded content on product listing pages.
    /// </summary>
    public static async Task ScrollToBottomAsync(this IPage page)
    {
        await page.EvaluateAsync("window.scrollTo(0, document.body.scrollHeight)");
        // Brief NetworkIdle wait to let lazy-load requests complete after scroll
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle,
            new PageWaitForLoadStateOptions { Timeout = 5_000 });
    }

    /// <summary>
    /// Scrolls to the top of the page.
    /// </summary>
    public static Task ScrollToTopAsync(this IPage page)
        => page.EvaluateAsync("window.scrollTo(0, 0)");
}
