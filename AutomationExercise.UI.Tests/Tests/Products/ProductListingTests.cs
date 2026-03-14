using AutomationExercise.Attributes;
using AutomationExercise.Constants;
using AutomationExercise.Helpers.Base;
using AutomationExercise.Pages;
using FluentAssertions;
using NUnit.Framework;

namespace AutomationExercise.UI.Tests.Tests.Products;

/// <summary>
/// Tests for the /products listing page.
///
/// No authentication is required for these tests – the product catalogue is public.
///
/// Architecture decisions:
///   - No accounts are created or deleted (no RegisterForCleanup needed).
///   - All assertions use FluentAssertions with a .Because() clause.
///   - Page Objects only – no direct Playwright calls in this class.
/// </summary>
[TestFixture]
public sealed class ProductListingTests : BaseTest
{
    // ── Page objects ──────────────────────────────────────────────────────────

    private ProductsPage _productsPage = null!;
    private HomePage     _homePage     = null!;

    // ── NUnit lifecycle ───────────────────────────────────────────────────────

    protected override Task OnSetUpAsync()
    {
        _productsPage = new ProductsPage(Page, Config.Test);
        _homePage     = new HomePage(Page,     Config.Test);
        return Task.CompletedTask;
    }

    // ── Tests ─────────────────────────────────────────────────────────────────

    /// <summary>
    /// Products page is reachable and shows the minimum expected number of products.
    /// </summary>
    [Test]
    [Smoke, Regression]
    [Description("The /products page must show at least the minimum expected number of products.")]
    public async Task ProductsPage_ShowsExpectedMinimumNumberOfProducts()
    {
        LogStep("Navigate directly to /products");
        await _productsPage.GoToAsync();

        var count = await _productsPage.GetProductCountAsync();

        count.Should().BeGreaterThanOrEqualTo(
            TestConstants.Products.MinimumProductCount,
            because: $"the product catalogue must contain at least {TestConstants.Products.MinimumProductCount} items");
    }

    /// <summary>
    /// Clicking the Products link in the top navigation opens the listing page.
    /// </summary>
    [Test]
    [Smoke, Regression]
    [Description("Clicking the Products nav link from the home page must open the /products listing.")]
    public async Task ProductsNavLink_FromHomePage_NavigatesToProductsListing()
    {
        LogStep("Navigate to home page");
        await _homePage.GoToAsync();

        LogStep("Click Products link in top navigation");
        await _homePage.GoToProductsAsync();

        LogStep("Assert: URL contains /products");
        _productsPage.GetCurrentUrl().Should().Contain(TestConstants.Urls.Products,
            because: "the Products navigation link must redirect to the /products listing page");

        LogStep("Assert: at least one product card is visible");
        var count = await _productsPage.GetProductCountAsync();
        count.Should().BeGreaterThan(0,
            because: "the products listing page must render product cards after navigation from the home page");
    }

    /// <summary>
    /// Every product card displays a non-empty name.
    /// </summary>
    [Test]
    [Regression]
    [Description("Every product card on the listing page must have a visible, non-empty name.")]
    public async Task ProductsPage_AllProductCards_HaveNonEmptyNames()
    {
        await _productsPage.GoToAsync();

        var names = await _productsPage.GetProductNamesAsync();

        names.Should().NotBeEmpty(
            because: "there must be at least one product on the listing page");

        names.Should().AllSatisfy(name =>
            name.Should().NotBeNullOrWhiteSpace(
                because: "every product card must display a product name"));
    }

    /// <summary>
    /// Clicking "View Product" on the first card navigates to the detail page.
    /// </summary>
    [Test]
    [Regression]
    [Description("Clicking 'View Product' on a listing card must navigate to that product's detail page.")]
    public async Task ViewProductLink_OnFirstCard_NavigatesToProductDetailPage()
    {
        await _productsPage.GoToAsync();

        LogStep("Click 'View Product' on the first product card");
        await _productsPage.ViewProductAtIndexAsync(index: 0);

        LogStep("Assert: URL contains /product_details/");
        _productsPage.GetCurrentUrl().Should().Contain("product_details",
            because: "clicking 'View Product' must navigate to the product detail URL");
    }
}
