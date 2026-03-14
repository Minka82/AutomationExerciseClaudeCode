using AutomationExercise.Configuration;
using Microsoft.Playwright;

namespace AutomationExercise.Helpers.Base;

/// <summary>
/// Base class for all Page Objects.
/// Owns the IPage reference and provides navigation, wait, and overlay helpers.
///
/// Architecture rules enforced here:
///   - NO assertions (FluentAssertions / NUnit Assert) – those live in test classes only.
///   - WaitForUrlContainsAsync is a synchronization mechanism, not an assertion.
///   - All element interactions go through WaitAndLocate() to prevent acting on stale/invisible elements.
/// </summary>
public abstract class BasePage
{
    protected readonly IPage Page;
    protected readonly TestSuiteSettings Settings;

    /// <summary>
    /// Known overlay/modal selectors on automationexercise.com.
    /// Populated during Step 0 site inspection.
    /// Add new selectors here as they are discovered – never hardcode them in tests.
    /// </summary>
    // [ASSUMED] – verify selectors during Step 0. See BUGS.md MAINT-014.
    // CSS class selectors are FORBIDDEN per architecture rules.
    // All selectors below use id, attribute, or ARIA strategies only.
    private static readonly string[] KnownOverlaySelectors =
    [
        // Subscription / newsletter modal – identified by its id
        "#subscribe",
        // Cookie consent banner
        "[aria-label='cookie consent']",
        // Ad iframes injected by the site – matched by id prefix attribute
        "div[id^='aswift_']"
        // NOTE: "ins.adsbygoogle" was removed – CSS class selectors are FORBIDDEN.
        // If ad overlays become a problem, identify their id or data attribute in Step 0.
    ];

    protected BasePage(IPage page, TestSuiteSettings settings)
    {
        Page     = page     ?? throw new ArgumentNullException(nameof(page));
        Settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    // -------------------------------------------------------------------------
    // Navigation
    // -------------------------------------------------------------------------

    /// <summary>
    /// Navigates to <paramref name="url"/> and waits for NetworkIdle.
    /// Always call this instead of Page.GotoAsync directly.
    /// Relative URLs (starting with "/") are resolved against <see cref="TestSuiteSettings.BaseUrl"/>.
    /// </summary>
    public virtual async Task NavigateToAsync(string url)
    {
        // Resolve relative paths against the configured base URL so callers can
        // pass TestConstants.Urls constants (e.g. "/login") without knowing the host.
        var fullUrl = url.StartsWith('/')
            ? $"{Settings.BaseUrl.TrimEnd('/')}{url}"
            : url;

        await Page.GotoAsync(fullUrl, new PageGotoOptions
        {
            WaitUntil = WaitUntilState.NetworkIdle,
            Timeout   = Settings.NavigationTimeoutMs
        });

        await HandleKnownOverlaysAsync();
    }

    /// <summary>
    /// Waits until the current URL contains <paramref name="urlFragment"/>.
    /// This is a synchronization mechanism – not an assertion.
    /// </summary>
    public async Task WaitForUrlContainsAsync(string urlFragment)
    {
        await Page.WaitForURLAsync(
            url => url.Contains(urlFragment, StringComparison.OrdinalIgnoreCase),
            new PageWaitForURLOptions { Timeout = Settings.NavigationTimeoutMs }
        );
    }

    // -------------------------------------------------------------------------
    // Load state
    // -------------------------------------------------------------------------

    /// <summary>
    /// Waits for the page to reach NetworkIdle state.
    /// Call after every navigation or action that triggers a page reload.
    /// </summary>
    public async Task WaitForLoadAsync()
    {
        await Page.WaitForLoadStateAsync(
            LoadState.NetworkIdle,
            new PageWaitForLoadStateOptions { Timeout = Settings.NavigationTimeoutMs }
        );
    }

    // -------------------------------------------------------------------------
    // Safe element interactions
    // -------------------------------------------------------------------------

    /// <summary>
    /// Returns a locator only after the element is visible.
    /// Use this before every click/fill to prevent acting on hidden or stale elements.
    /// </summary>
    protected async Task<ILocator> WaitAndLocateAsync(string selector, int? timeoutMs = null)
    {
        var locator = Page.Locator(selector);
        await locator.WaitForAsync(new LocatorWaitForOptions
        {
            State   = WaitForSelectorState.Visible,
            Timeout = timeoutMs ?? Settings.DefaultTimeoutMs
        });
        return locator;
    }

    /// <summary>
    /// Scrolls an element into view and clicks it.
    /// Waits for visibility before clicking.
    /// </summary>
    protected async Task ScrollAndClickAsync(string selector, int? timeoutMs = null)
    {
        var locator = await WaitAndLocateAsync(selector, timeoutMs);
        await locator.ScrollIntoViewIfNeededAsync();
        await locator.ClickAsync();
    }

    /// <summary>
    /// Clears a text input and types the given value.
    /// Waits for visibility before filling.
    /// </summary>
    protected async Task FillAsync(string selector, string value, int? timeoutMs = null)
    {
        var locator = await WaitAndLocateAsync(selector, timeoutMs);
        await locator.ClearAsync();
        await locator.FillAsync(value);
    }

    /// <summary>
    /// Returns the trimmed inner text of an element.
    /// Waits for visibility before reading.
    /// </summary>
    protected async Task<string> GetTextAsync(string selector, int? timeoutMs = null)
    {
        var locator = await WaitAndLocateAsync(selector, timeoutMs);
        return (await locator.InnerTextAsync()).Trim();
    }

    /// <summary>
    /// Returns true if the element is visible within the given timeout.
    /// Does NOT throw – safe to use in condition checks inside Page Objects.
    /// </summary>
    protected async Task<bool> IsVisibleAsync(string selector, int timeoutMs = 3000)
    {
        try
        {
            var locator = Page.Locator(selector);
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
    /// Returns the current page URL.
    /// </summary>
    public string GetCurrentUrl() => Page.Url;

    // -------------------------------------------------------------------------
    // Overlay handling
    // -------------------------------------------------------------------------

    /// <summary>
    /// Dismisses any visible overlay or modal from the known list.
    /// Called automatically after every NavigateToAsync.
    /// Add new overlay selectors to KnownOverlaySelectors above.
    /// </summary>
    public async Task HandleKnownOverlaysAsync()
    {
        foreach (var selector in KnownOverlaySelectors)
        {
            await DismissOverlayIfVisibleAsync(selector);
        }
    }

    /// <summary>
    /// Attempts to close a single overlay by clicking its close/dismiss button.
    /// Silently ignores the overlay if it is not present or not visible.
    /// </summary>
    private async Task DismissOverlayIfVisibleAsync(string containerSelector)
    {
        try
        {
            var container = Page.Locator(containerSelector);
            var isVisible = await container.IsVisibleAsync();
            if (!isVisible) return;

            // Close button strategies (priority order, no CSS class selectors):
            //   1. ARIA label – most semantic, Bootstrap 4/5 adds aria-label="Close"
            //   2. data-dismiss – Bootstrap 4 data attribute
            //   3. data-bs-dismiss – Bootstrap 5 data attribute
            // CSS class selectors (.close, button.close) are FORBIDDEN per architecture rules.
            // Exception note: ARIA and data-attribute selectors are used here because
            // close buttons on third-party overlays have no data-qa attributes.
            // See BUGS.md MAINT-014 for Step 0 verification tasks.
            var closePatterns = new[]
            {
                $"{containerSelector} button[aria-label='Close']",
                $"{containerSelector} button[aria-label='close']",
                $"{containerSelector} [data-dismiss='modal']",
                $"{containerSelector} [data-bs-dismiss='modal']"
            };

            foreach (var closeSelector in closePatterns)
            {
                var closeBtn = Page.Locator(closeSelector);
                if (await closeBtn.IsVisibleAsync())
                {
                    await closeBtn.ClickAsync();
                    return;
                }
            }

            // If no close button found, press Escape as a fallback
            await Page.Keyboard.PressAsync("Escape");
        }
        catch (Exception)
        {
            // Overlay handling must never break a test – swallow all exceptions here
        }
    }

    // -------------------------------------------------------------------------
    // Screenshot
    // -------------------------------------------------------------------------

    /// <summary>
    /// Takes a full-page screenshot and returns the file path.
    /// Called by BaseTest on TearDown failure.
    /// </summary>
    public async Task<string> TakeScreenshotAsync(string screenshotDirectory, string testName)
    {
        Directory.CreateDirectory(screenshotDirectory);

        var timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
        var safeTestName = string.Concat(testName.Split(Path.GetInvalidFileNameChars()));
        var filePath = Path.Combine(screenshotDirectory, $"{safeTestName}_{timestamp}.png");

        await Page.ScreenshotAsync(new PageScreenshotOptions
        {
            Path     = filePath,
            FullPage = true
        });

        return filePath;
    }
}
