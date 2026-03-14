namespace AutomationExercise.Configuration;

/// <summary>
/// Strongly-typed binding for the "Api" section in appsettings.json.
/// Used exclusively by BaseApiTest and API helpers – never hardcode URLs.
/// </summary>
public sealed class ApiSettings
{
    public const string SectionName = "Api";

    /// <summary>Base URL for all API requests, e.g. "https://automationexercise.com".</summary>
    public string BaseUrl { get; init; } = string.Empty;

    /// <summary>HttpClient timeout in seconds.</summary>
    public int TimeoutSeconds { get; init; } = 30;

    /// <summary>Number of times to retry a failed API call before failing the test.</summary>
    public int RetryCount { get; init; } = 1;
}
