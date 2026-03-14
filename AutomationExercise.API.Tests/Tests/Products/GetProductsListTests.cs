using AutomationExercise.Attributes;
using AutomationExercise.Constants;
using AutomationExercise.Helpers.Base;
using AutomationExercise.Models.Response;
using FluentAssertions;
using NUnit.Framework;

namespace AutomationExercise.API.Tests.Tests.Products;

/// <summary>
/// Tests for GET /api/productsList.
///
/// Specification:
///   - Method: GET (no body)
///   - Returns: responseCode 200 + products array
///   - Every product must have an id, name, price, brand, and category.
///
/// No authentication and no side effects – tests are read-only.
/// </summary>
[TestFixture]
public sealed class GetProductsListTests : BaseApiTest
{
    // Shared response fetched once per test in SetUp – no need to repeat the
    // HTTP call in each test since the product list is static during testing.
    private ProductListResponse _response = null!;

    protected override async Task OnSetUpAsync()
    {
        _response = await ProductApi.GetProductsListAsync();
    }

    // ── Tests ─────────────────────────────────────────────────────────────────

    /// <summary>Response code must be 200.</summary>
    [Test]
    [Smoke, Regression]
    [Description("GET /api/productsList must return HTTP response code 200.")]
    public void GetProductsList_ResponseCode_Is200()
    {
        _response.ResponseCode.Should().Be(200,
            because: "a successful GET /api/productsList request must return response code 200");
    }

    /// <summary>Response must contain the minimum expected number of products.</summary>
    [Test]
    [Smoke, Regression]
    [Description("GET /api/productsList must return at least the minimum expected product count.")]
    public void GetProductsList_ProductCount_MeetsMinimum()
    {
        _response.Products.Should().HaveCountGreaterThanOrEqualTo(
            TestConstants.Products.MinimumProductCount,
            because: $"the product catalogue must contain at least {TestConstants.Products.MinimumProductCount} items");
    }

    /// <summary>Every product must have a positive id.</summary>
    [Test]
    [Regression]
    [Description("Every product in the list must have a positive integer id.")]
    public void GetProductsList_AllProducts_HavePositiveId()
    {
        _response.Products.Should().AllSatisfy(p =>
            p.Id.Should().BePositive(
                because: "every product in the catalogue must have a positive unique id"));
    }

    /// <summary>Every product must have a non-empty name.</summary>
    [Test]
    [Regression]
    [Description("Every product in the list must have a non-empty name.")]
    public void GetProductsList_AllProducts_HaveNonEmptyName()
    {
        _response.Products.Should().AllSatisfy(p =>
            p.Name.Should().NotBeNullOrWhiteSpace(
                because: "every product must have a name so it can be displayed to the user"));
    }

    /// <summary>Every product must have a non-empty price string.</summary>
    [Test]
    [Regression]
    [Description("Every product in the list must have a non-empty price string.")]
    public void GetProductsList_AllProducts_HaveNonEmptyPrice()
    {
        _response.Products.Should().AllSatisfy(p =>
            p.Price.Should().NotBeNullOrWhiteSpace(
                because: "every product must display a price"));
    }

    /// <summary>Every product price must be parseable as a positive decimal.</summary>
    [Test]
    [Regression]
    [Description("Every product price must be parseable to a positive decimal amount.")]
    public void GetProductsList_AllProducts_HavePositiveNumericPrice()
    {
        _response.Products.Should().AllSatisfy(p =>
        {
            p.PriceAsDecimal.Should().HaveValue(
                because: $"price '{p.Price}' for product '{p.Name}' must be parseable to a decimal value");
            p.PriceAsDecimal!.Value.Should().BePositive(
                because: $"price '{p.Price}' for product '{p.Name}' must be a positive amount");
        });
    }

    /// <summary>Every product must have a non-empty brand.</summary>
    [Test]
    [Regression]
    [Description("Every product in the list must have a non-empty brand name.")]
    public void GetProductsList_AllProducts_HaveNonEmptyBrand()
    {
        _response.Products.Should().AllSatisfy(p =>
            p.Brand.Should().NotBeNullOrWhiteSpace(
                because: $"product '{p.Name}' (id={p.Id}) must have a brand attribution"));
    }

    /// <summary>Every product must have a category object with a non-empty category name.</summary>
    [Test]
    [Regression]
    [Description("Every product must have a populated category object.")]
    public void GetProductsList_AllProducts_HaveNonNullCategory()
    {
        _response.Products.Should().AllSatisfy(p =>
        {
            p.Category.Should().NotBeNull(
                because: $"product '{p.Name}' (id={p.Id}) must have a category object");
            p.Category!.Category.Should().NotBeNullOrWhiteSpace(
                because: $"the category name for product '{p.Name}' must not be empty");
        });
    }

    /// <summary>Product ids must be unique across the entire catalogue.</summary>
    [Test]
    [Regression]
    [Description("All product ids in the list must be unique.")]
    public void GetProductsList_AllProducts_HaveUniqueIds()
    {
        var ids = _response.Products.Select(p => p.Id).ToList();
        ids.Should().OnlyHaveUniqueItems(
            because: "the product catalogue must not contain duplicate product ids");
    }

    /// <summary>
    /// A product with the well-known first product id must exist with the expected name.
    /// </summary>
    [Test]
    [Regression]
    [Description("Product with the first known product id must exist with the expected name.")]
    public void GetProductsList_KnownProductId_ExistsWithExpectedName()
    {
        var firstProduct = _response.Products
            .FirstOrDefault(p => p.Id == TestConstants.Products.FirstProductId);

        firstProduct.Should().NotBeNull(
            because: $"product with id {TestConstants.Products.FirstProductId} must exist in the catalogue");

        firstProduct!.Name.Should().Be(
            TestConstants.Products.FirstProductName,
            because: $"product {TestConstants.Products.FirstProductId} must have the name " +
                     $"'{TestConstants.Products.FirstProductName}' as defined in TestConstants");
    }
}
