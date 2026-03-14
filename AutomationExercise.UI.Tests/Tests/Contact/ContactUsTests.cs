using AutomationExercise.Attributes;
using AutomationExercise.Builders;
using AutomationExercise.Constants;
using AutomationExercise.Helpers.Base;
using AutomationExercise.Pages;
using FluentAssertions;
using NUnit.Framework;

namespace AutomationExercise.UI.Tests.Tests.Contact;

/// <summary>
/// Tests for the Contact Us page (/contact_us).
///
/// No authentication required – the contact form is public.
///
/// Architecture decisions:
///   - A Faker instance generates contact form data (name, email, message).
///   - The browser dialog that appears on submit is auto-accepted in ContactUsPage.
///   - All assertions use FluentAssertions with a .Because() clause.
/// </summary>
[TestFixture]
public sealed class ContactUsTests : BaseTest
{
    // ── Page objects ──────────────────────────────────────────────────────────

    private ContactUsPage _contactUsPage = null!;
    private HomePage      _homePage      = null!;

    // ── NUnit lifecycle ───────────────────────────────────────────────────────

    protected override Task OnSetUpAsync()
    {
        _contactUsPage = new ContactUsPage(Page, Config.Test);
        _homePage      = new HomePage(Page,      Config.Test);
        return Task.CompletedTask;
    }

    // ── Tests ─────────────────────────────────────────────────────────────────

    /// <summary>
    /// Submitting a valid contact form shows the success message.
    /// </summary>
    [Test]
    [Smoke, Regression]
    [Description("Submitting the contact form with all required fields must show the success confirmation.")]
    public async Task ContactUs_SubmitWithAllFields_ShowsSuccessMessage()
    {
        // Generate unique, realistic contact data using UserBuilder's Faker.
        // We only need name + email + message – UserBuilder provides a convenient
        // way to get a realistic email without hard-coding values.
        var user = new UserBuilder().Build();

        LogStep("Navigate to Contact Us page");
        await _contactUsPage.GoToAsync();

        LogStep($"Fill and submit contact form for: {user.FullName}");
        var successMessage = await _contactUsPage.FillAndSubmitAsync(
            name:    user.FullName,
            email:   user.Email,
            subject: TestConstants.ContactForm.TestSubject,
            message: $"Automated test enquiry sent at {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC");

        LogStep("Assert: success message contains expected text");
        successMessage.Should().ContainEquivalentOf(
            TestConstants.ContactForm.SuccessMessage,
            because: "a correctly submitted contact form must display the site's success confirmation message");
    }

    /// <summary>
    /// After form submission, clicking "Home" navigates back to the home page.
    /// </summary>
    [Test]
    [Regression]
    [Description("Clicking the 'Home' button after contact form submission must navigate back to the home page.")]
    public async Task ContactUs_AfterSubmission_HomeButtonNavigatesToHomePage()
    {
        var user = new UserBuilder().Build();

        await _contactUsPage.GoToAsync();
        await _contactUsPage.FillAndSubmitAsync(
            name:    user.FullName,
            email:   user.Email,
            subject: TestConstants.ContactForm.TestSubject,
            message: "Automated test – home button verification");

        LogStep("Click Home button on success page");
        await _contactUsPage.ClickHomeAsync();

        LogStep("Assert: URL is the home page");
        _contactUsPage.GetCurrentUrl().Should().NotContain(TestConstants.Urls.ContactUs,
            because: "clicking 'Home' after contact form submission must navigate away from /contact_us");
    }

    /// <summary>
    /// The Contact Us page is accessible from the home page navigation bar.
    /// </summary>
    [Test]
    [Regression]
    [Description("Clicking Contact Us in the navigation bar must navigate to the /contact_us page.")]
    public async Task ContactUsNavLink_FromHomePage_NavigatesToContactUsPage()
    {
        LogStep("Navigate to home page");
        await _homePage.GoToAsync();

        LogStep("Click Contact Us link in navigation");
        await _homePage.GoToContactUsAsync();

        LogStep("Assert: URL is /contact_us");
        _contactUsPage.GetCurrentUrl().Should().Contain(TestConstants.Urls.ContactUs,
            because: "the Contact Us navigation link must navigate to the /contact_us page");
    }
}
