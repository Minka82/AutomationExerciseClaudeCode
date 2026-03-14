using AutomationExercise.Attributes;
using AutomationExercise.Builders;
using AutomationExercise.Helpers.Base;
using AutomationExercise.Pages;
using FluentAssertions;
using NUnit.Framework;

namespace AutomationExercise.UI.Tests.Tests.Contact;

/// <summary>
/// Tests for the newsletter subscription widget in the home page footer.
///
/// Architecture decisions:
///   - No authentication required – the newsletter form is public.
///   - A unique Bogus-generated email is used per test to avoid
///     "already subscribed" errors on repeated runs.
///   - All assertions use FluentAssertions with a .Because() clause.
/// </summary>
[TestFixture]
public sealed class NewsletterTests : BaseTest
{
    // ── Page objects ──────────────────────────────────────────────────────────

    private HomePage _homePage = null!;

    // ── NUnit lifecycle ───────────────────────────────────────────────────────

    protected override Task OnSetUpAsync()
    {
        _homePage = new HomePage(Page, Config.Test);
        return Task.CompletedTask;
    }

    // ── Tests ─────────────────────────────────────────────────────────────────

    /// <summary>
    /// Subscribing with a valid email shows the success confirmation.
    /// </summary>
    [Test]
    [Smoke, Regression]
    [Description("Subscribing to the newsletter with a valid email must show the success message.")]
    public async Task Newsletter_SubscribeWithValidEmail_ShowsSuccessMessage()
    {
        // Use a unique email per test run to avoid "already subscribed" rejection.
        var subscriptionEmail = new UserBuilder().Build().Email;

        LogStep("Navigate to home page");
        await _homePage.GoToAsync();

        LogStep($"Subscribe to newsletter with: {subscriptionEmail}");
        var successMessage = await _homePage.SubscribeToNewsletterAsync(subscriptionEmail);

        LogStep("Assert: success message is shown");
        successMessage.Should().NotBeNullOrWhiteSpace(
            because: "a valid newsletter subscription must display a non-empty success confirmation");
    }

    /// <summary>
    /// The newsletter section is present in the home page footer.
    /// </summary>
    [Test]
    [Regression]
    [Description("The home page footer must contain the newsletter subscription section.")]
    public async Task NewsletterWidget_IsPresent_OnHomePage()
    {
        // We use SubscribeToNewsletterAsync to verify the widget is reachable
        // and accepts input without asserting on the success message content.
        var subscriptionEmail = new UserBuilder().Build().Email;

        await _homePage.GoToAsync();

        // If the newsletter section is not present, SubscribeToNewsletterAsync will
        // throw a Playwright TimeoutException – surfacing the failure clearly.
        var message = await _homePage.SubscribeToNewsletterAsync(subscriptionEmail);
        message.Should().NotBeNull(
            because: "the newsletter subscription widget must be present and interactive on the home page");
    }
}
