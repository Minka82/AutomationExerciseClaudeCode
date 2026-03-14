using System.Text.Json.Serialization;

namespace AutomationExercise.Models.Response;

/// <summary>
/// Response from GET /api/getUserDetailByEmail?email=...
/// Example:
/// {
///   "responseCode": 200,
///   "user": { "id": 1, "name": "John", "email": "john@test.com", ... }
/// }
/// </summary>
public sealed record UserDetailResponse
{
    [JsonPropertyName("responseCode")]
    public int ResponseCode { get; init; }

    [JsonPropertyName("user")]
    public UserData? User { get; init; }

    public bool IsSuccess => ResponseCode == 200;
}

/// <summary>
/// Nested user object returned inside <see cref="UserDetailResponse"/>.
/// All fields are nullable because the API may omit optional ones.
/// </summary>
public sealed record UserData
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; init; } = string.Empty;

    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonPropertyName("birth_day")]
    public string? BirthDay { get; init; }

    [JsonPropertyName("birth_month")]
    public string? BirthMonth { get; init; }

    [JsonPropertyName("birth_year")]
    public string? BirthYear { get; init; }

    [JsonPropertyName("first_name")]
    public string? FirstName { get; init; }

    [JsonPropertyName("last_name")]
    public string? LastName { get; init; }

    [JsonPropertyName("company")]
    public string? Company { get; init; }

    [JsonPropertyName("address1")]
    public string? Address1 { get; init; }

    [JsonPropertyName("address2")]
    public string? Address2 { get; init; }

    [JsonPropertyName("country")]
    public string? Country { get; init; }

    [JsonPropertyName("state")]
    public string? State { get; init; }

    [JsonPropertyName("city")]
    public string? City { get; init; }

    [JsonPropertyName("zipcode")]
    public string? ZipCode { get; init; }
}
