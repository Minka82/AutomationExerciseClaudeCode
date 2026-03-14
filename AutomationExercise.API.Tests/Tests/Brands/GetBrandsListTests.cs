using AutomationExercise.Attributes;
using AutomationExercise.Constants;
using AutomationExercise.Helpers.Base;
using AutomationExercise.Models.Response;
using FluentAssertions;
using NUnit.Framework;

namespace AutomationExercise.API.Tests.Tests.Brands;

/// <summary>
/// Tests for GET /api/brandsList.
///
/// Specification:
///   - Method: GET (no body)
///   - Returns: responseCode 200 + brands array (id, brand)
///   - Every brand entry must have a positive id and a non-empty name.
///   - Known brand names (Polo, H&amp;M, etc.) must be present.
///
/// No authentication and no side effects – tests are read-only.
/// </summary>
[TestFixture]
public sealed class GetBrandsListTests : BaseApiTest
{
    private BrandListResponse _response = null!;

    protected override async Task OnSetUpAsync()
    {
        _response = await ProductApi.GetBrandsListAsync();
    }

    // ── Tests ─────────────────────────────────────────────────────────────────

    /// <summary>Response code must be 200.</summary>
    [Test]
    [Smoke, Regression]
    [Description("GET /api/brandsList must return response code 200.")]
    public void GetBrandsList_ResponseCode_Is200()
    {
        _response.ResponseCode.Should().Be(200,
            because: "a successful GET /api/brandsList request must return response code 200");
    }

    /// <summary>Response must contain at least one brand.</summary>
    [Test]
    [Smoke, Regression]
    [Description("GET /api/brandsList must return at least one brand entry.")]
    public void GetBrandsList_HasAtLeastOneBrand()
    {
        _response.Brands.Should().NotBeEmpty(
            because: "the brand catalogue must contain at least one brand");
    }

    /// <summary>Every brand must have a positive id.</summary>
    [Test]
    [Regression]
    [Description("Every brand entry must have a positive integer id.")]
    public void GetBrandsList_AllBrands_HavePositiveId()
    {
        _response.Brands.Should().AllSatisfy(b =>
            b.Id.Should().BePositive(
                because: $"every brand must have a positive unique id, but brand '{b.Brand}' has id={b.Id}"));
    }

    /// <summary>Every brand must have a non-empty name.</summary>
    [Test]
    [Regression]
    [Description("Every brand entry must have a non-empty brand name.")]
    public void GetBrandsList_AllBrands_HaveNonEmptyName()
    {
        _response.Brands.Should().AllSatisfy(b =>
            b.Brand.Should().NotBeNullOrWhiteSpace(
                because: "every brand in the catalogue must have a name"));
    }

    /// <summary>Brand ids must be unique across the entire list.</summary>
    [Test]
    [Regression]
    [Description("All brand ids must be unique in the list.")]
    public void GetBrandsList_AllBrands_HaveUniqueIds()
    {
        var ids = _response.Brands.Select(b => b.Id).ToList();
        ids.Should().OnlyHaveUniqueItems(
            because: "the brand catalogue must not contain duplicate brand ids");
    }

    /// <summary>Known brand names must all be present in the response.</summary>
    [Test]
    [Regression]
    [Description("All known brand names defined in TestConstants must appear in the brand list.")]
    public void GetBrandsList_ContainsAllKnownBrands()
    {
        var expectedBrands = new[]
        {
            TestConstants.Brands.Polo,
            TestConstants.Brands.HAndM,
            TestConstants.Brands.Madame,
            TestConstants.Brands.MastAndHarbour,
            TestConstants.Brands.Babyhug,
            TestConstants.Brands.AllenSollyJunior,
            TestConstants.Brands.KookieKids,
            TestConstants.Brands.Biba
        };

        foreach (var brand in expectedBrands)
        {
            _response.BrandNames.Should().Contain(brand,
                because: $"the brand '{brand}' is listed in TestConstants and must exist in GET /api/brandsList response");
        }
    }

    /// <summary>The BrandNames computed property must match the Brands collection.</summary>
    [Test]
    [Regression]
    [Description("The BrandNames computed property must expose the same names as the Brands collection.")]
    public void GetBrandsList_BrandNamesProperty_MatchesBrandsCollection()
    {
        var fromCollection  = _response.Brands.Select(b => b.Brand).OrderBy(x => x).ToList();
        var fromProperty    = _response.BrandNames.OrderBy(x => x).ToList();

        fromProperty.Should().BeEquivalentTo(fromCollection,
            because: "BrandListResponse.BrandNames must expose exactly the same names as the Brands array");
    }
}
