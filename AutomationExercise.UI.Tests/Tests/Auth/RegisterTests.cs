using AutomationExercise.Attributes;
using AutomationExercise.Builders;
using AutomationExercise.Configuration;
using AutomationExercise.Constants;
using AutomationExercise.Helpers.Api;
using AutomationExercise.Helpers.Base;
using AutomationExercise.Models.Domain;
using AutomationExercise.Pages;
using FluentAssertions;
using NUnit.Framework;

namespace AutomationExercise.UI.Tests.Tests.Auth;

/// <summary>
/// Tests for the new-user registration flow (step 1 on /login → step 2 on /signup).
///
/// Pre-conditions:
///   - One shared existing user is created via the API in [OneTimeSetUp] to support
///     the duplicate-email negative test.  It is deleted in [OneTimeTearDown].
///   - Each positive test creates its own user via the UI; the account is registered
///     for API cleanup so it is deleted even if the test fails mid-way.
///
/// Architecture decisions:
///   - Shared user is created via API (AccountApiHelper) – never via the UI form.
///   - All assertions use FluentAssertions with a .Because() clause.
///   - Page Objects only – no direct Playwright calls in this class.
/// </summary>
[TestFixture]
public sealed class RegisterTests : BaseTest
{
    // ── Page objects ──────────────────────────────────────────────────────────

    private LoginPage    _loginPage    = null!;
    private RegisterPage _registerPage = null!;

    // ── Class-level shared state ──────────────────────────────────────────────
    // Created once for the fixture; used only in the duplicate-email test.

    private static User?             _existingUser;
    private static AccountApiHelper? _classApiHelper;
    private static HttpClient?       _classHttpClient;

    // ── NUnit lifecycle ───────────────────────────────────────────────────────

    [OneTimeSetUp]
    public async Task ClassSetUpAsync()
    {
        // Load config independently – BaseTest.Config is not yet available here.
        var config = TestSettings.Load();

        _classHttpClient = new HttpClient
        {
            BaseAddress = new Uri(config.Api.BaseUrl),
            Timeout     = TimeSpan.FromSeconds(config.Api.TimeoutSeconds)
        };
        _classApiHelper = new AccountApiHelper(_classHttpClient);

        // Create a real, persistent user to use in the duplicate-email test.
        _existingUser = new UserBuilder().Build();
        var response = await _classApiHelper.CreateAccountAsync(_existingUser.ToApiRequest());

        if (!response.IsSuccess)
            Assert.Ignore($"[OneTimeSetUp] Could not create shared user via API: {response}. Tests skipped.");
    }

    [OneTimeTearDown]
    public async Task ClassTearDownAsync()
    {
        if (_existingUser is not null && _classApiHelper is not null)
        {
            await _classApiHelper.DeleteAccountAsync(_existingUser.Email, _existingUser.Password);
        }
        _classHttpClient?.Dispose();
    }

    protected override Task OnSetUpAsync()
    {
        _loginPage    = new LoginPage(Page, Config.Test);
        _registerPage = new RegisterPage(Page, Config.Test);
        return Task.CompletedTask;
    }

    // ── Tests ─────────────────────────────────────────────────────────────────

    /// <summary>
    /// Happy-path registration: fill both steps of the form, submit, verify
    /// the "ACCOUNT CREATED!" message appears.
    /// </summary>
    [Test]
    [Smoke, Regression]
    [Description("Full registration flow with valid data must show the account-created confirmation.")]
    public async Task Register_WithValidData_ShowsAccountCreatedConfirmation()
    {
        var user = new UserBuilder().Build();

        // Register for cleanup BEFORE any assertion so the account is always deleted.
        RegisterForCleanup(user.Email, user.Password);

        LogStep("Navigate to login/signup page");
        await _loginPage.GoToAsync();

        LogStep("Submit step-1 signup form (name + email)");
        await _loginPage.StartSignupAsync(user.FullName, user.Email);

        LogStep("Wait for step-2 registration URL");
        // The page navigates to the full registration form at /signup
        await _registerPage.WaitForUrlContainsAsync("signup");

        LogStep("Fill and submit the full registration form");
        await _registerPage.FillAndSubmitAsync(user);

        LogStep("Assert: 'ACCOUNT CREATED!' confirmation is shown");
        var message = await _registerPage.GetAccountCreatedMessageAsync();
        message.Should().ContainEquivalentOf(
            TestConstants.Account.RegisteredSuccessText,
            because: "a successfully submitted registration form must display the account-created heading");
    }

    /// <summary>
    /// After account creation, clicking Continue navigates to the home page
    /// and the user is shown as logged in.
    /// </summary>
    [Test]
    [Regression]
    [Description("After registration the Continue button must land the user on the home page, logged in.")]
    public async Task Register_AfterCreation_ContinueButtonNavigatesToHomeLoggedIn()
    {
        var user = new UserBuilder().Build();
        RegisterForCleanup(user.Email, user.Password);

        await _loginPage.GoToAsync();
        await _loginPage.StartSignupAsync(user.FullName, user.Email);
        await _registerPage.WaitForUrlContainsAsync("signup");
        await _registerPage.FillAndSubmitAsync(user);

        // Ensure the account-created page is reached before clicking Continue
        var message = await _registerPage.GetAccountCreatedMessageAsync();
        message.Should().NotBeEmpty(because: "the account-created page must be shown before proceeding");

        LogStep("Click Continue on account-created page");
        await _registerPage.ClickContinueAsync();

        LogStep("Assert: URL is the home page (no longer on /signup)");
        _registerPage.GetCurrentUrl().Should().NotContain("signup",
            because: "Continue after registration should redirect away from the signup page to the home page");

        LogStep("Assert: user is shown as logged in");
        var homePage = new HomePage(Page, Config.Test);
        var isLoggedIn = await homePage.IsLoggedInAsync();
        isLoggedIn.Should().BeTrue(
            because: "a newly registered user must be automatically logged in after clicking Continue");
    }

    /// <summary>
    /// Negative: submitting the step-1 signup form with an already-registered email
    /// must display the "Email Address already exist!" error.
    /// </summary>
    [Test]
    [Regression]
    [Description("Registering a duplicate email must be rejected with the correct error message.")]
    public async Task Register_WithDuplicateEmail_ShowsEmailAlreadyExistsError()
    {
        _existingUser.Should().NotBeNull(
            because: "the shared existing user must have been created in OneTimeSetUp");

        await _loginPage.GoToAsync();

        LogStep($"Submit signup form with duplicate email: {_existingUser!.Email}");
        await _loginPage.StartSignupAsync(_existingUser.FullName, _existingUser.Email);

        LogStep("Assert: duplicate-email error message is shown");
        var error = await _loginPage.GetSignupErrorAsync();
        error.Should().ContainEquivalentOf(
            ErrorMessages.Registration.EmailAlreadyExists,
            because: "attempting to register with an existing email must display the duplicate-email error");
    }
}
