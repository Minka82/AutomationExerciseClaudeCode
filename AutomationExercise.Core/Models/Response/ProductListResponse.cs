using System.Text.Json.Serialization;

namespace AutomationExercise.Models.Response;

/// <summary>
/// Response from:
///   GET  /api/productsList      – full product catalog
///   POST /api/searchProduct     – search results (identical shape)
///
/// Both endpoints return the same JSON structure so one model serves both.
/// Use <see cref="HasProducts"/> before iterating to avoid null-reference errors.
/// </summary>
public sealed record ProductListResponse
{
    [JsonPropertyName("responseCode")]
    public int ResponseCode { get; init; }

    [JsonPropertyName("products")]
    public IReadOnlyList<ProductData> Products { get; init; } = [];

    public bool IsSuccess   => ResponseCode == 200;
    public bool HasProducts => Products.Count > 0;
}

/// <summary>
/// A single product entry in the product list.
/// </summary>
public sealed record ProductData
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Price as returned by the API, e.g. "Rs. 500".
    /// Use <see cref="PriceAsDecimal"/> for numeric comparisons.
    /// </summary>
    [JsonPropertyName("price")]
    public string Price { get; init; } = string.Empty;

    [JsonPropertyName("brand")]
    public string Brand { get; init; } = string.Empty;

    [JsonPropertyName("category")]
    public CategoryData? Category { get; init; }

    /// <summary>
    /// Extracts the numeric portion of the price string ("Rs. 500" → 500).
    /// Returns null if the price cannot be parsed (e.g. unexpected format).
    /// </summary>
    public decimal? PriceAsDecimal
    {
        get
        {
            // Strip any currency prefix and whitespace, then parse
            var cleaned = Price
                .Replace("Rs.", "", StringComparison.OrdinalIgnoreCase)
                .Trim();
            return decimal.TryParse(cleaned, out var value) ? value : null;
        }
    }
}

/// <summary>
/// The category object nested inside each product.
/// The API has an unusual double-nesting: { "usertype": { "usertype": "Women" }, "category": "Tops" }
/// </summary>
public sealed record CategoryData
{
    // Outer "usertype" key maps to an inner object that has its own "usertype" string key.
    // This is a quirk of the automationexercise.com API – not a mistake in this model.
    [JsonPropertyName("usertype")]
    public UserTypeWrapper? UserType { get; init; }

    [JsonPropertyName("category")]
    public string Category { get; init; } = string.Empty;

    /// <summary>Convenience: returns the actual user type string, e.g. "Women".</summary>
    public string UserTypeValue => UserType?.UserType ?? string.Empty;
}

/// <summary>
/// Inner wrapper for the user-type string due to the API's double-nesting.
/// JSON shape: { "usertype": "Women" }
/// </summary>
public sealed record UserTypeWrapper
{
    [JsonPropertyName("usertype")]
    public string UserType { get; init; } = string.Empty;
}
