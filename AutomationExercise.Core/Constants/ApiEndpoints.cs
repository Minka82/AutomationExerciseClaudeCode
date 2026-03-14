namespace AutomationExercise.Constants;

/// <summary>
/// All API endpoint paths for automationexercise.com.
/// Always use these constants – never hardcode paths in helpers or test classes.
///
/// Base URL is loaded from TestSettings.Api.BaseUrl (appsettings.json).
/// </summary>
public static class ApiEndpoints
{
    // ── Product endpoints ─────────────────────────────────────────────────────
    /// <summary>GET – returns full product list.</summary>
    public const string ProductsList = "/api/productsList";

    /// <summary>POST – searches products by search_product param.</summary>
    public const string SearchProduct = "/api/searchProduct";

    // ── Brand endpoints ───────────────────────────────────────────────────────
    /// <summary>GET – returns full brand list.</summary>
    public const string BrandsList = "/api/brandsList";

    // ── Account endpoints ─────────────────────────────────────────────────────
    /// <summary>POST – creates a new user account.</summary>
    public const string CreateAccount = "/api/createAccount";

    /// <summary>DELETE – deletes an existing user account.</summary>
    public const string DeleteAccount = "/api/deleteAccount";

    /// <summary>PUT – updates user account details.</summary>
    public const string UpdateAccount = "/api/updateAccount";

    /// <summary>POST – verifies login credentials.</summary>
    public const string VerifyLogin = "/api/verifyLogin";

    /// <summary>GET – returns user detail by email query param.</summary>
    public const string GetUserDetailByEmail = "/api/getUserDetailByEmail";
}
