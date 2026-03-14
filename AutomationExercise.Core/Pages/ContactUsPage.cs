using AutomationExercise.Configuration;
using AutomationExercise.Constants;
using AutomationExercise.Helpers.Base;
using AutomationExercise.Helpers.Logging;
using Microsoft.Playwright;

namespace AutomationExercise.Pages;

/// <summary>
/// Page Object for the Contact Us page (/contact_us).
///
/// Responsibilities:
///   - Fill and submit the contact form (name, email, subject, message, file upload)
///   - Read success / error feedback
///
/// Architecture rules:
///   - NO assertions – assertions live in test classes only.
///   - All selectors use data-qa > ARIA > id > attribute priority. No CSS classes.
/// </summary>
public sealed class ContactUsPage : BasePage
{
    // ── Selectors ─────────────────────────────────────────────────────────────
    // [ASSUMED] – verify all data-qa attributes in Step 0. See BUGS.md MAINT-014.

    private const string NameInput      = "[data-qa='name']";
    private const string EmailInput     = "[data-qa='email']";
    private const string SubjectInput   = "[data-qa='subject']";
    private const string MessageTextarea = "[data-qa='message']";
    private const string FileUploadInput = "[data-qa='upload-file']";
    private const string SubmitBtn      = "[data-qa='submit-button']";

    // Success message shown after form submission
    // [ASSUMED]
    private const string SuccessMsg     = "[data-qa='contact-us-success']";

    // "Home" button shown on the success screen
    private const string HomeBtn        = "[data-qa='home-button']";

    // ── Constructor ───────────────────────────────────────────────────────────

    public ContactUsPage(IPage page, TestSuiteSettings settings) : base(page, settings) { }

    // ── Navigation ────────────────────────────────────────────────────────────

    /// <summary>Navigates directly to the Contact Us page.</summary>
    public async Task GoToAsync()
    {
        TestLogger.Step("Navigate to Contact Us page");
        await NavigateToAsync(TestConstants.Urls.ContactUs);
    }

    // ── Form ──────────────────────────────────────────────────────────────────

    /// <summary>
    /// Fills and submits the contact form.
    /// Handles the browser dialog (alert) that appears on submit automatically.
    /// Returns the success message text after submission.
    /// </summary>
    /// <param name="name">Sender name.</param>
    /// <param name="email">Sender email.</param>
    /// <param name="subject">Message subject.</param>
    /// <param name="message">Message body.</param>
    /// <param name="filePath">Optional absolute path to a file to upload.</param>
    public async Task<string> FillAndSubmitAsync(
        string name,
        string email,
        string subject,
        string message,
        string? filePath = null)
    {
        TestLogger.Step($"Fill contact form for: {name} / {email}");

        await FillAsync(NameInput,       name);
        await FillAsync(EmailInput,      email);
        await FillAsync(SubjectInput,    subject);
        await FillAsync(MessageTextarea, message);

        if (filePath is not null)
        {
            TestLogger.Action(FileUploadInput, "upload", filePath);
            var upload = await WaitAndLocateAsync(FileUploadInput);
            await upload.SetInputFilesAsync(filePath);
        }

        // The site shows a browser confirm-dialog on submit – auto-accept it.
        Page.Dialog += async (_, dialog) =>
        {
            TestLogger.Action("dialog", "accept", dialog.Message);
            await dialog.AcceptAsync();
        };

        TestLogger.Action(SubmitBtn, "click", null);
        await ScrollAndClickAsync(SubmitBtn);
        await WaitForLoadAsync();

        return await GetTextAsync(SuccessMsg);
    }

    /// <summary>
    /// Clicks the "Home" button shown on the success page after form submission.
    /// </summary>
    public async Task ClickHomeAsync()
    {
        TestLogger.Action(HomeBtn, "click", null);
        await ScrollAndClickAsync(HomeBtn);
        await WaitForLoadAsync();
    }
}
