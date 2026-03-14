using NUnit.Framework;

namespace AutomationExercise.Attributes;

/// <summary>
/// Marks a test or fixture as part of the Regression suite.
/// Equivalent to [Category("Regression")] but more readable and refactor-safe.
///
/// Regression tests:
///   - Cover both happy-path and negative scenarios.
///   - Run after the Smoke gate passes in CI.
///   - May include tests that are slower or cover edge cases.
///
/// Usage:
///   [Test, Regression]
///   public async Task Login_WithEmptyEmail_ShowsValidationError() { ... }
///
/// Run only regression tests:
///   dotnet test --filter "Category=Regression"
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
public sealed class RegressionAttribute : CategoryAttribute
{
    public RegressionAttribute() : base("Regression") { }
}
