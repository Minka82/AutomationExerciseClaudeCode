using AutomationExercise.Attributes;
using AutomationExercise.Constants;
using AutomationExercise.Helpers.Api;
using AutomationExercise.Helpers.Base;
using AutomationExercise.Models.Request;
using FluentAssertions;
using NUnit.Framework;

namespace AutomationExercise.API.Tests.Tests.Products;

/// <summary>
/// Tests for POST /api/searchProduct.
///
/// Specification:
///   - Method: POST with form body { "search_product": "&lt;term&gt;" }
///   - Happy path: returns responseCode 200 + matching products array.
///   - Negative: omitting "search_product" must return responseCode 400
///     with message "Bad request, POST method must have a search_product in body".
///   - Method not allowed: GET /api/searchProduct must return responseCode 405.
/// </summary>
[TestFixture]
public sealed class SearchProductTests : BaseApiTest
{
    // ── Tests ─────────────────────────────────────────────────────────────────

    /// <summary>Happy path: known search term returns 200 with at least one result.</summary>
    [Test]
    [Smoke, Regression]
    [Description("POST /api/searchProduct with a valid term must return 200 and at least one product.")]
    public async Task SearchProduct_WithValidTerm_Returns200AndResults()
    {
        LogStep($"POST /api/searchProduct with term='{TestConstants.Products.SearchTermWithResults}'");
        var response = await ProductApi.SearchProductsAsync(TestConstants.Products.SearchTermWithResults);

        response.ResponseCode.Should().Be(200,
            because: "a valid POST /api/searchProduct request must return response code 200");

        response.Products.Should().NotBeEmpty(
            because: $"searching for '{TestConstants.Products.SearchTermWithResults}' must return at least one matching product");
    }

    /// <summary>
    /// All results must contain the search term in their name or their category name
    /// (case-insensitive). The site searches both: for "top" it also returns
    /// "Little Girls Mr. Panda Shirt" from the category "Tops &amp; Shirts" [VERIFIED 2026-12-03].
    /// </summary>
    [Test]
    [Regression]
    [Description("Every product returned by searchProduct must contain the search term in its name or category.")]
    public async Task SearchProduct_WithValidTerm_AllResultsContainTermInNameOrCategory()
    {
        var term     = TestConstants.Products.SearchTermWithResults;
        var response = await ProductApi.SearchProductsAsync(term);

        response.Products.Should().NotBeEmpty(
            because: "the search must return at least one product to verify term matching");

        response.Products.Should().AllSatisfy(p =>
            $"{p.Name} | {p.Category?.Category}".Should().ContainEquivalentOf(
                term,
                because: $"search result '{p.Name}' must contain '{term}' in its name or its category name"));
    }

    /// <summary>Search result products must have the same fields as the full product list.</summary>
    [Test]
    [Regression]
    [Description("Products returned by searchProduct must have all required fields populated.")]
    public async Task SearchProduct_WithValidTerm_ResultsHaveRequiredFields()
    {
        var response = await ProductApi.SearchProductsAsync(TestConstants.Products.SearchTermWithResults);

        response.Products.Should().AllSatisfy(p =>
        {
            p.Id.Should().BePositive(
                because: $"search result product '{p.Name}' must have a positive id");

            p.Name.Should().NotBeNullOrWhiteSpace(
                because: "every search result must have a non-empty name");

            p.Price.Should().NotBeNullOrWhiteSpace(
                because: "every search result must have a price");

            p.Brand.Should().NotBeNullOrWhiteSpace(
                because: "every search result must have a brand");

            p.Category.Should().NotBeNull(
                because: "every search result must have a category object");
        });
    }

    /// <summary>
    /// Negative: omitting the required "search_product" form field must return 400.
    /// </summary>
    [Test]
    [Regression]
    [Description("POST /api/searchProduct without the required body parameter must return response code 400.")]
    public async Task SearchProduct_WithMissingParameter_Returns400WithErrorMessage()
    {
        LogStep("POST /api/searchProduct with empty body (missing search_product)");

        // Use raw HTTP to send the request with no form fields
        var httpResponse = await ProductApi.SearchProductsRawAsync(
            SearchProductRequest.EmptyFormData());

        var json = await httpResponse.Content.ReadAsStringAsync();

        // The API returns a JSON body with responseCode 400 (not an HTTP 400 status)
        // We deserialize to a dynamic or check the raw JSON for the expected code.
        // Using string containment to avoid coupling to a model for this edge case.
        json.Should().Contain("400",
            because: "a missing required body parameter must cause the API to return response code 400");

        json.Should().ContainEquivalentOf(
            ErrorMessages.Api.SearchProductParamMissing,
            because: "the 400 error response must include the documented error message");
    }

    /// <summary>
    /// Method not allowed: GET /api/searchProduct must return 405.
    /// The endpoint only accepts POST.
    /// </summary>
    [Test]
    [Regression]
    [Description("GET /api/searchProduct must return response code 405 – the endpoint is POST-only.")]
    public async Task SearchProduct_WithGetMethod_Returns405()
    {
        LogStep("GET /api/searchProduct (wrong method)");
        var request  = new ApiRequestBuilder()
            .Get(ApiEndpoints.SearchProduct)
            .Build();

        var httpResponse = await Http.SendAsync(request);
        var json         = await httpResponse.Content.ReadAsStringAsync();

        json.Should().Contain("405",
            because: "sending a GET to a POST-only endpoint must return response code 405");

        json.Should().ContainEquivalentOf(
            ErrorMessages.Api.MethodNotAllowed,
            because: "the 405 response must include the documented 'method not supported' message");
    }
}
