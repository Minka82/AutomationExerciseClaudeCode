using System.Text.Json;
using AutomationExercise.Constants;
using AutomationExercise.Models.Request;
using AutomationExercise.Models.Response;

namespace AutomationExercise.Helpers.Api;

/// <summary>
/// Provides raw HTTP operations for the automationexercise.com account API.
/// Used exclusively for test infrastructure (setup / teardown / API state injection).
/// Never used as the system under test – that is the responsibility of API test classes.
///
/// Design decisions:
///   - Accepts HttpClient via constructor (caller controls lifetime and base address).
///   - All methods are async and return strongly-typed response models.
///   - Deserialization errors surface as InvalidOperationException with the raw JSON included
///     so failures are self-diagnosing without opening source code.
/// </summary>
public sealed class AccountApiHelper
{
    private readonly HttpClient _client;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public AccountApiHelper(HttpClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Account CRUD
    // ──────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Creates a new user account via POST /api/createAccount.
    /// Returns the API status response; caller must assert IsSuccess separately.
    ///
    /// NOTE: Do not call this from UI test prerequisites – use UserBuilder + this method
    /// in [SetUp] to inject state, then test the UI feature only.
    /// </summary>
    public async Task<ApiStatusResponse> CreateAccountAsync(CreateUserRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var httpRequest = new ApiRequestBuilder()
            .Post(ApiEndpoints.CreateAccount)
            .WithFormData(request.ToFormData())
            .Build();

        var response = await _client.SendAsync(httpRequest);
        return await DeserializeAsync<ApiStatusResponse>(response, ApiEndpoints.CreateAccount);
    }

    /// <summary>
    /// Deletes a user account via DELETE /api/deleteAccount.
    /// Called in BaseTest.TearDownAsync() for every account registered via RegisterForCleanup().
    ///
    /// Failure to delete (e.g. account already gone) is logged as a warning, not thrown,
    /// so the original test failure is not masked.
    /// </summary>
    public async Task<ApiStatusResponse> DeleteAccountAsync(string email, string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(password);

        var httpRequest = new ApiRequestBuilder()
            .Delete(ApiEndpoints.DeleteAccount)
            .WithFormField("email",    email)
            .WithFormField("password", password)
            .Build();

        var response = await _client.SendAsync(httpRequest);
        return await DeserializeAsync<ApiStatusResponse>(response, ApiEndpoints.DeleteAccount);
    }

    /// <summary>
    /// Retrieves user details via GET /api/getUserDetailByEmail?email=...
    /// Returns the full response including the nested user object.
    /// </summary>
    public async Task<UserDetailResponse> GetUserByEmailAsync(string email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);

        var httpRequest = new ApiRequestBuilder()
            .Get(ApiEndpoints.GetUserDetailByEmail)
            .WithQueryParam("email", email)
            .Build();

        var response = await _client.SendAsync(httpRequest);
        return await DeserializeAsync<UserDetailResponse>(response, ApiEndpoints.GetUserDetailByEmail);
    }

    /// <summary>
    /// Verifies login credentials via POST /api/verifyLogin.
    /// Used in API tests to assert that credentials are valid after account creation.
    /// </summary>
    public async Task<ApiStatusResponse> VerifyLoginAsync(string email, string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(password);

        var httpRequest = new ApiRequestBuilder()
            .Post(ApiEndpoints.VerifyLogin)
            .WithFormField("email",    email)
            .WithFormField("password", password)
            .Build();

        var response = await _client.SendAsync(httpRequest);
        return await DeserializeAsync<ApiStatusResponse>(response, ApiEndpoints.VerifyLogin);
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Private helpers
    // ──────────────────────────────────────────────────────────────────────────

    private static async Task<T> DeserializeAsync<T>(HttpResponseMessage response, string endpoint)
    {
        var json = await response.Content.ReadAsStringAsync();

        try
        {
            var result = JsonSerializer.Deserialize<T>(json, JsonOptions);
            return result
                ?? throw new InvalidOperationException(
                    $"Deserialization of response from '{endpoint}' returned null. " +
                    $"Raw JSON: {json}");
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException(
                $"Failed to deserialize response from '{endpoint}'. " +
                $"Raw JSON: {json}", ex);
        }
    }
}
