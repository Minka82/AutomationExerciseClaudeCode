using AutomationExercise.Attributes;
using AutomationExercise.Builders;
using AutomationExercise.Helpers.Base;
using AutomationExercise.Models.Domain;
using FluentAssertions;
using NUnit.Framework;

namespace AutomationExercise.API.Tests.Tests.Account;

/// <summary>
/// Tests for DELETE /api/deleteAccount.
///
/// Specification:
///   - Method: DELETE with form-encoded body { "email": ..., "password": ... }
///   - Happy path: existing account → responseCode 200, message "Account deleted!"
///   - Negative: non-existent email → responseCode 404
///   - After deletion the account is no longer retrievable via GET /api/getUserDetailByEmail.
///
/// Cleanup strategy:
///   - Each test creates its own user in TestSetUpAsync.
///   - TearDown attempts deletion as a safety net – if the test already deleted the
///     account, the helper logs a warning rather than throwing.
/// </summary>
[TestFixture]
public sealed class DeleteAccountTests : BaseApiTest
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
                "Test skipped to avoid false result.");
        }
    }

    [TearDown]
    public async Task TestTearDownAsync()
    {
        // Best-effort cleanup – the test may have already deleted the account.
        if (_testUser is not null)
        {
            var result = await AccountApi.DeleteAccountAsync(_testUser.Email, _testUser.Password);
            if (!result.IsSuccess)
            {
                TestContext.WriteLine(
                    $"[Cleanup] Delete returned non-success (account may already be gone): {result}");
            }
            _testUser = null;
        }
    }

    // ── Tests ─────────────────────────────────────────────────────────────────

    /// <summary>Happy path: deleting an existing account returns 200.</summary>
    [Test]
    [Smoke, Regression]
    [Description("DELETE /api/deleteAccount for an existing account must return response code 200.")]
    public async Task DeleteAccount_ExistingUser_Returns200()
    {
        LogStep($"DELETE /api/deleteAccount for: {_testUser!.Email}");
        var response = await AccountApi.DeleteAccountAsync(_testUser.Email, _testUser.Password);

        response.ResponseCode.Should().Be(200,
            because: "deleting an existing account with correct credentials must return response code 200");
    }

    /// <summary>Happy path: response message is non-empty after successful deletion.</summary>
    [Test]
    [Regression]
    [Description("DELETE /api/deleteAccount success response must include a non-empty message.")]
    public async Task DeleteAccount_ExistingUser_ReturnsNonEmptyMessage()
    {
        var response = await AccountApi.DeleteAccountAsync(_testUser!.Email, _testUser.Password);

        response.Message.Should().NotBeNullOrWhiteSpace(
            because: "the delete-account success response must include a descriptive message");
    }

    /// <summary>
    /// After deletion the account must no longer be retrievable via GET /api/getUserDetailByEmail.
    /// </summary>
    [Test]
    [Regression]
    [Description("After DELETE /api/deleteAccount the account must not be retrievable by email.")]
    public async Task DeleteAccount_ExistingUser_AccountIsNoLongerRetrievable()
    {
        LogStep($"Delete account: {_testUser!.Email}");
        var deleteResponse = await AccountApi.DeleteAccountAsync(_testUser.Email, _testUser.Password);

        deleteResponse.IsSuccess.Should().BeTrue(
            because: "account deletion must succeed before we can verify the account is gone");

        LogStep($"Attempt to retrieve deleted account: {_testUser.Email}");
        var getUserResponse = await AccountApi.GetUserByEmailAsync(_testUser.Email);

        getUserResponse.IsSuccess.Should().BeFalse(
            because: "a deleted account must not be retrievable via GET /api/getUserDetailByEmail");
    }

    /// <summary>
    /// Negative: deleting a non-existent account must return 404.
    /// </summary>
    [Test]
    [Regression]
    [Description("DELETE /api/deleteAccount for a non-existent email must return response code 404.")]
    public async Task DeleteAccount_NonExistentEmail_Returns404()
    {
        var ghostEmail    = $"ghost_{Guid.NewGuid():N}@test.com";
        var ghostPassword = "GhostPass@1";

        LogStep($"DELETE /api/deleteAccount for non-existent: {ghostEmail}");
        var response = await AccountApi.DeleteAccountAsync(ghostEmail, ghostPassword);

        response.ResponseCode.Should().Be(404,
            because: "attempting to delete an account that does not exist must return response code 404");
    }

    /// <summary>
    /// Negative: deleting with the correct email but wrong password must return 404.
    /// </summary>
    [Test]
    [Regression]
    [Description("DELETE /api/deleteAccount with a wrong password must not delete the account and must return a non-success code.")]
    public async Task DeleteAccount_WrongPassword_ReturnsNonSuccess()
    {
        LogStep($"DELETE /api/deleteAccount with wrong password for: {_testUser!.Email}");
        var response = await AccountApi.DeleteAccountAsync(_testUser.Email, password: "WrongPass@999");

        response.IsSuccess.Should().BeFalse(
            because: "deleting an account with an incorrect password must be rejected by the API");
    }
}
