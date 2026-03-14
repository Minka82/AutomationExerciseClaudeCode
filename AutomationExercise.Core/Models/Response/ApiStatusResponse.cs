using System.Text.Json.Serialization;

namespace AutomationExercise.Models.Response;

/// <summary>
/// Standard response envelope returned by every automationexercise.com API endpoint.
/// Example: { "responseCode": 200, "message": "User Created!" }
/// </summary>
public sealed record ApiStatusResponse
{
    [JsonPropertyName("responseCode")]
    public int ResponseCode { get; init; }

    [JsonPropertyName("message")]
    public string Message { get; init; } = string.Empty;

    /// <summary>True when the server returned HTTP 200 or 201 with a success response code.</summary>
    public bool IsSuccess => ResponseCode is 200 or 201;

    public override string ToString()
        => $"[{ResponseCode}] {Message}";
}
