namespace AutomationExercise.Constants;

/// <summary>
/// Expected error and validation messages shown by automationexercise.com.
///
/// ALL values are [ASSUMED] until Step 0 site inspection confirms them.
/// After Step 0, update the [ASSUMED] / [VERIFIED] annotation on each constant
/// and close the corresponding BUGS.md [MAINT] entry.
///
/// Usage in test assertions:
///   loginPage.GetErrorMessage()
///       .Should().Be(ErrorMessages.Login.InvalidCredentials,
///           because: "the site must show a specific error for wrong credentials");
/// </summary>
public static class ErrorMessages
{
    // ── Login errors ─────────────────────────────────────────────────────────
    public static class Login
    {
        // [VERIFIED 2026-12-03] – shown when email or password is wrong
        public const string InvalidCredentials = "Your email or password is incorrect!";

        // [ASSUMED] – shown when the email field is submitted empty
        public const string EmailRequired = "Please fill in this field.";

        // [ASSUMED] – shown when the password field is submitted empty
        public const string PasswordRequired = "Please fill in this field.";
    }

    // ── Registration errors ───────────────────────────────────────────────────
    public static class Registration
    {
        // [VERIFIED 2026-12-03] – shown when trying to register an email that already exists.
        // Differs from the API text (ErrorMessages.Api.EmailAlreadyExists) – keep them apart.
        public const string EmailAlreadyExists = "Email Address already exist!";

        // [ASSUMED] – shown when a required field is left empty on the signup form
        public const string NameRequired     = "Please fill in this field.";
        public const string EmailRequired    = "Please fill in this field.";
        public const string PasswordRequired = "Please fill in this field.";
    }

    // ── Cart / Checkout errors ───────────────────────────────────────────────
    public static class Cart
    {
        // [ASSUMED] – shown on the checkout page when the user is not logged in
        public const string LoginRequiredForCheckout = "Register / Login account to proceed on checkout.";
    }

    // ── API error messages ───────────────────────────────────────────────────
    public static class Api
    {
        // [ASSUMED] – returned by POST /api/searchProduct when search_product is missing
        public const string SearchProductParamMissing = "Bad request, search_product parameter is missing in POST request.";

        // [ASSUMED] – returned when a DELETE / PUT is sent to a GET-only endpoint
        public const string MethodNotAllowed = "This request method is not supported.";

        // [VERIFIED 2026-12-03] – returned by POST /api/createAccount when email already exists
        public const string EmailAlreadyExists = "Email already exists!";

        // [ASSUMED] – returned by GET /api/getUserDetailByEmail for an unknown email
        public const string UserNotFound = "Account not found with this email, try another email!";

        // [ASSUMED] – returned by POST /api/verifyLogin for wrong credentials
        public const string InvalidCredentials = "User not found!";
    }
}
