using AutomationExercise.Configuration;
using AutomationExercise.Helpers.Base;
using AutomationExercise.Helpers.Logging;
using Microsoft.Playwright;

namespace AutomationExercise.Pages;

/// <summary>
/// Page Object for a single Product Detail page (/product_details/{id}).
///
/// Responsibilities:
///   - Read product information (name, price, brand, category, availability)
///   - Set quantity and add to cart
///   - Write and submit a product review
///
/// Architecture rules:
///   - NO assertions – assertions live in test classes only.
///   - All selectors use data-qa > ARIA > id > attribute priority. No CSS classes.
/// </summary>
public sealed class ProductDetailPage : BasePage
{
    // ── Selectors ─────────────────────────────────────────────────────────────
    // [ASSUMED] – verify all selectors in Step 0. See BUGS.md MAINT-014.

    // Product information
    // [ASSUMED] – standard automationexercise detail page structure
    private const string ProductNameHeading   = "[data-qa='product-name']";
    private const string ProductCategory      = "[data-qa='product-category']";
    private const string ProductPrice         = "[data-qa='product-price']";
    private const string ProductAvailability  = "[data-qa='product-availability']";
    private const string ProductCondition     = "[data-qa='product-condition']";
    private const string ProductBrand         = "[data-qa='product-brand']";

    // Add to cart
    private const string QuantityInput        = "[data-qa='quantity']";
    private const string AddToCartBtn         = "[data-qa='add-to-cart']";

    // Review form
    private const string ReviewNameInput      = "[data-qa='review-name']";
    private const string ReviewEmailInput     = "[data-qa='review-email']";
    private const string ReviewTextarea       = "[data-qa='review-message']";
    private const string ReviewSubmitBtn      = "[data-qa='review-button']";
    private const string ReviewSuccessMsg     = "[data-qa='review-submitted']";

    // ── Constructor ───────────────────────────────────────────────────────────

    public ProductDetailPage(IPage page, TestSuiteSettings settings) : base(page, settings) { }

    // ── Product information ───────────────────────────────────────────────────

    /// <summary>Returns the product name from the detail page heading.</summary>
    public Task<string> GetProductNameAsync()
        => GetTextAsync(ProductNameHeading);

    /// <summary>Returns the price string as displayed (e.g. "Rs. 500").</summary>
    public Task<string> GetProductPriceAsync()
        => GetTextAsync(ProductPrice);

    /// <summary>Returns the brand string (e.g. "Brand: Polo").</summary>
    public Task<string> GetProductBrandAsync()
        => GetTextAsync(ProductBrand);

    /// <summary>Returns the category string (e.g. "Category: Women > Dress").</summary>
    public Task<string> GetProductCategoryAsync()
        => GetTextAsync(ProductCategory);

    /// <summary>Returns the availability string (e.g. "Availability: In Stock").</summary>
    public Task<string> GetProductAvailabilityAsync()
        => GetTextAsync(ProductAvailability);

    // ── Add to cart ───────────────────────────────────────────────────────────

    /// <summary>
    /// Sets the quantity field and clicks "Add to Cart".
    /// Does NOT wait for a modal – callers handle post-click state.
    /// </summary>
    public async Task AddToCartAsync(int quantity = 1)
    {
        TestLogger.Step($"Add to cart: quantity={quantity}");

        if (quantity != 1)
        {
            TestLogger.Action(QuantityInput, "fill", quantity.ToString());
            await FillAsync(QuantityInput, quantity.ToString());
        }

        TestLogger.Action(AddToCartBtn, "click", null);
        await ScrollAndClickAsync(AddToCartBtn);
    }

    // ── Review ────────────────────────────────────────────────────────────────

    /// <summary>
    /// Fills and submits the product review form.
    /// Returns the success message text after submission.
    /// </summary>
    public async Task<string> SubmitReviewAsync(string name, string email, string reviewText)
    {
        TestLogger.Step($"Submit product review by: {name}");

        await FillAsync(ReviewNameInput,  name);
        await FillAsync(ReviewEmailInput, email);
        await FillAsync(ReviewTextarea,   reviewText);

        TestLogger.Action(ReviewSubmitBtn, "click", null);
        await ScrollAndClickAsync(ReviewSubmitBtn);

        return await GetTextAsync(ReviewSuccessMsg);
    }
}
