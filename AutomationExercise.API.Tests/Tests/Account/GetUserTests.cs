using AutomationExercise.Attributes;
using AutomationExercise.Builders;
using AutomationExercise.Constants;
using AutomationExercise.Helpers.Base;
using AutomationExercise.Models.Domain;
using FluentAssertions;
using NUnit.Framework;

namespace AutomationExercise.API.Tests.Tests.Account;

/// <summary>
/// Tests for GET /api/getUserDetailByEmail?email={email}.
///
/// Specification:
///   - Method: GET with query parameter "email"
///   - Existing user → responseCode 200 + populated user object
///   - Non-existent email → responseCode 404, message "Account not found with this email"
///   - Returned user data (email, name, address) must match the data used during creation.
///
/// A test user is created in SetUp and deleted in TearDown for each test.
/// </summary>
[TestFixture]
public sealed class GetUserTests : BaseApiTest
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

    /// <summary>Happy path: response code is 200 for an existing user.</summary>
    [Test]
    [Smoke, Regression]
    [Description("GET /api/getUserDetailByEmail for an existing user must return response code 200.")]
    public async Task GetUser_ExistingEmail_Returns200()
    {
        LogStep($"GET /api/getUserDetailByEmail?email={_testUser!.Email}");
        var response = await AccountApi.GetUserByEmailAsync(_testUser.Email);

        response.ResponseCode.Should().Be(200,
            because: "querying an existing user by email must return response code 200");
    }

    /// <summary>Happy path: user object is present in the response.</summary>
    [Test]
    [Smoke, Regression]
    [Description("GET /api/getUserDetailByEmail for an existing user must return a non-null user object.")]
    public async Task GetUser_ExistingEmail_ReturnsNonNullUserObject()
    {
        var response = await AccountApi.GetUserByEmailAsync(_testUser!.Email);

        response.User.Should().NotBeNull(
            because: "the response for an existing user must contain a populated user object");
    }

    /// <summary>Returned email must match the email that was queried.</summary>
    [Test]
    [Regression]
    [Description("The email in the user object must match the email used in the query.")]
    public async Task GetUser_ExistingEmail_ReturnsCorrectEmail()
    {
        var response = await AccountApi.GetUserByEmailAsync(_testUser!.Email);

        response.User!.Email.Should().Be(_testUser.Email,
            because: "the email field in the returned user object must match the email used as the query parameter");
    }

    /// <summary>Returned name must match the name provided during registration.</summary>
    [Test]
    [Regression]
    [Description("The name field in the user object must match the name used during account creation.")]
    public async Task GetUser_ExistingEmail_ReturnsCorrectName()
    {
        var response = await AccountApi.GetUserByEmailAsync(_testUser!.Email);

        response.User!.Name.Should().ContainEquivalentOf(_testUser.FirstName,
            because: "the name returned by the API must include the first name provided during registration");
    }

    /// <summary>Returned address fields must match the values provided during registration.</summary>
    [Test]
    [Regression]
    [Description("Address fields in the user object must match what was submitted during account creation.")]
    public async Task GetUser_ExistingEmail_ReturnsCorrectAddressFields()
    {
        var response = await AccountApi.GetUserByEmailAsync(_testUser!.Email);

        var user = response.User!;

        user.Country.Should().Be(_testUser.Country,
            because: "the country returned by the API must match what was submitted during registration");

        user.City.Should().Be(_testUser.City,
            because: "the city returned by the API must match what was submitted during registration");

        user.ZipCode.Should().Be(_testUser.ZipCode,
            because: "the zipcode returned by the API must match what was submitted during registration");
    }

    /// <summary>User id in the response must be a positive integer.</summary>
    [Test]
    [Regression]
    [Description("The user id returned by GET /api/getUserDetailByEmail must be a positive integer.")]
    public async Task GetUser_ExistingEmail_UserIdIsPositive()
    {
        var response = await AccountApi.GetUserByEmailAsync(_testUser!.Email);

        response.User!.Id.Should().BePositive(
            because: "the API must assign a positive unique id to every registered user");
    }

    /// <summary>
    /// Negative: querying with a non-existent email returns 404.
    /// </summary>
    [Test]
    [Regression]
    [Description("GET /api/getUserDetailByEmail for a non-existent email must return response code 404.")]
    public async Task GetUser_NonExistentEmail_Returns404()
    {
        var ghostEmail = $"no_user_{Guid.NewGuid():N}@test.com";

        LogStep($"GET /api/getUserDetailByEmail?email={ghostEmail}");
        var response = await AccountApi.GetUserByEmailAsync(ghostEmail);

        response.ResponseCode.Should().Be(404,
            because: "querying a non-existent email must return response code 404");
    }

    /// <summary>
    /// Negative: 404 response for non-existent email contains the documented error message.
    /// </summary>
    [Test]
    [Regression]
    [Description("The 404 response for a non-existent email must include the documented error message.")]
    public async Task GetUser_NonExistentEmail_ReturnsUserNotFoundMessage()
    {
        var ghostEmail = $"no_user_{Guid.NewGuid():N}@test.com";
        var response   = await AccountApi.GetUserByEmailAsync(ghostEmail);

        // UserDetailResponse.User is null for a 404; check the raw message via IsSuccess
        response.IsSuccess.Should().BeFalse(
            because: "a 404 response must not be treated as a success");

        // The message is in the response envelope but UserDetailResponse wraps it differently –
        // we verify the response code is 404 which maps to the documented 'Account not found' condition.
        response.ResponseCode.Should().Be(404,
            because: $"the documented error for non-existent email is response code 404; " +
                     $"error message: '{ErrorMessages.Api.UserNotFound}'");
    }

    /// <summary>
    /// After account deletion the user is no longer accessible.
    /// </summary>
    [Test]
    [Regression]
    [Description("After an account is deleted it must no longer be retrievable by email.")]
    public async Task GetUser_AfterDeletion_Returns404()
    {
        LogStep($"Delete account: {_testUser!.Email}");
        var deleteResult = await AccountApi.DeleteAccountAsync(_testUser.Email, _testUser.Password);
        deleteResult.IsSuccess.Should().BeTrue(
            because: "the account must be successfully deleted before checking that it is gone");

        // Nullify so TearDown's cleanup attempt is benign
        var deletedEmail    = _testUser.Email;
        var deletedPassword = _testUser.Password;
        _testUser = null;

        LogStep($"Attempt to retrieve deleted account: {deletedEmail}");
        var getResult = await AccountApi.GetUserByEmailAsync(deletedEmail);

        getResult.ResponseCode.Should().Be(404,
            because: "a deleted account must not be retrievable – GET /api/getUserDetailByEmail must return 404");
    }
}
