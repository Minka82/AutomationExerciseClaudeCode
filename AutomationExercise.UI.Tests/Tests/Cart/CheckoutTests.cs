using AutomationExercise.Attributes;
using AutomationExercise.Builders;
using AutomationExercise.Configuration;
using AutomationExercise.Constants;
using AutomationExercise.Helpers.Api;
using AutomationExercise.Helpers.Base;
using AutomationExercise.Models.Domain;
using AutomationExercise.Pages;
using FluentAssertions;
using NUnit.Framework;

namespace AutomationExercise.UI.Tests.Tests.Cart;

/// <summary>
/// Tests for the checkout flow (/checkout).
///
/// Two scenarios:
///   1. Guest checkout – user is redirected to login.
///   2. Logged-in checkout – full order placement including payment.
///
/// A shared test user is pre-created via the API and used in the authenticated tests.
/// The guest test runs without any authentication.
///
/// Architecture decisions:
///   - Authenticated tests use UseAuthenticatedContextAsync in OnSetUpAsync.
///   - Guest scenario uses the default unauthenticated context from BaseTest.
///   - The guest-checkout test is in a separate fixture to avoid the shared auth setup.
///   - All assertions use FluentAssertions with a .Because() clause.
/// </summary>

// ── Guest checkout (no authentication) ───────────────────────────────────────

[TestFixture]
public sealed class CheckoutGuestTests : BaseTest
{
    private ProductsPage  _productsPage  = null!;
    private CartPage      _cartPage      = null!;
    private CheckoutPage  _checkoutPage  = null!;

    protected override Task OnSetUpAsync()
    {
        _productsPage = new ProductsPage(Page,  Config.Test);
        _cartPage     = new CartPage(Page,      Config.Test);
        _checkoutPage = new CheckoutPage(Page,  Config.Test);
        return Task.CompletedTask;
    }

    /// <summary>
    /// A guest clicking "Proceed to Checkout" is shown a login prompt.
    /// </summary>
    [Test]
    [Smoke, Regression]
    [Description("A guest clicking 'Proceed to Checkout' must be shown a login/register prompt.")]
    public async Task Checkout_AsGuest_ShowsLoginPrompt()
    {
        LogStep("Add a product to the cart as a guest");
        await _productsPage.GoToAsync();
        await _productsPage.AddProductToCartAtIndexAsync(index: 0);
        await _productsPage.ViewCartFromModalAsync();

        LogStep("Click 'Proceed to Checkout'");
        await _cartPage.ProceedToCheckoutAsync();

        // The site shows a modal with a "Register / Login" link for guest users.
        // After clicking it the URL should contain /login.
        LogStep("Click 'Register / Login' in the checkout modal");
        await _cartPage.ClickLoginFromCheckoutModalAsync();

        LogStep("Assert: URL contains /login");
        _cartPage.GetCurrentUrl().Should().Contain(TestConstants.Urls.Login,
            because: "a guest who clicks 'Proceed to Checkout' must be redirected to the login page");
    }
}

// ── Authenticated checkout ────────────────────────────────────────────────────

[TestFixture]
public sealed class CheckoutAuthenticatedTests : BaseTest
{
    // ── Page objects ──────────────────────────────────────────────────────────

    private ProductsPage _productsPage = null!;
    private CartPage     _cartPage     = null!;
    private CheckoutPage _checkoutPage = null!;

    // ── Class-level shared user ───────────────────────────────────────────────

    private static User?             _sharedUser;
    private static AccountApiHelper? _classApiHelper;
    private static HttpClient?       _classHttpClient;

    // ── NUnit lifecycle ───────────────────────────────────────────────────────

    [OneTimeSetUp]
    public async Task ClassSetUpAsync()
    {
        var config = TestSettings.Load();

        _classHttpClient = new HttpClient
        {
            BaseAddress = new Uri(config.Api.BaseUrl),
            Timeout     = TimeSpan.FromSeconds(config.Api.TimeoutSeconds)
        };
        _classApiHelper = new AccountApiHelper(_classHttpClient);

        _sharedUser = new UserBuilder().Build();
        var response = await _classApiHelper.CreateAccountAsync(_sharedUser.ToApiRequest());

        if (!response.IsSuccess)
            Assert.Ignore($"[OneTimeSetUp] Could not create shared user via API: {response}. Tests skipped.");
    }

    [OneTimeTearDown]
    public async Task ClassTearDownAsync()
    {
        if (_sharedUser is not null && _classApiHelper is not null)
            await _classApiHelper.DeleteAccountAsync(_sharedUser.Email, _sharedUser.Password);

        _classHttpClient?.Dispose();
    }

    protected override async Task OnSetUpAsync()
    {
        _sharedUser.Should().NotBeNull(because: "shared user must be created in OneTimeSetUp");
        await UseAuthenticatedContextAsync(_sharedUser!.Email, _sharedUser.Password);

        _productsPage = new ProductsPage(Page, Config.Test);
        _cartPage     = new CartPage(Page,     Config.Test);
        _checkoutPage = new CheckoutPage(Page, Config.Test);
    }

    // ── Tests ─────────────────────────────────────────────────────────────────

    /// <summary>
    /// Proceeding to checkout as a logged-in user shows the order review page.
    /// </summary>
    [Test]
    [Smoke, Regression]
    [Description("A logged-in user clicking 'Proceed to Checkout' must see the order review page with address info.")]
    public async Task Checkout_AsLoggedInUser_ShowsOrderReviewPage()
    {
        LogStep("Add a product and proceed to checkout");
        await _productsPage.GoToAsync();
        await _productsPage.AddProductToCartAtIndexAsync(index: 0);
        await _productsPage.ViewCartFromModalAsync();
        await _cartPage.ProceedToCheckoutAsync();

        LogStep("Assert: URL is the checkout page");
        _checkoutPage.GetCurrentUrl().Should().Contain(TestConstants.Urls.Checkout,
            because: "a logged-in user must be taken directly to the checkout order review page");
    }

    /// <summary>
    /// The delivery address shown at checkout matches the registered address.
    /// </summary>
    [Test]
    [Regression]
    [Description("The delivery address shown at checkout must contain the user's registered first name.")]
    public async Task Checkout_DeliveryAddress_ShowsRegisteredUserName()
    {
        await _productsPage.GoToAsync();
        await _productsPage.AddProductToCartAtIndexAsync(index: 0);
        await _productsPage.ViewCartFromModalAsync();
        await _cartPage.ProceedToCheckoutAsync();

        var deliveryFirstName = await _checkoutPage.GetDeliveryFirstNameAsync();
        deliveryFirstName.Should().ContainEquivalentOf(
            _sharedUser!.FirstName,
            because: "the checkout page must display the first name from the user's registered address");
    }

    /// <summary>
    /// Full end-to-end order placement: add product → checkout → pay → confirm.
    /// </summary>
    [Test]
    [Smoke, Regression]
    [Description("A logged-in user can place an order end-to-end and must see the order confirmation.")]
    public async Task PlaceOrder_WithValidCardDetails_ShowsOrderConfirmation()
    {
        LogStep("Add a product to cart");
        await _productsPage.GoToAsync();
        await _productsPage.AddProductToCartAtIndexAsync(index: 0);
        await _productsPage.ViewCartFromModalAsync();

        LogStep("Proceed to checkout");
        await _cartPage.ProceedToCheckoutAsync();

        LogStep("Place the order");
        await _checkoutPage.PlaceOrderAsync();

        LogStep("Fill payment form and confirm");
        var confirmation = await _checkoutPage.PayAndConfirmAsync();

        LogStep("Assert: order confirmation heading is shown");
        confirmation.Should().NotBeNullOrWhiteSpace(
            because: "a successfully placed order must show the order confirmation message");

        var isSuccess = await _checkoutPage.IsOrderSuccessVisibleAsync();
        isSuccess.Should().BeTrue(
            because: "after completing payment the order success element must be visible on the page");
    }
}
