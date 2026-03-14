using AutomationExercise.Attributes;
using AutomationExercise.Constants;
using AutomationExercise.Helpers.Base;
using AutomationExercise.Pages;
using FluentAssertions;
using NUnit.Framework;

namespace AutomationExercise.UI.Tests.Tests.Products;

/// <summary>
/// Tests for the product search functionality on /products.
///
/// Architecture decisions:
///   - No authentication required – search is public.
///   - All assertions use FluentAssertions with a .Because() clause.
/// </summary>
[TestFixture]
public sealed class ProductSearchTests : BaseTest
{
    // ── Page objects ──────────────────────────────────────────────────────────

    private ProductsPage _productsPage = null!;

    // ── NUnit lifecycle ───────────────────────────────────────────────────────

    protected override Task OnSetUpAsync()
    {
        _productsPage = new ProductsPage(Page, Config.Test);
        return Task.CompletedTask;
    }

    // ── Tests ─────────────────────────────────────────────────────────────────

    /// <summary>
    /// Searching with a known term returns at least one result.
    /// </summary>
    [Test]
    [Smoke, Regression]
    [Description("Searching for a term known to match products must return at least one result.")]
    public async Task Search_WithKnownTerm_ReturnsAtLeastOneResult()
    {
        await _productsPage.GoToAsync();

        LogStep($"Search for: '{TestConstants.Products.SearchTermWithResults}'");
        await _productsPage.SearchAsync(TestConstants.Products.SearchTermWithResults);

        var count = await _productsPage.GetProductCountAsync();
        count.Should().BeGreaterThan(0,
            because: $"searching for '{TestConstants.Products.SearchTermWithResults}' must match at least one product in the catalogue");
    }

    /// <summary>
    /// Each product shown after a search has a name that contains the search term.
    /// </summary>
    [Test]
    [Regression]
    [Description("Every product returned by a search must have a name that contains the search term.")]
    public async Task Search_WithKnownTerm_AllResultsContainSearchTermInName()
    {
        await _productsPage.GoToAsync();
        await _productsPage.SearchAsync(TestConstants.Products.SearchTermWithResults);

        var names = await _productsPage.GetProductNamesAsync();
        names.Should().NotBeEmpty(
            because: "a search with a known term must return at least one product");

        names.Should().AllSatisfy(name =>
            name.Should().ContainEquivalentOf(
                TestConstants.Products.SearchTermWithResults,
                because: $"every search result must contain '{TestConstants.Products.SearchTermWithResults}' in its name"));
    }

    /// <summary>
    /// Searching with a term that should not match any product returns zero results.
    /// This also verifies the search feature responds gracefully with no results.
    /// </summary>
    [Test]
    [Regression]
    [Description("Searching for a term with no matching products must return zero product cards.")]
    public async Task Search_WithNoMatchTerm_ReturnsZeroResults()
    {
        await _productsPage.GoToAsync();

        LogStep($"Search for no-match term: '{TestConstants.Products.SearchTermWithNoResults}'");
        await _productsPage.SearchAsync(TestConstants.Products.SearchTermWithNoResults);

        var count = await _productsPage.GetProductCountAsync();
        count.Should().Be(0,
            because: $"searching for '{TestConstants.Products.SearchTermWithNoResults}' must not match any product in the catalogue");
    }

    /// <summary>
    /// The URL is still /products after a search (the page does not navigate away).
    /// </summary>
    [Test]
    [Regression]
    [Description("After submitting a search the URL must remain on /products (no redirect).")]
    public async Task Search_AfterSubmit_UrlRemainsOnProductsPage()
    {
        await _productsPage.GoToAsync();
        await _productsPage.SearchAsync(TestConstants.Products.SearchTermWithResults);

        _productsPage.GetCurrentUrl().Should().Contain(TestConstants.Urls.Products,
            because: "search is handled in-page; the URL must remain on /products after submitting a query");
    }
}
