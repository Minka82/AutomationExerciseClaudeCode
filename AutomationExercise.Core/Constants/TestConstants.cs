namespace AutomationExercise.Constants;

/// <summary>
/// Stable reference data for automationexercise.com.
///
/// Rules:
///   - Every value here must be stable across test runs (not user-generated data).
///   - Values marked [ASSUMED] have NOT been verified against the live site
///     and MUST be confirmed during Step 0 inspection before use in tests.
///   - Values marked [VERIFIED] have been confirmed in Step 0.
///   - Do NOT put generated test data (emails, passwords) here – use UserBuilder + Bogus.
/// </summary>
public static class TestConstants
{
    // ── Site URLs ─────────────────────────────────────────────────────────────
    public static class Urls
    {
        // [ASSUMED] – verify during Step 0 that these paths exist and are stable
        public const string Home        = "/";
        public const string Login       = "/login";
        public const string Register    = "/login";   // Login and Register share the same page
        public const string Products    = "/products";
        public const string Cart        = "/view_cart";
        public const string Checkout    = "/checkout";
        public const string ContactUs   = "/contact_us";
        public const string Account     = "/account";
        public const string DeleteAccount = "/delete_account";

        // [VERIFIED 2026-12-03] – host of Google's cookie consent dialog, loaded by
        // adsbygoogle.js for EU visitors. Blocked in every test browser context (ContextFactory).
        public const string ConsentDialogHost = "fundingchoicesmessages.google.com";
    }

    // ── Products ──────────────────────────────────────────────────────────────
    public static class Products
    {
        // [ASSUMED] Product IDs – verify via GET /api/productsList in Step 0
        // and confirm they exist and are not seasonal/promotional products
        public const int FirstProductId  = 1;
        public const int SecondProductId = 2;

        // [ASSUMED] Product names corresponding to the IDs above
        // Must be verified to match the exact text returned by the API
        public const string FirstProductName  = "Blue Top";
        public const string SecondProductName = "Men Tshirt";

        // [ASSUMED] Minimum number of products expected on the listing page
        public const int MinimumProductCount = 10;

        // [VERIFIED 2026-12-03] A search term guaranteed to return at least one result
        // (14 results; the site matches the term in the product name or the category name)
        public const string SearchTermWithResults    = "top";

        // A search term guaranteed to return zero results (unlikely to match any product)
        public const string SearchTermWithNoResults  = "zzz_no_match_xqz";
    }

    // ── Categories ───────────────────────────────────────────────────────────
    public static class Categories
    {
        // [ASSUMED] – category names must match the exact text in the sidebar
        // on the /products page. Verify during Step 0 site inspection.

        public static class Women
        {
            public const string Name  = "Women";
            public const string Dress = "Dress";
            public const string Tops  = "Tops";
            public const string Saree = "Saree";
        }

        public static class Men
        {
            public const string Name     = "Men";
            public const string TShirts  = "T-Shirts";
            public const string Jeans    = "Jeans";
            public const string Casual   = "Casual";
        }

        public static class Kids
        {
            public const string Name      = "Kids";
            public const string Dress     = "Dress";
            public const string TopsShirts = "Tops & Shirts";
        }

        // Convenience: a single category name used in generic category filter tests
        // [ASSUMED] This sub-category must exist under its parent
        public const string TestCategory       = "Dress";
        public const string TestCategoryParent = "Women";
    }

    // ── Brands ───────────────────────────────────────────────────────────────
    public static class Brands
    {
        // [ASSUMED] – brand names must match the exact text in the Brands panel
        // on the /products page. Verify during Step 0 site inspection.
        public const string Polo              = "Polo";
        public const string HAndM             = "H&M";
        public const string Madame            = "Madame";
        public const string MastAndHarbour    = "Mast & Harbour";
        public const string Babyhug           = "Babyhug";
        public const string AllenSollyJunior  = "Allen Solly Junior";
        public const string KookieKids        = "Kookie Kids";
        public const string Biba              = "Biba";

        // Convenience: the brand used in generic brand filter tests
        public const string TestBrand = Polo;
    }

    // ── Account / Auth ────────────────────────────────────────────────────────
    public static class Account
    {
        // [ASSUMED] – verify the exact success / confirmation text shown after
        // registration and account deletion during Step 0 inspection.
        public const string RegisteredSuccessText    = "ACCOUNT CREATED!";
        public const string AccountDeletedText       = "ACCOUNT DELETED!";
        public const string LoggedInAsTextPrefix     = "Logged in as";

        // Valid title options accepted by the registration form
        public const string TitleMr  = "Mr";
        public const string TitleMrs = "Mrs";

        // A fixed country name used as default in UserBuilder
        public const string DefaultCountry = "United States";
    }

    // ── Contact Us form ───────────────────────────────────────────────────────
    public static class ContactForm
    {
        // [ASSUMED] – verify the exact success message text during Step 0
        public const string SuccessMessage = "Success! Your details have been submitted successfully.";

        // Subject used in contact form tests
        public const string TestSubject = "Test Automation Inquiry";
    }
}
