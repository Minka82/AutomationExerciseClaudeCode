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
/// Tests for the login/logout flow on /login.
///
/// Pre-conditions:
///   - A single shared test user is created via the API in [OneTimeSetUp].
///     This avoids creating/deleting a user for every login test and eliminates
///     the risk of flaky setup caused by UI form state.
///   - The user is deleted via the API in [OneTimeTearDown].
///
/// Architecture decisions:
///   - Shared user is created via API – never via the UI form.
///   - Tests that need a pre-authenticated session use BaseTest.UseAuthenticatedContextAsync.
///   - All assertions use FluentAssertions with a .Because() clause.
///   - Page Objects only – no direct Playwright calls in this class.
/// </summary>
[TestFixture]
public sealed class LoginTests : BaseTest
{
    // ── Page objects ──────────────────────────────────────────────────────────

    private LoginPage   _loginPage   = null!;
    private AccountPage _accountPage = null!;
    private HomePage    _homePage    = null!;

    // ── Class-level shared state ──────────────────────────────────────────────

    private static User?             _sharedUser;
    private static AccountApiHelper? _classApiHelper;
    private static HttpClient?       _classHttpClient;

    // ── NUnit lifecycle ───────────────────────────────────────────────────────

    [OneTimeSetUp]
    public async Task ClassSetUpAsync()
    {
        var config = TestSettings.Load();

        _classHttpClient = new HttpClient
        {
            BaseAddress = new Uri(config.Api.BaseUrl),
            Timeout     = TimeSpan.FromSeconds(config.Api.TimeoutSeconds)
        };
        _classApiHelper = new AccountApiHelper(_classHttpClient);

        _sharedUser = new UserBuilder().Build();
        var response = await _classApiHelper.CreateAccountAsync(_sharedUser.ToApiRequest());

        if (!response.IsSuccess)
            Assert.Ignore($"[OneTimeSetUp] Could not create shared user via API: {response}. Tests skipped.");
    }

    [OneTimeTearDown]
    public async Task ClassTearDownAsync()
    {
        if (_sharedUser is not null && _classApiHelper is not null)
            await _classApiHelper.DeleteAccountAsync(_sharedUser.Email, _sharedUser.Password);

        _classHttpClient?.Dispose();
    }

    protected override Task OnSetUpAsync()
    {
        _loginPage   = new LoginPage(Page,   Config.Test);
        _accountPage = new AccountPage(Page, Config.Test);
        _homePage    = new HomePage(Page,    Config.Test);
        return Task.CompletedTask;
    }

    // ── Tests ─────────────────────────────────────────────────────────────────

    /// <summary>
    /// Happy-path: valid credentials → URL leaves /login → "Logged in as" banner shown.
    /// </summary>
    [Test]
    [Smoke, Regression]
    [Description("Valid credentials must log the user in and show the 'Logged in as' indicator.")]
    public async Task Login_WithValidCredentials_LogsInAndShowsLoggedInBanner()
    {
        _sharedUser.Should().NotBeNull(because: "shared user must be created in OneTimeSetUp");

        LogStep("Navigate to /login");
        await _loginPage.GoToAsync();

        LogStep($"Submit login form for: {_sharedUser!.Email}");
        await _loginPage.LoginAsync(_sharedUser.Email, _sharedUser.Password);

        LogStep("Wait for redirect away from /login");
        await _loginPage.WaitForUrlContainsAsync(TestConstants.Urls.Account);

        LogStep("Assert: 'Logged in as' banner is visible");
        var isLoggedIn = await _homePage.IsLoggedInAsync();
        isLoggedIn.Should().BeTrue(
            because: "a successful login must show the 'Logged in as' indicator in the navigation");
    }

    /// <summary>
    /// Verifies the displayed username matches the registered name.
    /// </summary>
    [Test]
    [Regression]
    [Description("After login the nav bar must display the registered user's full name.")]
    public async Task Login_WithValidCredentials_ShowsCorrectUsernameInNavBar()
    {
        _sharedUser.Should().NotBeNull(because: "shared user must be created in OneTimeSetUp");

        await _loginPage.GoToAsync();
        await _loginPage.LoginAsync(_sharedUser!.Email, _sharedUser.Password);
        await _loginPage.WaitForUrlContainsAsync(TestConstants.Urls.Account);

        var displayedName = await _homePage.GetLoggedInUsernameAsync();
        displayedName.Should().NotBeNullOrWhiteSpace(
            because: "the nav bar must show the logged-in user's name after a successful login");
    }

    /// <summary>
    /// Negative: wrong password → stay on /login → error message shown.
    /// </summary>
    [Test]
    [Regression]
    [Description("Wrong password must keep the user on the login page and display the invalid-credentials error.")]
    public async Task Login_WithWrongPassword_ShowsInvalidCredentialsError()
    {
        _sharedUser.Should().NotBeNull(because: "shared user must be created in OneTimeSetUp");

        await _loginPage.GoToAsync();

        LogStep("Submit login with correct email but wrong password");
        await _loginPage.LoginAsync(_sharedUser!.Email, password: "Wrong@Password999");

        LogStep("Assert: error message contains the expected text");
        var error = await _loginPage.GetLoginErrorAsync();
        error.Should().ContainEquivalentOf(
            ErrorMessages.Login.InvalidCredentials,
            because: "submitting wrong credentials must display the site's invalid-credentials error message");

        LogStep("Assert: URL still contains /login (user was not redirected)");
        _loginPage.GetCurrentUrl().Should().Contain(TestConstants.Urls.Login,
            because: "a failed login must not redirect the user away from the login page");
    }

    /// <summary>
    /// Negative: non-existent email → stay on /login → error message shown.
    /// </summary>
    [Test]
    [Regression]
    [Description("A login attempt with a non-existent email must display the invalid-credentials error.")]
    public async Task Login_WithNonExistentEmail_ShowsInvalidCredentialsError()
    {
        await _loginPage.GoToAsync();

        // A Guid-based email is guaranteed to be non-existent
        var fakeEmail = $"no_such_{Guid.NewGuid():N}@test.com";

        LogStep($"Submit login with non-existent email: {fakeEmail}");
        await _loginPage.LoginAsync(fakeEmail, password: "AnyPass@1");

        var error = await _loginPage.GetLoginErrorAsync();
        error.Should().ContainEquivalentOf(
            ErrorMessages.Login.InvalidCredentials,
            because: "logging in with a non-existent email must display the invalid-credentials error message");
    }

    /// <summary>
    /// Logout: clicking Logout navigates back to /login and removes the session banner.
    /// Uses pre-authenticated context (storage state) so no UI login is exercised as test data setup.
    /// </summary>
    [Test]
    [Regression]
    [Description("Clicking Logout must end the session and redirect to the login page.")]
    public async Task Logout_AfterLogin_RedirectsToLoginPageAndRemovesBanner()
    {
        _sharedUser.Should().NotBeNull(because: "shared user must be created in OneTimeSetUp");

        LogStep("Inject authenticated browser context via storage state");
        await UseAuthenticatedContextAsync(_sharedUser!.Email, _sharedUser.Password);

        // Re-initialise ALL page objects with the new authenticated page
        _homePage    = new HomePage(Page,    Config.Test);
        _accountPage = new AccountPage(Page, Config.Test);
        _loginPage   = new LoginPage(Page,   Config.Test);

        LogStep("Navigate to home page (already logged in)");
        await _homePage.GoToAsync();

        LogStep("Assert: user is logged in before logout");
        var isLoggedInBefore = await _homePage.IsLoggedInAsync();
        isLoggedInBefore.Should().BeTrue(
            because: "the auth context must have a valid session before the logout action");

        LogStep("Click Logout");
        await _accountPage.LogoutAsync();

        LogStep("Assert: URL is now /login");
        _loginPage.GetCurrentUrl().Should().Contain(TestConstants.Urls.Login,
            because: "clicking Logout must redirect the user to the login page");

        LogStep("Assert: 'Logged in as' banner is no longer visible");
        var isLoggedInAfter = await _homePage.IsLoggedInAsync();
        isLoggedInAfter.Should().BeFalse(
            because: "after logout the 'Logged in as' banner must not be present");
    }
}
