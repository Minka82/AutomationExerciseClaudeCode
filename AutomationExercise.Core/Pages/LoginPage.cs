using AutomationExercise.Configuration;
using AutomationExercise.Constants;
using AutomationExercise.Helpers.Base;
using AutomationExercise.Helpers.Logging;
using Microsoft.Playwright;

namespace AutomationExercise.Pages;

/// <summary>
/// Page Object for the Login / Signup page (/login).
///
/// Two forms share this page:
///   - Left side: "Login to your account" (existing users)
///   - Right side: "New User Signup!" (registration step 1 – name + email only)
///
/// Architecture rules:
///   - NO assertions – assertions live in test classes only.
///   - All selectors use data-qa > ARIA > id > attribute priority. No CSS classes.
/// </summary>
public sealed class LoginPage : BasePage
{
    // ── Login form selectors ──────────────────────────────────────────────────
    // [ASSUMED] – verify all data-qa attributes in Step 0. See BUGS.md MAINT-001, MAINT-014.

    private const string LoginEmailInput    = "[data-qa='login-email']";
    private const string LoginPasswordInput = "[data-qa='login-password']";
    private const string LoginSubmitBtn     = "[data-qa='login-button']";

    // Login error message (shown for wrong credentials)
    // [VERIFIED 2026-12-03] – the site renders <p style="color: red;"> inside the form,
    // with no data-qa, id or ARIA label, so an attribute selector is the best available.
    private const string LoginErrorMsg      = "form[action='/login'] p[style*='color: red']";

    // ── Signup form selectors ─────────────────────────────────────────────────
    // [ASSUMED] – verify all data-qa attributes in Step 0. See BUGS.md MAINT-014.

    private const string SignupNameInput    = "[data-qa='signup-name']";
    private const string SignupEmailInput   = "[data-qa='signup-email']";
    private const string SignupSubmitBtn    = "[data-qa='signup-button']";

    // Signup error message (shown for duplicate email)
    // [VERIFIED 2026-12-03] – same markup as the login error: <p style="color: red;"> in the form.
    private const string SignupErrorMsg     = "form[action='/signup'] p[style*='color: red']";

    // ── Constructor ───────────────────────────────────────────────────────────

    public LoginPage(IPage page, TestSuiteSettings settings) : base(page, settings) { }

    // ── Navigation ────────────────────────────────────────────────────────────

    /// <summary>Navigates directly to the login/signup page.</summary>
    public async Task GoToAsync()
    {
        TestLogger.Step("Navigate to Login/Signup page");
        await NavigateToAsync(TestConstants.Urls.Login);
    }

    // ── Login flow ────────────────────────────────────────────────────────────

    /// <summary>
    /// Fills in the login form and submits it.
    /// Does NOT assert success – callers must verify the outcome.
    /// </summary>
    public async Task LoginAsync(string email, string password)
    {
        TestLogger.Step($"Login with email: {email}");

        TestLogger.Action(LoginEmailInput, "fill", email);
        await FillAsync(LoginEmailInput, email);

        TestLogger.Action(LoginPasswordInput, "fill", "***");
        await FillAsync(LoginPasswordInput, password);

        TestLogger.Action(LoginSubmitBtn, "click", null);
        await ScrollAndClickAsync(LoginSubmitBtn);
    }

    /// <summary>
    /// Returns the error message text shown after a failed login attempt.
    /// Returns empty string if no error is visible.
    /// </summary>
    public async Task<string> GetLoginErrorAsync()
    {
        if (!await IsVisibleAsync(LoginErrorMsg)) return string.Empty;
        return await GetTextAsync(LoginErrorMsg);
    }

    // ── Signup (step 1) flow ──────────────────────────────────────────────────

    /// <summary>
    /// Fills the "New User Signup!" form (step 1: name + email) and submits.
    /// On success, the browser navigates to the full registration form (/signup).
    /// Does NOT assert success – callers must verify the outcome.
    /// </summary>
    public async Task StartSignupAsync(string name, string email)
    {
        TestLogger.Step($"Start signup for: {name} / {email}");

        TestLogger.Action(SignupNameInput, "fill", name);
        await FillAsync(SignupNameInput, name);

        TestLogger.Action(SignupEmailInput, "fill", email);
        await FillAsync(SignupEmailInput, email);

        TestLogger.Action(SignupSubmitBtn, "click", null);
        await ScrollAndClickAsync(SignupSubmitBtn);
    }

    /// <summary>
    /// Returns the error message text shown after submitting a duplicate email
    /// on the signup form. Returns empty string if no error is visible.
    /// </summary>
    public async Task<string> GetSignupErrorAsync()
    {
        if (!await IsVisibleAsync(SignupErrorMsg)) return string.Empty;
        return await GetTextAsync(SignupErrorMsg);
    }
}
