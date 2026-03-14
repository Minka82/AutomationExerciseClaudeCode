using AutomationExercise.Attributes;
using AutomationExercise.Constants;
using AutomationExercise.Helpers.Api;
using AutomationExercise.Helpers.Base;
using FluentAssertions;
using NUnit.Framework;

namespace AutomationExercise.API.Tests.Tests.Products;

/// <summary>
/// Tests that verify unsupported HTTP methods are correctly rejected on
/// read-only catalogue endpoints (productsList, brandsList).
///
/// Specification:
///   - GET  /api/productsList  → 200  (allowed)
///   - POST /api/productsList  → 405  (not allowed)
///   - PUT  /api/productsList  → 405
///   - DELETE /api/productsList → 405
///   - GET  /api/brandsList    → 200  (allowed)
///   - POST /api/brandsList    → 405
///   - PUT  /api/brandsList    → 405
///   - DELETE /api/brandsList  → 405
///
/// The API returns the error in the JSON body (responseCode=405),
/// not necessarily as an HTTP 405 status code.
/// </summary>
[TestFixture]
public sealed class ProductsMethodTests : BaseApiTest
{
    // ── /api/productsList ─────────────────────────────────────────────────────

    [Test]
    [Regression]
    [Description("POST /api/productsList must return response code 405 – the endpoint is GET-only.")]
    public async Task ProductsList_Post_Returns405()
    {
        var json = await SendAndReadAsync(
            new ApiRequestBuilder().Post(ApiEndpoints.ProductsList));

        AssertMethodNotAllowed(json, "POST", ApiEndpoints.ProductsList);
    }

    [Test]
    [Regression]
    [Description("PUT /api/productsList must return response code 405 – the endpoint is GET-only.")]
    public async Task ProductsList_Put_Returns405()
    {
        var json = await SendAndReadAsync(
            new ApiRequestBuilder().Put(ApiEndpoints.ProductsList));

        AssertMethodNotAllowed(json, "PUT", ApiEndpoints.ProductsList);
    }

    [Test]
    [Regression]
    [Description("DELETE /api/productsList must return response code 405 – the endpoint is GET-only.")]
    public async Task ProductsList_Delete_Returns405()
    {
        var json = await SendAndReadAsync(
            new ApiRequestBuilder().Delete(ApiEndpoints.ProductsList));

        AssertMethodNotAllowed(json, "DELETE", ApiEndpoints.ProductsList);
    }

    // ── /api/brandsList ───────────────────────────────────────────────────────

    [Test]
    [Regression]
    [Description("POST /api/brandsList must return response code 405 – the endpoint is GET-only.")]
    public async Task BrandsList_Post_Returns405()
    {
        var json = await SendAndReadAsync(
            new ApiRequestBuilder().Post(ApiEndpoints.BrandsList));

        AssertMethodNotAllowed(json, "POST", ApiEndpoints.BrandsList);
    }

    [Test]
    [Regression]
    [Description("PUT /api/brandsList must return response code 405 – the endpoint is GET-only.")]
    public async Task BrandsList_Put_Returns405()
    {
        var json = await SendAndReadAsync(
            new ApiRequestBuilder().Put(ApiEndpoints.BrandsList));

        AssertMethodNotAllowed(json, "PUT", ApiEndpoints.BrandsList);
    }

    [Test]
    [Regression]
    [Description("DELETE /api/brandsList must return response code 405 – the endpoint is GET-only.")]
    public async Task BrandsList_Delete_Returns405()
    {
        var json = await SendAndReadAsync(
            new ApiRequestBuilder().Delete(ApiEndpoints.BrandsList));

        AssertMethodNotAllowed(json, "DELETE", ApiEndpoints.BrandsList);
    }

    // ── Private helpers ───────────────────────────────────────────────────────

    private async Task<string> SendAndReadAsync(ApiRequestBuilder builder)
    {
        var request  = builder.Build();
        var response = await Http.SendAsync(request);
        return await response.Content.ReadAsStringAsync();
    }

    private static void AssertMethodNotAllowed(string json, string method, string endpoint)
    {
        json.Should().Contain("405",
            because: $"sending {method} to the read-only endpoint '{endpoint}' must return response code 405");

        json.Should().ContainEquivalentOf(
            ErrorMessages.Api.MethodNotAllowed,
            because: $"the 405 response for {method} {endpoint} must include the documented 'method not supported' message");
    }
}
