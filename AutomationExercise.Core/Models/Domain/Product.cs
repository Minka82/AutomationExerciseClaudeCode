using AutomationExercise.Models.Response;

namespace AutomationExercise.Models.Domain;

/// <summary>
/// Clean domain representation of a product.
/// Decoupled from HTTP response models – test assertions use this type,
/// not the raw <see cref="ProductData"/> which carries JSON artefacts.
///
/// Convert from API data: Product.FromApiData(productData)
/// </summary>
public sealed class Product
{
    public int     Id       { get; init; }
    public string  Name     { get; init; } = string.Empty;
    public decimal Price    { get; init; }
    public string  Brand    { get; init; } = string.Empty;

    /// <summary>Sub-category, e.g. "Tops", "Dress".</summary>
    public string  Category { get; init; } = string.Empty;

    /// <summary>User type the category belongs to, e.g. "Women", "Men", "Kids".</summary>
    public string  UserType { get; init; } = string.Empty;

    // ──────────────────────────────────────────────────────────────────────────
    // Factory
    // ──────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Converts a raw API product entry to a clean domain object.
    /// Parses the price string ("Rs. 500") to decimal.
    /// Falls back to 0 if the price format is unexpected – tests should assert
    /// that Price > 0 to catch API format changes early.
    /// </summary>
    public static Product FromApiData(ProductData data)
    {
        ArgumentNullException.ThrowIfNull(data);

        return new Product
        {
            Id       = data.Id,
            Name     = data.Name,
            Price    = data.PriceAsDecimal ?? 0m,
            Brand    = data.Brand,
            Category = data.Category?.Category   ?? string.Empty,
            UserType = data.Category?.UserTypeValue ?? string.Empty
        };
    }

    public override string ToString()
        => $"[{Id}] {Name} ({Brand}) – {UserType}/{Category} – Rs.{Price}";
}
