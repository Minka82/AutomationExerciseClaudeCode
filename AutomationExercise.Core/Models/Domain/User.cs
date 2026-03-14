using AutomationExercise.Models.Request;

namespace AutomationExercise.Models.Domain;

/// <summary>
/// Clean domain representation of a user.
/// Used in test assertions and as the output type of <see cref="Builders.UserBuilder"/>.
/// Decoupled from HTTP request/response models.
///
/// Workflow:
///   1. Build:   var user = new UserBuilder().Build();
///   2. Create:  await accountApiHelper.CreateAccountAsync(user.ToApiRequest());
///   3. Cleanup: RegisterForCleanup(user.Email, user.Password);
///   4. Assert:  on UI or API that the user exists/can log in.
/// </summary>
public sealed class User
{
    // ── Identity ──────────────────────────────────────────────────────────────
    public string Title     { get; init; } = "Mr";
    public string FirstName { get; init; } = string.Empty;
    public string LastName  { get; init; } = string.Empty;

    /// <summary>Combined full name sent to the API as the "name" field.</summary>
    public string FullName => $"{FirstName} {LastName}".Trim();

    // ── Credentials ───────────────────────────────────────────────────────────
    public string Email    { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;

    // ── Demographics ──────────────────────────────────────────────────────────
    public string BirthDate  { get; init; } = "1";
    public string BirthMonth { get; init; } = "January";
    public string BirthYear  { get; init; } = "1990";

    // ── Address ───────────────────────────────────────────────────────────────
    public string Company      { get; init; } = string.Empty;
    public string Address1     { get; init; } = string.Empty;
    public string Address2     { get; init; } = string.Empty;
    public string Country      { get; init; } = "United States";
    public string ZipCode      { get; init; } = string.Empty;
    public string State        { get; init; } = string.Empty;
    public string City         { get; init; } = string.Empty;
    public string MobileNumber { get; init; } = string.Empty;

    // ──────────────────────────────────────────────────────────────────────────
    // Conversion
    // ──────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Converts this domain user to the HTTP request model for POST /api/createAccount.
    /// </summary>
    public CreateUserRequest ToApiRequest() => new()
    {
        Title        = Title,
        Name         = FullName,
        Email        = Email,
        Password     = Password,
        FirstName    = FirstName,
        LastName     = LastName,
        BirthDate    = BirthDate,
        BirthMonth   = BirthMonth,
        BirthYear    = BirthYear,
        Company      = Company,
        Address1     = Address1,
        Address2     = Address2,
        Country      = Country,
        ZipCode      = ZipCode,
        State        = State,
        City         = City,
        MobileNumber = MobileNumber
    };

    public override string ToString() => $"{FullName} <{Email}>";
}
