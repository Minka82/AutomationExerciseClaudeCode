using AutomationExercise.Configuration;
using AutomationExercise.Constants;
using AutomationExercise.Helpers.Base;
using AutomationExercise.Helpers.Logging;
using Microsoft.Playwright;

namespace AutomationExercise.Pages;

/// <summary>
/// Page Object for the Shopping Cart page (/view_cart).
///
/// Responsibilities:
///   - Read cart contents (product names, quantities, prices, total)
///   - Remove items from cart
///   - Proceed to checkout
///
/// Architecture rules:
///   - NO assertions – assertions live in test classes only.
///   - All selectors use data-qa > ARIA > id > attribute priority. No CSS classes.
/// </summary>
public sealed class CartPage : BasePage
{
    // ── Selectors ─────────────────────────────────────────────────────────────
    // [ASSUMED] – verify all selectors in Step 0. See BUGS.md MAINT-014.

    // Cart table rows – each row represents one line item.
    // [ASSUMED] – automationexercise.com uses a <tbody id="cart_info_table"> structure.
    // Using "tbody tr" to exclude any <thead> rows from counts and lookups.
    private const string CartTableBody     = "#cart_info_table";
    private const string CartRow           = "tbody tr";

    // Within each row:
    private const string CartProductName   = "td[data-qa='cart-product-title']";
    private const string CartProductPrice  = "td[data-qa='cart-price']";
    private const string CartQuantity      = "td[data-qa='cart-quantity']";
    private const string CartTotalPrice    = "td[data-qa='cart-total']";
    private const string CartDeleteBtn     = "td[data-qa='cart-delete'] a";

    // Checkout button
    private const string ProceedToCheckoutBtn = "[data-qa='proceed-to-checkout']";

    // Login modal shown when guest clicks checkout
    // [ASSUMED]
    private const string LoginModalRegisterLink = "[data-qa='register-login']";

    // ── Constructor ───────────────────────────────────────────────────────────

    public CartPage(IPage page, TestSuiteSettings settings) : base(page, settings) { }

    // ── Navigation ────────────────────────────────────────────────────────────

    /// <summary>Navigates directly to the cart page.</summary>
    public async Task GoToAsync()
    {
        TestLogger.Step("Navigate to Cart page");
        await NavigateToAsync(TestConstants.Urls.Cart);
    }

    // ── Cart contents ─────────────────────────────────────────────────────────

    /// <summary>Returns the number of product rows in the cart table.</summary>
    public async Task<int> GetCartItemCountAsync()
    {
        var rows = Page.Locator($"{CartTableBody} {CartRow}");
        return await rows.CountAsync();
    }

    /// <summary>Returns a list of all product names currently in the cart.</summary>
    public async Task<IReadOnlyList<string>> GetCartProductNamesAsync()
    {
        var nameCells = Page.Locator($"{CartTableBody} {CartRow} {CartProductName}");
        var count = await nameCells.CountAsync();
        var names = new List<string>(count);

        for (var i = 0; i < count; i++)
        {
            names.Add((await nameCells.Nth(i).InnerTextAsync()).Trim());
        }

        return names;
    }

    /// <summary>
    /// Returns the quantity displayed for the product at the given 0-based row index.
    /// </summary>
    public async Task<string> GetQuantityAtIndexAsync(int index)
    {
        var cell = Page.Locator($"{CartTableBody} {CartRow} {CartQuantity}").Nth(index);
        return (await cell.InnerTextAsync()).Trim();
    }

    /// <summary>
    /// Returns the total price cell text for the item at the given 0-based row index.
    /// </summary>
    public async Task<string> GetTotalPriceAtIndexAsync(int index)
    {
        var cell = Page.Locator($"{CartTableBody} {CartRow} {CartTotalPrice}").Nth(index);
        return (await cell.InnerTextAsync()).Trim();
    }

    // ── Actions ───────────────────────────────────────────────────────────────

    /// <summary>
    /// Clicks the delete (×) button for the item at the given 0-based row index.
    /// Waits for the row to disappear after deletion.
    /// </summary>
    public async Task RemoveItemAtIndexAsync(int index)
    {
        TestLogger.Step($"Remove cart item at index {index}");

        var deleteBtn = Page.Locator($"{CartTableBody} {CartRow} {CartDeleteBtn}").Nth(index);
        await deleteBtn.ScrollIntoViewIfNeededAsync();
        await deleteBtn.ClickAsync();

        // Wait for the row to detach from DOM after deletion
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle,
            new PageWaitForLoadStateOptions { Timeout = Settings.DefaultTimeoutMs });
    }

    /// <summary>
    /// Clicks "Proceed To Checkout". If the user is not logged in, this may show
    /// a modal with a login/register link. Callers check the URL afterwards.
    /// </summary>
    public async Task ProceedToCheckoutAsync()
    {
        TestLogger.Action(ProceedToCheckoutBtn, "click", null);
        await ScrollAndClickAsync(ProceedToCheckoutBtn);
        await WaitForLoadAsync();
    }

    /// <summary>
    /// Clicks the "Register / Login" link inside the checkout modal shown to guests.
    /// </summary>
    public async Task ClickLoginFromCheckoutModalAsync()
    {
        TestLogger.Action(LoginModalRegisterLink, "click", null);
        await ScrollAndClickAsync(LoginModalRegisterLink);
        await WaitForLoadAsync();
    }
}
