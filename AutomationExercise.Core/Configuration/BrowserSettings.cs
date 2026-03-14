namespace AutomationExercise.Configuration;

/// <summary>
/// Strongly-typed binding for the "Browser" section in appsettings.json.
/// Never reference raw config strings in tests – use this class instead.
/// </summary>
public sealed class BrowserSettings
{
    public const string SectionName = "Browser";

    /// <summary>Browser channel: "chromium" | "firefox" | "webkit".</summary>
    public string Channel { get; init; } = "chromium";

    /// <summary>Run headless by default; set false in appsettings.local.json for debugging.</summary>
    public bool Headless { get; init; } = true;

    /// <summary>Milliseconds to wait between each Playwright action. 0 in CI, 50–100 locally.</summary>
    public int SlowMo { get; init; } = 0;

    public ViewportSettings Viewport { get; init; } = new();
}

public sealed class ViewportSettings
{
    public int Width  { get; init; } = 1920;
    public int Height { get; init; } = 1080;
}
