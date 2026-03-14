namespace AutomationExercise.Models.Request;

/// <summary>
/// Request body for POST /api/searchProduct.
/// Sent as application/x-www-form-urlencoded.
///
/// The API returns 400 if search_product is missing from the body –
/// that is intentionally tested in POST search without required param → verify 400.
/// </summary>
public sealed class SearchProductRequest
{
    /// <summary>
    /// The search term. Maps to the "search_product" form field.
    /// Must not be null or empty for a valid request.
    /// </summary>
    public string SearchProduct { get; init; } = string.Empty;

    /// <summary>
    /// Converts to form-encoded key-value pairs for HttpClient.
    /// </summary>
    public IReadOnlyDictionary<string, string> ToFormData() =>
        new Dictionary<string, string>
        {
            ["search_product"] = SearchProduct
        };

    /// <summary>
    /// Creates a request with a deliberately missing parameter.
    /// Use this only in negative tests that verify the API returns HTTP 400.
    /// </summary>
    public static IReadOnlyDictionary<string, string> EmptyFormData() =>
        new Dictionary<string, string>();
}
