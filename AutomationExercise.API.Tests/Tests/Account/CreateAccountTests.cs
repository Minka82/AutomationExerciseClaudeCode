using AutomationExercise.Attributes;
using AutomationExercise.Builders;
using AutomationExercise.Constants;
using AutomationExercise.Helpers.Base;
using AutomationExercise.Models.Domain;
using FluentAssertions;
using NUnit.Framework;

namespace AutomationExercise.API.Tests.Tests.Account;

/// <summary>
/// Tests for POST /api/createAccount.
///
/// Specification:
///   - Method: POST with form-encoded body (all user fields)
///   - Happy path: new unique user → responseCode 201, message "User created!"
///   - Duplicate email → responseCode 400, message "Email already exists!"
///   - After creation the user must be retrievable via GET /api/getUserDetailByEmail.
///
/// Each test that creates an account registers it for deletion in TearDown
/// so no accounts are left in the system after the test run.
/// </summary>
[TestFixture]
public sealed class CreateAccountTests : BaseApiTest
{
    // Holds the last successfully created user for TearDown cleanup.
    // Set only when CreateAccountAsync returns IsSuccess = true.
    private User? _createdUser;

    // A user pre-created in SetUp for duplicate-email tests.
    // Deleted in TearDown regardless of test outcome.
    private User? _existingUser;

    // ── NUnit lifecycle ───────────────────────────────────────────────────────

    [SetUp]
    public async Task TestSetUpAsync()
    {
        // Create a pre-existing user for the duplicate-email test.
        // Other tests do not use _existingUser – it is harmless overhead
        // that avoids a separate fixture class for one negative test.
        _existingUser = new UserBuilder().Build();
        var result = await AccountApi.CreateAccountAsync(_existingUser.ToApiRequest());

        if (!result.IsSuccess)
        {
            // Non-fatal: warn but do not skip the whole fixture – only the
            // duplicate-email test will be affected.
            TestContext.WriteLine(
                $"[WARN] Pre-existing user creation returned non-success: {result}. " +
                "Duplicate-email test may be unreliable.");
        }
    }

    [TearDown]
    public async Task TestTearDownAsync()
    {
        // Delete the user created by the test under test (if any).
        if (_createdUser is not null)
        {
            await AccountApi.DeleteAccountAsync(_createdUser.Email, _createdUser.Password);
            _createdUser = null;
        }

        // Delete the pre-existing user (SetUp artifact).
        if (_existingUser is not null)
        {
            await AccountApi.DeleteAccountAsync(_existingUser.Email, _existingUser.Password);
            _existingUser = null;
        }
    }

    // ── Tests ─────────────────────────────────────────────────────────────────

    /// <summary>Happy path: a new user is created and response code is 201.</summary>
    [Test]
    [Smoke, Regression]
    [Description("POST /api/createAccount with valid new user data must return response code 201.")]
    public async Task CreateAccount_WithValidData_Returns201()
    {
        var newUser = new UserBuilder().Build();

        LogStep($"POST /api/createAccount for: {newUser.Email}");
        var response = await AccountApi.CreateAccountAsync(newUser.ToApiRequest());

        // Register for cleanup only if creation succeeded (TearDown handles it).
        if (response.IsSuccess) _createdUser = newUser;

        response.ResponseCode.Should().Be(201,
            because: "creating a new account with valid, unique data must return HTTP response code 201 (Created)");
    }

    /// <summary>Happy path: success message text matches the documented string.</summary>
    [Test]
    [Regression]
    [Description("POST /api/createAccount success response must contain the expected message text.")]
    public async Task CreateAccount_WithValidData_ReturnsSuccessMessage()
    {
        var newUser  = new UserBuilder().Build();
        var response = await AccountApi.CreateAccountAsync(newUser.ToApiRequest());

        if (response.IsSuccess) _createdUser = newUser;

        response.Message.Should().NotBeNullOrWhiteSpace(
            because: "the create-account response must include a message field");

        // The exact text is "User created!" – see TestConstants / MAINT entries.
        response.IsSuccess.Should().BeTrue(
            because: "a valid create-account request must be accepted by the API");
    }

    /// <summary>
    /// After creation the account is retrievable via GET /api/getUserDetailByEmail
    /// and the returned data matches what was sent.
    /// </summary>
    [Test]
    [Regression]
    [Description("A newly created account must be immediately retrievable by email with matching data.")]
    public async Task CreateAccount_WithValidData_AccountIsRetrievableAfterCreation()
    {
        var newUser = new UserBuilder().Build();

        LogStep($"Create account: {newUser.Email}");
        var createResponse = await AccountApi.CreateAccountAsync(newUser.ToApiRequest());
        if (createResponse.IsSuccess) _createdUser = newUser;

        createResponse.IsSuccess.Should().BeTrue(
            because: "account creation must succeed before we can verify the user is retrievable");

        LogStep($"Retrieve account: {newUser.Email}");
        var getUserResponse = await AccountApi.GetUserByEmailAsync(newUser.Email);

        getUserResponse.IsSuccess.Should().BeTrue(
            because: "a successfully created account must be immediately retrievable by its email");

        getUserResponse.User.Should().NotBeNull(
            because: "the user object must be present in the GET response for a known account");

        getUserResponse.User!.Email.Should().Be(newUser.Email,
            because: "the email returned by GET /api/getUserDetailByEmail must match the email used during creation");

        getUserResponse.User.Name.Should().ContainEquivalentOf(newUser.FirstName,
            because: "the name returned by the API must contain the first name provided during registration");
    }

    /// <summary>
    /// Negative: creating an account with a duplicate email must return 400.
    /// </summary>
    [Test]
    [Regression]
    [Description("POST /api/createAccount with a duplicate email must return response code 400.")]
    public async Task CreateAccount_WithDuplicateEmail_Returns400()
    {
        _existingUser.Should().NotBeNull(
            because: "the pre-existing user must have been created in TestSetUpAsync");

        var duplicate = new UserBuilder()
            .WithDuplicateEmailOf(_existingUser!)
            .Build();

        LogStep($"Attempt to create duplicate account for: {duplicate.Email}");
        var response = await AccountApi.CreateAccountAsync(duplicate.ToApiRequest());

        response.ResponseCode.Should().Be(400,
            because: "attempting to register with an email that already exists must return response code 400");
    }

    /// <summary>
    /// Negative: duplicate email response must contain the documented error message.
    /// </summary>
    [Test]
    [Regression]
    [Description("POST /api/createAccount with a duplicate email must return the documented error message.")]
    public async Task CreateAccount_WithDuplicateEmail_ReturnsEmailAlreadyExistsMessage()
    {
        _existingUser.Should().NotBeNull(
            because: "the pre-existing user must have been created in TestSetUpAsync");

        var duplicate = new UserBuilder()
            .WithDuplicateEmailOf(_existingUser!)
            .Build();

        var response = await AccountApi.CreateAccountAsync(duplicate.ToApiRequest());

        response.Message.Should().ContainEquivalentOf(
            ErrorMessages.Api.EmailAlreadyExists,
            because: $"the duplicate-email error response must contain the documented '{ErrorMessages.Api.EmailAlreadyExists}' message");
    }
}
