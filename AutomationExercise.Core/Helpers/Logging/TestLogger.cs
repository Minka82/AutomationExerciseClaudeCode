using NUnit.Framework;

namespace AutomationExercise.Helpers.Logging;

/// <summary>
/// Structured test output logger that writes to NUnit's TestContext.
/// All messages appear in the NUnit XML results and VS Code Test Explorer output.
///
/// Use consistently in test classes and Page Objects so every failure output
/// reads as a human-readable diagnostic report without opening source code.
///
/// Log level prefixes align with test output analysis tooling:
///   [STEP]     – high-level test step description
///   [ACTION]   – element interaction (what + where)
///   [SELECTOR] – which selector was used and why (for [ASSUMED] tracking)
///   [API]      – outgoing HTTP call
///   [RETRY]    – logged automatically by FlakySafeExecutor
///   [WARN]     – non-fatal unexpected condition
///   [INFO]     – general diagnostic information
/// </summary>
public static class TestLogger
{
    /// <summary>
    /// Describes a high-level test step.
    /// Call at the start of each logical step in a test method.
    /// Example: LogStep("Navigate to login page and submit invalid credentials");
    /// </summary>
    public static void Step(string description)
        => Write("[STEP]    ", description);

    /// <summary>
    /// Logs an element interaction.
    /// Example: Action("login email input", "fill", "wrong@email.com");
    /// </summary>
    public static void Action(string element, string action, string? value = null)
    {
        var message = value is null
            ? $"{action} → {element}"
            : $"{action} '{value}' → {element}";
        Write("[ACTION]  ", message);
    }

    /// <summary>
    /// Logs which selector was used to locate an element.
    /// Always log [ASSUMED] selectors so they are visible in test output until Step 0 verifies them.
    /// Example: Selector("[data-qa='login-email']", "[ASSUMED] verify in Step 0");
    /// </summary>
    public static void Selector(string selector, string? note = null)
    {
        var message = note is null ? selector : $"{selector}  ← {note}";
        Write("[SELECTOR]", message);
    }

    /// <summary>
    /// Logs an outgoing API call.
    /// Example: ApiCall("POST", "/api/createAccount");
    /// </summary>
    public static void ApiCall(string method, string endpoint)
        => Write("[API]     ", $"{method.ToUpperInvariant()} {endpoint}");

    /// <summary>
    /// Logs a non-fatal warning that should be investigated but does not fail the test.
    /// Example: Warning("Overlay was not dismissed – proceeding anyway");
    /// </summary>
    public static void Warning(string message)
        => Write("[WARN]    ", message);

    /// <summary>
    /// General informational message.
    /// </summary>
    public static void Info(string message)
        => Write("[INFO]    ", message);

    // ──────────────────────────────────────────────────────────────────────────
    // Private helpers
    // ──────────────────────────────────────────────────────────────────────────

    private static void Write(string prefix, string message)
        => TestContext.WriteLine($"{prefix} {message}");
}
