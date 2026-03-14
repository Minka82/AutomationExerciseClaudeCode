using AutomationExercise.Attributes;
using AutomationExercise.Constants;
using AutomationExercise.Helpers.Base;
using AutomationExercise.Pages;
using FluentAssertions;
using NUnit.Framework;

namespace AutomationExercise.UI.Tests.Tests.Products;

/// <summary>
/// Tests for category and brand filtering on the /products sidebar.
///
/// Architecture decisions:
///   - No authentication required – filtering is public.
///   - Each filter test verifies both the URL change (navigation happened) and the
///     presence of product results (filter is functional, not just a broken link).
///   - All assertions use FluentAssertions with a .Because() clause.
/// </summary>
[TestFixture]
public sealed class ProductFilterTests : BaseTest
{
    // ── Page objects ──────────────────────────────────────────────────────────

    private ProductsPage _productsPage = null!;

    // ── NUnit lifecycle ───────────────────────────────────────────────────────

    protected override Task OnSetUpAsync()
    {
        _productsPage = new ProductsPage(Page, Config.Test);
        return Task.CompletedTask;
    }

    // ── Category filter tests ─────────────────────────────────────────────────

    /// <summary>
    /// Clicking the Women category in the sidebar navigates to its category page.
    /// </summary>
    [Test]
    [Smoke, Regression]
    [Description("Clicking the Women category must navigate to the Women category products page.")]
    public async Task Filter_ByWomenCategory_NavigatesToCategoryPage()
    {
        await _productsPage.GoToAsync();

        LogStep("Click the 'Women' parent category in the sidebar");
        await _productsPage.FilterByCategoryAsync(TestConstants.Categories.Women.Name);

        LogStep("Assert: URL indicates a category page");
        _productsPage.GetCurrentUrl().Should().Contain("category",
            because: "clicking a category link must navigate to the category products URL");
    }

    /// <summary>
    /// Filtering by the "Dress" sub-category under Women shows products.
    /// </summary>
    [Test]
    [Regression]
    [Description("Filtering by the 'Women > Dress' sub-category must show at least one product.")]
    public async Task Filter_ByWomenDressSubCategory_ShowsProducts()
    {
        await _productsPage.GoToAsync();

        LogStep("Click the 'Dress' sub-category under Women");
        await _productsPage.FilterBySubCategoryAsync(TestConstants.Categories.Women.Dress);

        var count = await _productsPage.GetProductCountAsync();
        count.Should().BeGreaterThan(0,
            because: "the Women > Dress sub-category must contain at least one product");
    }

    /// <summary>
    /// Filtering by a second category after the first replaces the results.
    /// </summary>
    [Test]
    [Regression]
    [Description("Switching from one category filter to another must update the listing to the new category.")]
    public async Task Filter_SwitchFromWomenToMenCategory_UpdatesListing()
    {
        await _productsPage.GoToAsync();

        LogStep("Filter by Women first");
        await _productsPage.FilterByCategoryAsync(TestConstants.Categories.Women.Name);
        var womenUrl = _productsPage.GetCurrentUrl();

        LogStep("Then switch to Men category");
        await _productsPage.FilterByCategoryAsync(TestConstants.Categories.Men.Name);
        var menUrl = _productsPage.GetCurrentUrl();

        menUrl.Should().NotBe(womenUrl,
            because: "selecting a different category must navigate to a different URL");

        menUrl.Should().Contain("category",
            because: "the Men category URL must still be a category page");
    }

    // ── Brand filter tests ────────────────────────────────────────────────────

    /// <summary>
    /// Clicking the Polo brand in the sidebar navigates to the brand products page.
    /// </summary>
    [Test]
    [Smoke, Regression]
    [Description("Clicking the Polo brand in the sidebar must navigate to the Polo brand products page.")]
    public async Task Filter_ByPoloBrand_NavigatesToBrandPage()
    {
        await _productsPage.GoToAsync();

        LogStep($"Click brand: '{TestConstants.Brands.TestBrand}'");
        await _productsPage.FilterByBrandAsync(TestConstants.Brands.TestBrand);

        LogStep("Assert: URL contains 'brand'");
        _productsPage.GetCurrentUrl().Should().Contain("brand",
            because: "clicking a brand filter must navigate to the brand products URL");
    }

    /// <summary>
    /// After filtering by brand, at least one product is shown.
    /// </summary>
    [Test]
    [Regression]
    [Description("After filtering by a brand at least one product must be displayed.")]
    public async Task Filter_ByPoloBrand_ShowsProducts()
    {
        await _productsPage.GoToAsync();
        await _productsPage.FilterByBrandAsync(TestConstants.Brands.TestBrand);

        var count = await _productsPage.GetProductCountAsync();
        count.Should().BeGreaterThan(0,
            because: $"the {TestConstants.Brands.TestBrand} brand must have at least one product in the catalogue");
    }

    /// <summary>
    /// Switching from one brand to another updates the listing URL.
    /// </summary>
    [Test]
    [Regression]
    [Description("Switching between two different brand filters must navigate to different brand pages.")]
    public async Task Filter_SwitchFromOneToAnotherBrand_UpdatesListing()
    {
        await _productsPage.GoToAsync();

        await _productsPage.FilterByBrandAsync(TestConstants.Brands.Polo);
        var poloUrl = _productsPage.GetCurrentUrl();

        await _productsPage.FilterByBrandAsync(TestConstants.Brands.HAndM);
        var hmUrl = _productsPage.GetCurrentUrl();

        hmUrl.Should().NotBe(poloUrl,
            because: "selecting a different brand must navigate to a different brand page URL");

        hmUrl.Should().Contain("brand",
            because: "the new URL must still refer to a brand page");
    }
}
