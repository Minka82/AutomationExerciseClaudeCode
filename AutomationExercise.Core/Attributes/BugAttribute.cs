using NUnit.Framework;

namespace AutomationExercise.Attributes;

/// <summary>
/// Marks a test as being associated with a known bug tracked in BUGS.md.
/// Inherits from CategoryAttribute so tests can be filtered by bug ID in CI.
///
/// Behaviour:
///   - The test still runs (it is NOT skipped or ignored).
///   - The bug ID appears in NUnit output and test results XML.
///   - CI pipelines can exclude known-failing tests with: --filter "Category!=Bug"
///     or target a specific bug with: --filter "Category=Bug-BUG-001"
///
/// Rules:
///   - Add a [Bug] attribute only when the test CURRENTLY FAILS due to a site defect.
///   - Remove it when the bug is fixed and the test passes.
///   - Every [Bug] attribute MUST have a corresponding [BUG] entry in BUGS.md.
///
/// Usage:
///   [Test, Regression]
///   [Bug("BUG-001", "Newsletter modal reappears after dismissal on Firefox")]
///   public async Task NewsletterModal_AfterDismissal_DoesNotReappear() { ... }
///
/// Run all tests except known-broken ones:
///   dotnet test --filter "Category!=Bug"
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
public sealed class BugAttribute : CategoryAttribute
{
    /// <summary>Bug identifier – must match the ID in BUGS.md exactly.</summary>
    public string BugId { get; }

    /// <summary>Short description of the bug (duplicates BUGS.md for quick reference in IDE).</summary>
    public string? Description { get; }

    /// <param name="bugId">Identifier from BUGS.md, e.g. "BUG-001".</param>
    /// <param name="description">Optional one-line description of the defect.</param>
    public BugAttribute(string bugId, string? description = null)
        : base($"Bug-{bugId}")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(bugId, nameof(bugId));
        BugId       = bugId;
        Description = description;
    }
}
