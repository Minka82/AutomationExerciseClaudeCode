using AutomationExercise.Constants;
using AutomationExercise.Models.Domain;
using Bogus;

namespace AutomationExercise.Builders;

/// <summary>
/// Fluent builder for <see cref="User"/> domain objects with Bogus-generated test data.
///
/// Key design decisions:
///   - Each builder instance creates its own <see cref="Faker"/> (not shared) so parallel
///     tests do not interfere with each other's data generation.
///   - Email is always unique per Build() call: user_{Guid}@test.com
///     This guarantees no email collisions even across parallel test workers.
///   - All fields have sensible defaults so tests only override what they care about.
///   - Returns <see cref="User"/> (domain type), not the HTTP request model.
///     Call user.ToApiRequest() to get the HTTP payload.
///
/// Usage – minimal (all defaults):
///   var user = new UserBuilder().Build();
///
/// Usage – override specific fields:
///   var user = new UserBuilder()
///       .WithTitle("Mrs")
///       .WithCountry("Canada")
///       .Build();
///
/// Usage – with cleanup registration:
///   var (user, email, password) = new UserBuilder().BuildWithCredentials();
///   RegisterForCleanup(email, password);
///
/// Usage – negative test with duplicate email:
///   var existing = new UserBuilder().Build();
///   var duplicate = new UserBuilder().WithDuplicateEmailOf(existing).Build();
/// </summary>
public sealed class UserBuilder
{
    // One Faker per builder instance – Bogus Faker is NOT thread-safe when shared
    private readonly Faker _faker = new("en");

    // Field backing stores – all populated with defaults in the constructor
    private string _title;
    private string _firstName;
    private string _lastName;
    private string _email;
    private string _password;
    private string _birthDate;
    private string _birthMonth;
    private string _birthYear;
    private string _company;
    private string _address1;
    private string _address2;
    private string _country;
    private string _zipCode;
    private string _state;
    private string _city;
    private string _mobileNumber;

    public UserBuilder()
    {
        _title       = _faker.PickRandom(TestConstants.Account.TitleMr, TestConstants.Account.TitleMrs);
        _firstName   = _faker.Name.FirstName();
        _lastName    = _faker.Name.LastName();

        // Unique email – Guid guarantees no collision across parallel test workers
        _email       = $"user_{Guid.NewGuid():N}@test.com";

        // Password satisfies common requirements: uppercase, lowercase, digit, special char
        _password    = $"Test@{_faker.Internet.Password(length: 8)}1";

        _birthDate   = _faker.Random.Number(1, 28).ToString();
        _birthMonth  = _faker.Date.Month();
        _birthYear   = _faker.Random.Number(1970, 2000).ToString();

        _company     = _faker.Company.CompanyName();
        _address1    = _faker.Address.StreetAddress();
        _address2    = _faker.Address.SecondaryAddress();
        _country     = TestConstants.Account.DefaultCountry;
        _zipCode     = _faker.Address.ZipCode();
        _state       = _faker.Address.State();
        _city        = _faker.Address.City();
        _mobileNumber = _faker.Phone.PhoneNumber("##########");
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Identity overrides
    // ──────────────────────────────────────────────────────────────────────────

    public UserBuilder WithTitle(string title)         { _title     = title;     return this; }
    public UserBuilder WithFirstName(string firstName) { _firstName = firstName; return this; }
    public UserBuilder WithLastName(string lastName)   { _lastName  = lastName;  return this; }

    // ──────────────────────────────────────────────────────────────────────────
    // Credentials overrides
    // ──────────────────────────────────────────────────────────────────────────

    public UserBuilder WithEmail(string email)       { _email    = email;    return this; }
    public UserBuilder WithPassword(string password) { _password = password; return this; }

    /// <summary>
    /// Sets the email to match <paramref name="existingUser"/>.
    /// Use this when building a user for a "duplicate email" negative test.
    /// </summary>
    public UserBuilder WithDuplicateEmailOf(User existingUser)
    {
        ArgumentNullException.ThrowIfNull(existingUser);
        _email = existingUser.Email;
        return this;
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Address overrides
    // ──────────────────────────────────────────────────────────────────────────

    public UserBuilder WithCountry(string country) { _country = country; return this; }
    public UserBuilder WithCity(string city)       { _city    = city;    return this; }
    public UserBuilder WithState(string state)     { _state   = state;   return this; }
    public UserBuilder WithZipCode(string zipCode) { _zipCode = zipCode; return this; }

    // ──────────────────────────────────────────────────────────────────────────
    // Build
    // ──────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Builds a <see cref="User"/> domain object with all accumulated settings.
    /// Call .ToApiRequest() on the result to get the HTTP payload.
    /// </summary>
    public User Build() => new()
    {
        Title        = _title,
        FirstName    = _firstName,
        LastName     = _lastName,
        Email        = _email,
        Password     = _password,
        BirthDate    = _birthDate,
        BirthMonth   = _birthMonth,
        BirthYear    = _birthYear,
        Company      = _company,
        Address1     = _address1,
        Address2     = _address2,
        Country      = _country,
        ZipCode      = _zipCode,
        State        = _state,
        City         = _city,
        MobileNumber = _mobileNumber
    };

    /// <summary>
    /// Builds the user and returns a tuple containing the <see cref="User"/>,
    /// email, and password – ready for direct use with <c>RegisterForCleanup(email, password)</c>.
    ///
    /// Example:
    ///   var (user, email, password) = new UserBuilder().BuildWithCredentials();
    ///   await accountApi.CreateAccountAsync(user.ToApiRequest());
    ///   RegisterForCleanup(email, password);
    /// </summary>
    public (User User, string Email, string Password) BuildWithCredentials()
    {
        var user = Build();
        return (user, user.Email, user.Password);
    }
}
