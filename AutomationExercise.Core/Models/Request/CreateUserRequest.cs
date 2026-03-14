namespace AutomationExercise.Models.Request;

/// <summary>
/// All fields required or accepted by POST /api/createAccount on automationexercise.com.
/// Sent as application/x-www-form-urlencoded.
///
/// Required: Name, Email, Password.
/// Optional: all others – defaults are provided so tests only need to set what they care about.
///
/// Do not instantiate directly – use UserBuilder for fluent construction with Bogus-generated data.
/// </summary>
public sealed class CreateUserRequest
{
    // ── Required fields ──────────────────────────────────────────────────────
    public string Name     { get; init; } = string.Empty;
    public string Email    { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;

    // ── Optional demographic fields ───────────────────────────────────────────
    /// <summary>"Mr" or "Mrs"</summary>
    public string Title      { get; init; } = "Mr";
    public string BirthDate  { get; init; } = "1";
    public string BirthMonth { get; init; } = "January";
    public string BirthYear  { get; init; } = "1990";

    // ── Optional address fields ───────────────────────────────────────────────
    public string FirstName    { get; init; } = string.Empty;
    public string LastName     { get; init; } = string.Empty;
    public string Company      { get; init; } = string.Empty;
    public string Address1     { get; init; } = string.Empty;
    public string Address2     { get; init; } = string.Empty;
    public string Country      { get; init; } = "United States";
    public string ZipCode      { get; init; } = string.Empty;
    public string State        { get; init; } = string.Empty;
    public string City         { get; init; } = string.Empty;
    public string MobileNumber { get; init; } = string.Empty;

    /// <summary>
    /// Converts the request to form-encoded key-value pairs
    /// exactly as the automationexercise.com API expects them.
    /// </summary>
    public IReadOnlyDictionary<string, string> ToFormData() =>
        new Dictionary<string, string>
        {
            ["name"]          = Name,
            ["email"]         = Email,
            ["password"]      = Password,
            ["title"]         = Title,
            ["birth_date"]    = BirthDate,
            ["birth_month"]   = BirthMonth,
            ["birth_year"]    = BirthYear,
            ["firstname"]     = FirstName,
            ["lastname"]      = LastName,
            ["company"]       = Company,
            ["address1"]      = Address1,
            ["address2"]      = Address2,
            ["country"]       = Country,
            ["zipcode"]       = ZipCode,
            ["state"]         = State,
            ["city"]          = City,
            ["mobile_number"] = MobileNumber
        };
}
