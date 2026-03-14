using AutomationExercise.Configuration;
using AutomationExercise.Constants;
using AutomationExercise.Helpers.Base;
using AutomationExercise.Helpers.Logging;
using Microsoft.Playwright;

namespace AutomationExercise.Pages;

/// <summary>
/// Page Object for the Checkout page (/checkout).
///
/// The checkout flow on automationexercise.com is a single page with:
///   - Delivery / billing address review
///   - Order summary (products, quantities, totals)
///   - Order comment text area
///   - "Place Order" button that leads to payment
///   - Payment form (card details) → confirm order
///
/// Architecture rules:
///   - NO assertions – assertions live in test classes only.
///   - All selectors use data-qa > ARIA > id > attribute priority. No CSS classes.
/// </summary>
public sealed class CheckoutPage : BasePage
{
    // ── Selectors ─────────────────────────────────────────────────────────────
    // [ASSUMED] – verify all selectors in Step 0. See BUGS.md MAINT-014.

    // Delivery address block
    private const string DeliveryAddressBlock  = "[data-qa='delivery-address']";
    private const string DeliveryFirstName     = "[data-qa='delivery-firstname']";
    private const string DeliveryLastName      = "[data-qa='delivery-lastname']";
    private const string DeliveryAddress1      = "[data-qa='delivery-address1']";
    private const string DeliveryCity          = "[data-qa='delivery-city']";
    private const string DeliveryCountry       = "[data-qa='delivery-country']";

    // Order comment
    private const string OrderCommentTextarea  = "[data-qa='order-comment']";

    // Place order button (navigates to payment form)
    private const string PlaceOrderBtn         = "[data-qa='place-order']";

    // ── Payment form selectors ────────────────────────────────────────────────
    // [ASSUMED]
    private const string CardNameInput         = "[data-qa='name-on-card']";
    private const string CardNumberInput       = "[data-qa='card-number']";
    private const string CardCvcInput          = "[data-qa='cvc']";
    private const string CardExpiryMonthInput  = "[data-qa='expiry-month']";
    private const string CardExpiryYearInput   = "[data-qa='expiry-year']";
    private const string ConfirmOrderBtn       = "[data-qa='pay-and-confirm-order']";

    // Order confirmed message
    // [ASSUMED]
    private const string OrderSuccessMsg       = "[data-qa='order-placed']";
    private const string DownloadInvoiceBtn    = "[data-qa='download-invoice']";
    private const string ContinueBtn           = "[data-qa='continue-button']";

    // ── Constructor ───────────────────────────────────────────────────────────

    public CheckoutPage(IPage page, TestSuiteSettings settings) : base(page, settings) { }

    // ── Navigation ────────────────────────────────────────────────────────────

    /// <summary>Navigates directly to the checkout page.</summary>
    public async Task GoToAsync()
    {
        TestLogger.Step("Navigate to Checkout page");
        await NavigateToAsync(TestConstants.Urls.Checkout);
    }

    // ── Address review ────────────────────────────────────────────────────────

    /// <summary>
    /// Returns the full delivery address block text for assertion.
    /// </summary>
    public Task<string> GetDeliveryAddressTextAsync()
        => GetTextAsync(DeliveryAddressBlock);

    /// <summary>Returns the delivery first name shown in the address block.</summary>
    public Task<string> GetDeliveryFirstNameAsync()
        => GetTextAsync(DeliveryFirstName);

    /// <summary>Returns the delivery last name shown in the address block.</summary>
    public Task<string> GetDeliveryLastNameAsync()
        => GetTextAsync(DeliveryLastName);

    // ── Order flow ────────────────────────────────────────────────────────────

    /// <summary>Enters an optional comment for the order.</summary>
    public async Task EnterOrderCommentAsync(string comment)
    {
        TestLogger.Action(OrderCommentTextarea, "fill", comment);
        await FillAsync(OrderCommentTextarea, comment);
    }

    /// <summary>
    /// Clicks "Place Order" – navigates to the payment form.
    /// </summary>
    public async Task PlaceOrderAsync()
    {
        TestLogger.Action(PlaceOrderBtn, "click", null);
        await ScrollAndClickAsync(PlaceOrderBtn);
        await WaitForLoadAsync();
    }

    // ── Payment ───────────────────────────────────────────────────────────────

    /// <summary>
    /// Fills in card details and confirms the order.
    /// Uses default test card values when not specified.
    /// Returns the order success message text.
    /// </summary>
    public async Task<string> PayAndConfirmAsync(
        string cardName        = "Test User",
        string cardNumber      = "4111111111111111",
        string cvc             = "123",
        string expiryMonth     = "12",
        string expiryYear      = "2030")
    {
        TestLogger.Step("Fill payment form and confirm order");

        await FillAsync(CardNameInput,        cardName);
        await FillAsync(CardNumberInput,      cardNumber);
        await FillAsync(CardCvcInput,         cvc);
        await FillAsync(CardExpiryMonthInput, expiryMonth);
        await FillAsync(CardExpiryYearInput,  expiryYear);

        TestLogger.Action(ConfirmOrderBtn, "click", null);
        await ScrollAndClickAsync(ConfirmOrderBtn);
        await WaitForLoadAsync();

        return await GetTextAsync(OrderSuccessMsg);
    }

    /// <summary>
    /// Returns true if the order success message is visible.
    /// </summary>
    public Task<bool> IsOrderSuccessVisibleAsync()
        => IsVisibleAsync(OrderSuccessMsg);

    /// <summary>Clicks the Download Invoice link if visible.</summary>
    public async Task DownloadInvoiceIfAvailableAsync()
    {
        if (await IsVisibleAsync(DownloadInvoiceBtn))
        {
            TestLogger.Action(DownloadInvoiceBtn, "click", null);
            await ScrollAndClickAsync(DownloadInvoiceBtn);
        }
    }

    /// <summary>Clicks Continue after order confirmation.</summary>
    public async Task ClickContinueAsync()
    {
        TestLogger.Action(ContinueBtn, "click", null);
        await ScrollAndClickAsync(ContinueBtn);
        await WaitForLoadAsync();
    }
}
