using AutomationExercise.Configuration;
using AutomationExercise.Constants;
using AutomationExercise.Helpers.Base;
using AutomationExercise.Helpers.Logging;
using Microsoft.Playwright;

namespace AutomationExercise.Pages;

/// <summary>
/// Page Object for the Home page (/).
///
/// Responsibilities:
///   - Navigation to other sections via top nav bar
///   - Newsletter subscription
///   - Scroll to/from footer
///
/// Architecture rules:
///   - NO assertions – assertions live in test classes only.
///   - All selectors use data-qa > ARIA > id > attribute priority. No CSS classes.
/// </summary>
public sealed class HomePage : BasePage
{
    // ── Selectors ────────────────────────────────────────────────────────────────
    // [ASSUMED] – verify all selectors in Step 0. See BUGS.md MAINT-014.

    // Top navigation links – identified by ARIA label or href attribute
    private const string NavHomeLink       = "a[href='/']";
    private const string NavProductsLink   = "a[href='/products']";
    private const string NavCartLink       = "a[href='/view_cart']";
    private const string NavLoginLink      = "a[href='/login']";
    private const string NavContactUsLink  = "a[href='/contact_us']";
    private const string NavLoggedInUser   = "a[href='/logout']";

    // Logged-in indicator – "Logged in as <username>"
    // [ASSUMED] – full text varies; uses partial text match in IsLoggedInAsync()
    private const string LoggedInBanner    = "li:has(a[href='/logout'])";

    // Newsletter subscription (footer)
    // [ASSUMED] – verify id attributes in Step 0
    private const string NewsletterEmailInput  = "#susbscribe_email";
    private const string NewsletterSubmitBtn   = "#subscribe";

    // Newsletter success message
    // [ASSUMED]
    private const string NewsletterSuccessMsg  = "[data-qa='success-subscribe']";

    // Scroll-to-top arrow
    // [ASSUMED] – id verified as common Bootstrap scroll-up plugin pattern
    private const string ScrollToTopBtn       = "#scrollUp";

    // ── Constructor ──────────────────────────────────────────────────────────────

    public HomePage(IPage page, TestSuiteSettings settings) : base(page, settings) { }

    // ── Navigation helpers ───────────────────────────────────────────────────────

    /// <summary>Navigates to the home page.</summary>
    public async Task GoToAsync()
    {
        TestLogger.Step("Navigate to Home page");
        await NavigateToAsync(TestConstants.Urls.Home);
    }

    /// <summary>Clicks the Products link in the top navigation.</summary>
    public async Task GoToProductsAsync()
    {
        TestLogger.Action("Nav", "click", "Products");
        await ScrollAndClickAsync(NavProductsLink);
    }

    /// <summary>Clicks the Cart link in the top navigation.</summary>
    public async Task GoToCartAsync()
    {
        TestLogger.Action("Nav", "click", "Cart");
        await ScrollAndClickAsync(NavCartLink);
    }

    /// <summary>Clicks the Signup/Login link in the top navigation.</summary>
    public async Task GoToLoginAsync()
    {
        TestLogger.Action("Nav", "click", "Login/Signup");
        await ScrollAndClickAsync(NavLoginLink);
    }

    /// <summary>Clicks the Contact Us link in the top navigation.</summary>
    public async Task GoToContactUsAsync()
    {
        TestLogger.Action("Nav", "click", "Contact Us");
        await ScrollAndClickAsync(NavContactUsLink);
    }

    // ── State checks ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Returns true if the "Logged in as" banner is visible in the navigation.
    /// Does NOT assert – callers decide whether to assert.
    /// </summary>
    public async Task<bool> IsLoggedInAsync()
        => await IsVisibleAsync(LoggedInBanner);

    /// <summary>
    /// Returns the logged-in username shown in the nav bar (e.g. "John Doe").
    /// Returns empty string if not logged in.
    /// </summary>
    public async Task<string> GetLoggedInUsernameAsync()
    {
        if (!await IsLoggedInAsync()) return string.Empty;

        var bannerText = await GetTextAsync(LoggedInBanner);
        // Banner text is "Logged in as <username>" – extract the name part
        const string prefix = "Logged in as ";
        var idx = bannerText.IndexOf(prefix, StringComparison.OrdinalIgnoreCase);
        return idx >= 0 ? bannerText[(idx + prefix.Length)..].Trim() : string.Empty;
    }

    // ── Newsletter ───────────────────────────────────────────────────────────────

    /// <summary>
    /// Scrolls to the footer and subscribes to the newsletter.
    /// Returns the success message text.
    /// </summary>
    public async Task<string> SubscribeToNewsletterAsync(string email)
    {
        TestLogger.Step($"Subscribe to newsletter with email: {email}");
        await Page.EvaluateAsync("window.scrollTo(0, document.body.scrollHeight)");
        await FillAsync(NewsletterEmailInput, email);
        await ScrollAndClickAsync(NewsletterSubmitBtn);
        return await GetTextAsync(NewsletterSuccessMsg);
    }

    // ── Scroll ───────────────────────────────────────────────────────────────────

    /// <summary>Scrolls the page to the top using the scroll-up arrow button.</summary>
    public async Task ScrollToTopAsync()
    {
        TestLogger.Action("ScrollUp button", "click", null);
        await ScrollAndClickAsync(ScrollToTopBtn);
        await WaitForLoadAsync();
    }
}
