using AutomationExercise.Attributes;
using AutomationExercise.Builders;
using AutomationExercise.Constants;
using AutomationExercise.Helpers.Base;
using AutomationExercise.Models.Domain;
using FluentAssertions;
using NUnit.Framework;

namespace AutomationExercise.API.Tests.Tests.Account;

/// <summary>
/// Tests for POST /api/verifyLogin.
///
/// Specification:
///   - Method: POST with form-encoded body { "email": ..., "password": ... }
///   - Valid credentials for existing user → responseCode 200
///   - Wrong password for existing user → responseCode 404 (user not found)
///   - Non-existent email → responseCode 404
///
/// A test user is created in SetUp and deleted in TearDown for each test.
/// </summary>
[TestFixture]
public sealed class VerifyLoginTests : BaseApiTest
{
    private User? _testUser;

    // ── NUnit lifecycle ───────────────────────────────────────────────────────

    [SetUp]
    public async Task TestSetUpAsync()
    {
        _testUser = new UserBuilder().Build();
        var result = await AccountApi.CreateAccountAsync(_testUser.ToApiRequest());

        if (!result.IsSuccess)
        {
            Assert.Ignore(
                $"[Pre-condition] Could not create test user: {result}. " +
                "Test skipped.");
        }
    }

    [TearDown]
    public async Task TestTearDownAsync()
    {
        if (_testUser is not null)
        {
            await AccountApi.DeleteAccountAsync(_testUser.Email, _testUser.Password);
            _testUser = null;
        }
    }

    // ── Tests ─────────────────────────────────────────────────────────────────

    /// <summary>Happy path: valid credentials for existing user return 200.</summary>
    [Test]
    [Smoke, Regression]
    [Description("POST /api/verifyLogin with valid credentials must return response code 200.")]
    public async Task VerifyLogin_WithValidCredentials_Returns200()
    {
        LogStep($"POST /api/verifyLogin for: {_testUser!.Email}");
        var response = await AccountApi.VerifyLoginAsync(_testUser.Email, _testUser.Password);

        response.ResponseCode.Should().Be(200,
            because: "verifying login with correct email and password must return response code 200");
    }

    /// <summary>Happy path: IsSuccess flag is true for valid credentials.</summary>
    [Test]
    [Regression]
    [Description("POST /api/verifyLogin with valid credentials must have IsSuccess = true.")]
    public async Task VerifyLogin_WithValidCredentials_IsSuccessIsTrue()
    {
        var response = await AccountApi.VerifyLoginAsync(_testUser!.Email, _testUser.Password);

        response.IsSuccess.Should().BeTrue(
            because: "the IsSuccess property must reflect a successful login verification");
    }

    /// <summary>Negative: wrong password returns 404.</summary>
    [Test]
    [Regression]
    [Description("POST /api/verifyLogin with a wrong password must return response code 404.")]
    public async Task VerifyLogin_WithWrongPassword_Returns404()
    {
        LogStep($"POST /api/verifyLogin with wrong password for: {_testUser!.Email}");
        var response = await AccountApi.VerifyLoginAsync(_testUser.Email, password: "WrongPass@999");

        response.ResponseCode.Should().Be(404,
            because: "supplying an incorrect password to /api/verifyLogin must return response code 404");
    }

    /// <summary>Negative: wrong password response contains the documented error message.</summary>
    [Test]
    [Regression]
    [Description("POST /api/verifyLogin with wrong credentials must include the documented error message.")]
    public async Task VerifyLogin_WithWrongPassword_ReturnsUserNotFoundMessage()
    {
        var response = await AccountApi.VerifyLoginAsync(_testUser!.Email, password: "WrongPass@999");

        response.Message.Should().ContainEquivalentOf(
            ErrorMessages.Api.InvalidCredentials,
            because: "the 404 response from /api/verifyLogin must contain the documented 'User not found!' message");
    }

    /// <summary>Negative: non-existent email returns 404.</summary>
    [Test]
    [Regression]
    [Description("POST /api/verifyLogin with a non-existent email must return response code 404.")]
    public async Task VerifyLogin_WithNonExistentEmail_Returns404()
    {
        var ghostEmail = $"no_user_{Guid.NewGuid():N}@test.com";

        LogStep($"POST /api/verifyLogin for non-existent email: {ghostEmail}");
        var response = await AccountApi.VerifyLoginAsync(ghostEmail, password: "AnyPass@1");

        response.ResponseCode.Should().Be(404,
            because: "verifying login for an email that does not exist must return response code 404");
    }

    /// <summary>
    /// Regression: a freshly created account can immediately be used for login verification.
    /// Guards against a race condition where account creation is eventually-consistent.
    /// </summary>
    [Test]
    [Regression]
    [Description("A freshly created account must be immediately usable for POST /api/verifyLogin.")]
    public async Task VerifyLogin_ImmediatelyAfterCreation_Returns200()
    {
        // Create a brand-new user right now (not the SetUp user)
        var brandNewUser = new UserBuilder().Build();

        LogStep($"Create new account: {brandNewUser.Email}");
        var createResult = await AccountApi.CreateAccountAsync(brandNewUser.ToApiRequest());
        createResult.IsSuccess.Should().BeTrue(
            because: "account creation must succeed before testing immediate login");

        try
        {
            LogStep($"Verify login immediately after creation: {brandNewUser.Email}");
            var loginResult = await AccountApi.VerifyLoginAsync(brandNewUser.Email, brandNewUser.Password);

            loginResult.ResponseCode.Should().Be(200,
                because: "an account must be usable for login verification immediately after it is created");
        }
        finally
        {
            // Cleanup the extra user – this test owns it
            await AccountApi.DeleteAccountAsync(brandNewUser.Email, brandNewUser.Password);
        }
    }
}
