using System.Text.Json.Serialization;

namespace AutomationExercise.Models.Response;

/// <summary>
/// Response from GET /api/brandsList.
/// Example: { "responseCode": 200, "brands": [ { "id": 1, "brand": "Polo" } ] }
/// </summary>
public sealed record BrandListResponse
{
    [JsonPropertyName("responseCode")]
    public int ResponseCode { get; init; }

    [JsonPropertyName("brands")]
    public IReadOnlyList<BrandData> Brands { get; init; } = [];

    public bool IsSuccess => ResponseCode == 200;
    public bool HasBrands => Brands.Count > 0;

    /// <summary>
    /// Returns the brand names as a flat list for easy assertion.
    /// Example: response.BrandNames.Should().Contain("Polo");
    /// </summary>
    public IEnumerable<string> BrandNames => Brands.Select(b => b.Brand);
}

/// <summary>A single brand entry in the brand list.</summary>
public sealed record BrandData
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("brand")]
    public string Brand { get; init; } = string.Empty;
}
