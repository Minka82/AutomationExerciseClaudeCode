using System.Text.Json;
using AutomationExercise.Constants;
using AutomationExercise.Models.Response;

namespace AutomationExercise.Helpers.Api;

/// <summary>
/// Typed HTTP wrapper for the automationexercise.com product and brand endpoints.
///
/// Endpoints covered:
///   GET  /api/productsList      – full product catalogue
///   POST /api/searchProduct     – filtered search results
///   GET  /api/brandsList        – brand catalogue
///
/// Design mirrors <see cref="AccountApiHelper"/>:
///   – Takes HttpClient via constructor (caller owns lifetime).
///   – All methods return strongly-typed response models.
///   – Deserialization errors surface as <see cref="InvalidOperationException"/>
///     with the raw JSON included so failures are self-diagnosing.
///
/// For raw HTTP method tests (405 verification), use the injected HttpClient directly
/// with <see cref="ApiRequestBuilder"/> in the test class.
/// </summary>
public sealed class ProductApiHelper
{
    private readonly HttpClient _client;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ProductApiHelper(HttpClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Products
    // ──────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Retrieves the full product list via GET /api/productsList.
    /// </summary>
    public async Task<ProductListResponse> GetProductsListAsync()
    {
        var request  = new ApiRequestBuilder().Get(ApiEndpoints.ProductsList).Build();
        var response = await _client.SendAsync(request);
        return await DeserializeAsync<ProductListResponse>(response, ApiEndpoints.ProductsList);
    }

    /// <summary>
    /// Searches for products via POST /api/searchProduct with a search term.
    /// </summary>
    /// <param name="searchTerm">Value sent in the "search_product" form field.</param>
    public async Task<ProductListResponse> SearchProductsAsync(string searchTerm)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(searchTerm);

        var request = new ApiRequestBuilder()
            .Post(ApiEndpoints.SearchProduct)
            .WithFormField("search_product", searchTerm)
            .Build();

        var response = await _client.SendAsync(request);
        return await DeserializeAsync<ProductListResponse>(response, ApiEndpoints.SearchProduct);
    }

    /// <summary>
    /// Posts to /api/searchProduct with an empty body (missing required parameter).
    /// Returns the raw <see cref="HttpResponseMessage"/> so tests can inspect
    /// both the HTTP status code and the response body for the 400 Bad Request case.
    /// </summary>
    public async Task<HttpResponseMessage> SearchProductsRawAsync(
        IReadOnlyDictionary<string, string>? formData = null)
    {
        var builder = new ApiRequestBuilder().Post(ApiEndpoints.SearchProduct);

        if (formData is not null)
            builder.WithFormData(formData);

        return await _client.SendAsync(builder.Build());
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Brands
    // ──────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Retrieves the full brand list via GET /api/brandsList.
    /// </summary>
    public async Task<BrandListResponse> GetBrandsListAsync()
    {
        var request  = new ApiRequestBuilder().Get(ApiEndpoints.BrandsList).Build();
        var response = await _client.SendAsync(request);
        return await DeserializeAsync<BrandListResponse>(response, ApiEndpoints.BrandsList);
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Private helpers
    // ──────────────────────────────────────────────────────────────────────────

    private static async Task<T> DeserializeAsync<T>(HttpResponseMessage response, string endpoint)
    {
        var json = await response.Content.ReadAsStringAsync();

        try
        {
            var result = JsonSerializer.Deserialize<T>(json, JsonOptions);
            return result
                ?? throw new InvalidOperationException(
                    $"Deserialization of response from '{endpoint}' returned null. " +
                    $"Raw JSON: {json}");
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException(
                $"Failed to deserialize response from '{endpoint}'. " +
                $"Raw JSON: {json}", ex);
        }
    }
}
