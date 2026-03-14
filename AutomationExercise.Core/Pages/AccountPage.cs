using AutomationExercise.Configuration;
using AutomationExercise.Constants;
using AutomationExercise.Helpers.Base;
using AutomationExercise.Helpers.Logging;
using Microsoft.Playwright;

namespace AutomationExercise.Pages;

/// <summary>
/// Page Object for the Account pages.
///
/// Covers three related pages that share the same namespace in this Page Object:
///   - /account   – post-login landing, shows "LOGGED IN AS {name}"
///   - /delete_account – shown after account deletion
///   - /logout    – (action URL, no dedicated page)
///
/// Architecture rules:
///   - NO assertions – assertions live in test classes only.
///   - All selectors use data-qa > ARIA > id > attribute priority. No CSS classes.
/// </summary>
public sealed class AccountPage : BasePage
{
    // ── Selectors ─────────────────────────────────────────────────────────────
    // [ASSUMED] – verify all selectors in Step 0. See BUGS.md MAINT-014.

    // "Logged in as <username>" heading on the account page
    private const string LoggedInAsHeading    = "[data-qa='logged-in-as']";

    // "ACCOUNT DELETED!" heading on /delete_account
    private const string AccountDeletedHeading = "[data-qa='account-deleted']";

    // Continue button on /delete_account page
    private const string ContinueBtn          = "[data-qa='continue-button']";

    // Logout link in the top navigation
    private const string LogoutLink           = "a[href='/logout']";

    // Delete account link – typically in the nav or account section
    private const string DeleteAccountLink    = "a[href='/delete_account']";

    // ── Constructor ───────────────────────────────────────────────────────────

    public AccountPage(IPage page, TestSuiteSettings settings) : base(page, settings) { }

    // ── Navigation ────────────────────────────────────────────────────────────

    /// <summary>Navigates directly to the account page.</summary>
    public async Task GoToAsync()
    {
        TestLogger.Step("Navigate to Account page");
        await NavigateToAsync(TestConstants.Urls.Account);
    }

    // ── State reads ───────────────────────────────────────────────────────────

    /// <summary>
    /// Returns the text of the "Logged in as" heading.
    /// Returns empty string if the heading is not visible.
    /// </summary>
    public async Task<string> GetLoggedInAsTextAsync()
    {
        if (!await IsVisibleAsync(LoggedInAsHeading)) return string.Empty;
        return await GetTextAsync(LoggedInAsHeading);
    }

    /// <summary>
    /// Returns the "ACCOUNT DELETED!" heading text.
    /// Returns empty string if not visible (account was not deleted).
    /// </summary>
    public async Task<string> GetAccountDeletedMessageAsync()
    {
        if (!await IsVisibleAsync(AccountDeletedHeading)) return string.Empty;
        return await GetTextAsync(AccountDeletedHeading);
    }

    // ── Actions ───────────────────────────────────────────────────────────────

    /// <summary>
    /// Clicks the Logout link in the top navigation.
    /// Navigates to the login page.
    /// </summary>
    public async Task LogoutAsync()
    {
        TestLogger.Step("Logout");
        await ScrollAndClickAsync(LogoutLink);
        await WaitForLoadAsync();
    }

    /// <summary>
    /// Clicks the Delete Account link.
    /// Navigates to /delete_account and shows the "ACCOUNT DELETED!" message.
    /// </summary>
    public async Task DeleteAccountAsync()
    {
        TestLogger.Step("Delete account via UI link");
        await ScrollAndClickAsync(DeleteAccountLink);
        await WaitForLoadAsync();
    }

    /// <summary>
    /// Clicks the Continue button on the "ACCOUNT DELETED!" page.
    /// Navigates back to the home page.
    /// </summary>
    public async Task ClickContinueAfterDeletionAsync()
    {
        TestLogger.Action(ContinueBtn, "click", null);
        await ScrollAndClickAsync(ContinueBtn);
        await WaitForLoadAsync();
    }
}
