using AutomationExercise.Configuration;
using AutomationExercise.Constants;
using AutomationExercise.Helpers.Base;
using AutomationExercise.Helpers.Logging;
using AutomationExercise.Models.Domain;
using Microsoft.Playwright;

namespace AutomationExercise.Pages;

/// <summary>
/// Page Object for the full registration form (/signup).
/// This is step 2 of registration – reached after LoginPage.StartSignupAsync().
///
/// The form includes:
///   - Title (Mr/Mrs radio)
///   - Name (pre-filled from step 1)
///   - Password, birth date/month/year
///   - Newsletter / special offers checkboxes
///   - Full address: company, address1, address2, country, state, city, zip, phone
///
/// Architecture rules:
///   - NO assertions – assertions live in test classes only.
///   - All selectors use data-qa > ARIA > id > attribute priority. No CSS classes.
/// </summary>
public sealed class RegisterPage : BasePage
{
    // ── Selectors ─────────────────────────────────────────────────────────────
    // [ASSUMED] – verify all data-qa attributes in Step 0. See BUGS.md MAINT-014.

    // Title radio buttons
    private const string TitleMrRadio      = "#id_gender1";
    private const string TitleMrsRadio     = "#id_gender2";

    // Account info
    private const string NameInput         = "[data-qa='name']";
    private const string PasswordInput     = "[data-qa='password']";

    // Date of birth selects
    private const string BirthDaySelect    = "[data-qa='days']";
    private const string BirthMonthSelect  = "[data-qa='months']";
    private const string BirthYearSelect   = "[data-qa='years']";

    // Optional checkboxes
    private const string NewsletterChk     = "#newsletter";
    private const string SpecialOffersChk  = "#optin";

    // Address info
    private const string FirstNameInput    = "[data-qa='first_name']";
    private const string LastNameInput     = "[data-qa='last_name']";
    private const string CompanyInput      = "[data-qa='company']";
    private const string Address1Input     = "[data-qa='address']";
    private const string Address2Input     = "[data-qa='address2']";
    private const string CountrySelect     = "[data-qa='country']";
    private const string StateInput        = "[data-qa='state']";
    private const string CityInput         = "[data-qa='city']";
    private const string ZipCodeInput      = "[data-qa='zipcode']";
    private const string MobileInput       = "[data-qa='mobile_number']";

    // Submit
    private const string CreateAccountBtn  = "[data-qa='create-account']";

    // Success / error messages
    // [ASSUMED]
    private const string AccountCreatedMsg = "[data-qa='account-created']";
    private const string ContinueBtn       = "[data-qa='continue-button']";

    // ── Constructor ───────────────────────────────────────────────────────────

    public RegisterPage(IPage page, TestSuiteSettings settings) : base(page, settings) { }

    // ── Full registration ─────────────────────────────────────────────────────

    /// <summary>
    /// Fills in the entire registration form using the <see cref="User"/> domain object
    /// and submits it. Does NOT assert success – callers must verify the outcome.
    /// </summary>
    public async Task FillAndSubmitAsync(User user)
    {
        TestLogger.Step($"Fill registration form for: {user.FullName}");

        await SelectTitleAsync(user.Title);
        await FillAsync(PasswordInput, user.Password);

        await SelectBirthDateAsync(user.BirthDate, user.BirthMonth, user.BirthYear);

        await FillAsync(FirstNameInput, user.FirstName);
        await FillAsync(LastNameInput,  user.LastName);
        await FillAsync(CompanyInput,   user.Company);
        await FillAsync(Address1Input,  user.Address1);
        await FillAsync(Address2Input,  user.Address2);
        await SelectCountryAsync(user.Country);
        await FillAsync(StateInput,     user.State);
        await FillAsync(CityInput,      user.City);
        await FillAsync(ZipCodeInput,   user.ZipCode);
        await FillAsync(MobileInput,    user.MobileNumber);

        TestLogger.Action(CreateAccountBtn, "click", null);
        await ScrollAndClickAsync(CreateAccountBtn);
    }

    /// <summary>
    /// Returns the "ACCOUNT CREATED!" heading text after successful registration.
    /// Returns empty string if not visible.
    /// </summary>
    public async Task<string> GetAccountCreatedMessageAsync()
    {
        if (!await IsVisibleAsync(AccountCreatedMsg)) return string.Empty;
        return await GetTextAsync(AccountCreatedMsg);
    }

    /// <summary>
    /// Clicks the Continue button shown after account creation.
    /// Navigates to the home page (logged in).
    /// </summary>
    public async Task ClickContinueAsync()
    {
        TestLogger.Action(ContinueBtn, "click", null);
        await ScrollAndClickAsync(ContinueBtn);
        await WaitForLoadAsync();
    }

    // ── Private helpers ───────────────────────────────────────────────────────

    private async Task SelectTitleAsync(string title)
    {
        var selector = title.Equals(TestConstants.Account.TitleMrs, StringComparison.OrdinalIgnoreCase)
            ? TitleMrsRadio
            : TitleMrRadio;

        TestLogger.Action(selector, "click", title);
        await ScrollAndClickAsync(selector);
    }

    private async Task SelectBirthDateAsync(string day, string month, string year)
    {
        TestLogger.Action(BirthDaySelect, "select", day);
        var dayLocator = await WaitAndLocateAsync(BirthDaySelect);
        await dayLocator.SelectOptionAsync(new SelectOptionValue { Label = day });

        TestLogger.Action(BirthMonthSelect, "select", month);
        var monthLocator = await WaitAndLocateAsync(BirthMonthSelect);
        await monthLocator.SelectOptionAsync(new SelectOptionValue { Label = month });

        TestLogger.Action(BirthYearSelect, "select", year);
        var yearLocator = await WaitAndLocateAsync(BirthYearSelect);
        await yearLocator.SelectOptionAsync(new SelectOptionValue { Label = year });
    }

    private async Task SelectCountryAsync(string country)
    {
        TestLogger.Action(CountrySelect, "select", country);
        var locator = await WaitAndLocateAsync(CountrySelect);
        await locator.SelectOptionAsync(new SelectOptionValue { Label = country });
    }
}
