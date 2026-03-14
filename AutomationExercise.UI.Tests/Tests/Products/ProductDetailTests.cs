using AutomationExercise.Attributes;
using AutomationExercise.Helpers.Base;
using AutomationExercise.Pages;
using FluentAssertions;
using NUnit.Framework;

namespace AutomationExercise.UI.Tests.Tests.Products;

/// <summary>
/// Tests for individual product detail pages (/product_details/{id}).
///
/// No authentication is required for reading product detail information.
/// Add-to-cart from detail page is covered in CartTests (requires authentication).
///
/// Architecture decisions:
///   - Navigation goes through ProductsPage → detail (not direct URL) so the
///     listing-to-detail link is also exercised.
///   - All assertions use FluentAssertions with a .Because() clause.
/// </summary>
[TestFixture]
public sealed class ProductDetailTests : BaseTest
{
    // ── Page objects ──────────────────────────────────────────────────────────

    private ProductsPage      _productsPage  = null!;
    private ProductDetailPage _detailPage    = null!;

    // ── NUnit lifecycle ───────────────────────────────────────────────────────

    protected override Task OnSetUpAsync()
    {
        _productsPage = new ProductsPage(Page,      Config.Test);
        _detailPage   = new ProductDetailPage(Page, Config.Test);
        return Task.CompletedTask;
    }

    // ── Tests ─────────────────────────────────────────────────────────────────

    /// <summary>
    /// Product name on the detail page is visible and non-empty.
    /// </summary>
    [Test]
    [Smoke, Regression]
    [Description("The product detail page must show a non-empty product name heading.")]
    public async Task ProductDetail_ShowsNonEmptyProductName()
    {
        await NavigateToFirstProductDetailAsync();

        var name = await _detailPage.GetProductNameAsync();
        name.Should().NotBeNullOrWhiteSpace(
            because: "every product detail page must display the product name");
    }

    /// <summary>
    /// Product price is visible and contains a currency indicator.
    /// </summary>
    [Test]
    [Regression]
    [Description("The product detail page must show the product price with a currency symbol.")]
    public async Task ProductDetail_ShowsPriceWithCurrencySymbol()
    {
        await NavigateToFirstProductDetailAsync();

        var price = await _detailPage.GetProductPriceAsync();
        price.Should().NotBeNullOrWhiteSpace(
            because: "a product detail page must always display the price");

        // The site uses "Rs." as the currency symbol
        price.Should().MatchRegex(@"Rs\.\s*\d+",
            because: "prices on automationexercise.com must be in 'Rs. {amount}' format");
    }

    /// <summary>
    /// Product brand is visible on the detail page.
    /// </summary>
    [Test]
    [Regression]
    [Description("The product detail page must show the brand of the product.")]
    public async Task ProductDetail_ShowsBrandInformation()
    {
        await NavigateToFirstProductDetailAsync();

        var brand = await _detailPage.GetProductBrandAsync();
        brand.Should().NotBeNullOrWhiteSpace(
            because: "product detail pages must include brand attribution");
    }

    /// <summary>
    /// Product category path is visible on the detail page.
    /// </summary>
    [Test]
    [Regression]
    [Description("The product detail page must show the product category path.")]
    public async Task ProductDetail_ShowsCategoryPath()
    {
        await NavigateToFirstProductDetailAsync();

        var category = await _detailPage.GetProductCategoryAsync();
        category.Should().NotBeNullOrWhiteSpace(
            because: "product detail pages must show the category so the user knows where the product belongs");
    }

    /// <summary>
    /// Product availability field is present and non-empty.
    /// </summary>
    [Test]
    [Regression]
    [Description("The product detail page must show the availability status of the product.")]
    public async Task ProductDetail_ShowsAvailabilityStatus()
    {
        await NavigateToFirstProductDetailAsync();

        var availability = await _detailPage.GetProductAvailabilityAsync();
        availability.Should().NotBeNullOrWhiteSpace(
            because: "product detail pages must communicate stock availability to the user");
    }

    // ── Private helpers ───────────────────────────────────────────────────────

    private async Task NavigateToFirstProductDetailAsync()
    {
        LogStep("Navigate to products listing");
        await _productsPage.GoToAsync();

        LogStep("Open first product detail page");
        await _productsPage.ViewProductAtIndexAsync(index: 0);
    }
}
