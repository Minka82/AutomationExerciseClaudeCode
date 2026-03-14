using NUnit.Framework;

namespace AutomationExercise.Attributes;

/// <summary>
/// Marks a test or fixture as part of the Smoke suite.
/// Equivalent to [Category("Smoke")] but more readable and refactor-safe.
///
/// Smoke tests must:
///   - Cover the most critical happy-path flows only.
///   - Complete in under 60 seconds total.
///   - Be the first gate in CI before the full Regression suite runs.
///
/// Usage:
///   [Test, Smoke]
///   public async Task Login_WithValidCredentials_LandsOnHomePage() { ... }
///
/// Run only smoke tests:
///   dotnet test --filter "Category=Smoke"
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
public sealed class SmokeAttribute : CategoryAttribute
{
    public SmokeAttribute() : base("Smoke") { }
}
