using Microsoft.Extensions.Configuration;

namespace AutomationExercise.Configuration;

/// <summary>
/// Central configuration loader.
/// Reads appsettings.json first, then appsettings.local.json overrides.
/// Strongly-typed sections are exposed as properties.
///
/// Usage in BaseTest / BaseApiTest:
///   var settings = TestSettings.Load();
///   string baseUrl = settings.Test.BaseUrl;
/// </summary>
public sealed class TestSettings
{
    public BrowserSettings Browser        { get; }
    public ApiSettings     Api            { get; }
    public TestSuiteSettings Test         { get; }
    public CredentialSettings Credentials { get; }

    private TestSettings(IConfiguration config)
    {
        Browser     = config.GetSection(BrowserSettings.SectionName).Get<BrowserSettings>()
                      ?? throw new InvalidOperationException("Missing 'Browser' section in appsettings.json.");

        Api         = config.GetSection(ApiSettings.SectionName).Get<ApiSettings>()
                      ?? throw new InvalidOperationException("Missing 'Api' section in appsettings.json.");

        Test        = config.GetSection(TestSuiteSettings.SectionName).Get<TestSuiteSettings>()
                      ?? throw new InvalidOperationException("Missing 'Test' section in appsettings.json.");

        Credentials = config.GetSection(CredentialSettings.SectionName).Get<CredentialSettings>()
                      ?? new CredentialSettings();
    }

    /// <summary>
    /// Loads configuration from appsettings.json and optional appsettings.local.json.
    /// appsettings.local.json values override appsettings.json values.
    /// Environment variable BASE_URL overrides Test.BaseUrl and Api.BaseUrl at runtime.
    /// </summary>
    public static TestSettings Load()
    {
        // Determine the base directory (works in both local and CI environments)
        var baseDir = AppContext.BaseDirectory;

        var config = new ConfigurationBuilder()
            .SetBasePath(baseDir)
            .AddJsonFile("appsettings.json",       optional: false, reloadOnChange: false)
            .AddJsonFile("appsettings.local.json",  optional: true,  reloadOnChange: false)
            .AddEnvironmentVariables()   // BASE_URL / CI overrides
            .Build();

        return new TestSettings(config);
    }
}

/// <summary>
/// Strongly-typed binding for the "Test" section in appsettings.json.
/// All timeouts in tests must reference these values – never hardcode ms values.
/// </summary>
public sealed class TestSuiteSettings
{
    public const string SectionName = "Test";

    public string BaseUrl                { get; init; } = "https://automationexercise.com";
    public int    DefaultTimeoutMs       { get; init; } = 30_000;
    public int    NavigationTimeoutMs    { get; init; } = 60_000;
    public int    SlowElementTimeoutMs   { get; init; } = 10_000;
    public bool   ScreenshotOnFailure    { get; init; } = true;
    public string ScreenshotDirectory    { get; init; } = "TestResults/Screenshots";
}

/// <summary>
/// Strongly-typed binding for the "Credentials" section in appsettings.local.json.
/// This section must NEVER appear in appsettings.json (committed to Git).
/// Defaults to empty strings so tests that do not need credentials compile cleanly.
/// </summary>
public sealed class CredentialSettings
{
    public const string SectionName = "Credentials";

    public string ExistingUserEmail    { get; init; } = string.Empty;
    public string ExistingUserPassword { get; init; } = string.Empty;
}
