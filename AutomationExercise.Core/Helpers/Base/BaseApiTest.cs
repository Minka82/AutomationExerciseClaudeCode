using AutomationExercise.Configuration;
using AutomationExercise.Helpers.Api;
using NUnit.Framework;

namespace AutomationExercise.Helpers.Base;

/// <summary>
/// Base class for ALL API test classes.
/// Provisions an HttpClient with the correct base URL and timeout.
/// API tests do NOT use a browser – they must NOT inherit from BaseTest.
///
/// Architecture rules enforced here:
///   - HttpClient is created per test in [SetUp] and disposed in [TearDown]. API test
///     assemblies must set [assembly: FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
///     when tests of one class run in parallel, so tests do not share this instance.
///   - All API calls go through this client – never create ad-hoc HttpClient instances.
///   - Timeout is driven by ApiSettings – never hardcoded.
/// </summary>
[TestFixture]
public abstract class BaseApiTest
{
    protected HttpClient         Http        { get; private set; } = null!;
    protected TestSettings       Config      { get; private set; } = null!;

    /// <summary>
    /// Pre-wired <see cref="AccountApiHelper"/> using the same HttpClient as the test.
    /// Use for test setup (create account) and cleanup (delete account) in API test classes.
    /// </summary>
    protected AccountApiHelper   AccountApi  { get; private set; } = null!;

    /// <summary>
    /// Pre-wired <see cref="ProductApiHelper"/> using the same HttpClient as the test.
    /// Use in product and brand API tests.
    /// </summary>
    protected ProductApiHelper   ProductApi  { get; private set; } = null!;

    [SetUp]
    public async Task SetUpAsync()
    {
        Config = TestSettings.Load();

        Http = ApiHttpClientFactory.Create(Config.Api);

        // Standard headers expected by automationexercise.com API
        Http.DefaultRequestHeaders.Accept.Clear();
        Http.DefaultRequestHeaders.Accept.Add(
            new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

        // Pre-wired helpers – test classes use these directly without creating HttpClient
        AccountApi = new AccountApiHelper(Http);
        ProductApi = new ProductApiHelper(Http);

        await OnSetUpAsync();
    }

    [TearDown]
    public async Task TearDownAsync()
    {
        await OnTearDownAsync();
        Http.Dispose();
    }

    // -------------------------------------------------------------------------
    // Extension points
    // -------------------------------------------------------------------------

    /// <summary>Override to run additional async setup after HttpClient is ready.</summary>
    protected virtual Task OnSetUpAsync() => Task.CompletedTask;

    /// <summary>Override to run additional async teardown before HttpClient is disposed.</summary>
    protected virtual Task OnTearDownAsync() => Task.CompletedTask;

    // -------------------------------------------------------------------------
    // Logging helpers
    // -------------------------------------------------------------------------

    /// <summary>Writes a step description to NUnit output for easier debugging.</summary>
    protected static void LogStep(string description)
        => TestContext.WriteLine($"[STEP] {description}");
}
