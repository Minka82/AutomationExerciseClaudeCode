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
/// Tests for the shopping cart (/view_cart).
///
/// Adding items to cart and verifying cart state requires an authenticated session –
/// guest carts on automationexercise.com are not persisted across page loads.
///
/// A shared test user is created via the API in [OneTimeSetUp] and used throughout
/// this fixture.  Each test that modifies the cart uses its own auth context
/// (provided by UseAuthenticatedContextAsync) to guarantee isolation.
///
/// Architecture decisions:
///   - Auth context is created per-test via UseAuthenticatedContextAsync.
///   - Products are added from the listing page (not by URL manipulation).
///   - All assertions use FluentAssertions with a .Because() clause.
/// </summary>
[TestFixture]
public sealed class CartTests : BaseTest
{
    // ── Page objects ──────────────────────────────────────────────────────────

    private ProductsPage _productsPage = null!;
    private CartPage     _cartPage     = null!;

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

        // Inject an authenticated context so every test in this fixture starts logged in.
        await UseAuthenticatedContextAsync(_sharedUser!.Email, _sharedUser.Password);

        _productsPage = new ProductsPage(Page, Config.Test);
        _cartPage     = new CartPage(Page,     Config.Test);
    }

    // ── Tests ─────────────────────────────────────────────────────────────────

    /// <summary>
    /// Adding a product to the cart from the listing page makes it appear in the cart.
    /// </summary>
    [Test]
    [Smoke, Regression]
    [Description("Adding the first product from the listing must create one item in the cart.")]
    public async Task AddProduct_FromListing_AppearsInCart()
    {
        LogStep("Navigate to products listing");
        await _productsPage.GoToAsync();

        LogStep("Add the first product to cart and click Continue Shopping");
        await _productsPage.AddProductToCartAtIndexAsync(index: 0);
        await _productsPage.ContinueShoppingAsync();

        LogStep("Navigate to cart page");
        await _cartPage.GoToAsync();

        LogStep("Assert: cart contains exactly one item");
        var count = await _cartPage.GetCartItemCountAsync();
        count.Should().Be(1,
            because: "adding one product to an empty cart must result in exactly one cart item");
    }

    /// <summary>
    /// Adding two different products results in two items in the cart.
    /// </summary>
    [Test]
    [Regression]
    [Description("Adding two different products must result in two distinct items in the cart.")]
    public async Task AddTwoProducts_FromListing_BothAppearInCart()
    {
        await _productsPage.GoToAsync();

        LogStep("Add first product, continue shopping");
        await _productsPage.AddProductToCartAtIndexAsync(index: 0);
        await _productsPage.ContinueShoppingAsync();

        LogStep("Add second product, continue shopping");
        await _productsPage.AddProductToCartAtIndexAsync(index: 1);
        await _productsPage.ContinueShoppingAsync();

        await _cartPage.GoToAsync();

        var count = await _cartPage.GetCartItemCountAsync();
        count.Should().Be(2,
            because: "adding two different products to an empty cart must result in two cart items");
    }

    /// <summary>
    /// The product name shown in the cart matches the name on the listing page.
    /// </summary>
    [Test]
    [Regression]
    [Description("The product name shown in the cart must match the name on the listing page.")]
    public async Task AddProduct_FromListing_CartShowsCorrectProductName()
    {
        await _productsPage.GoToAsync();

        // Capture the name from the listing before adding to cart
        var names = await _productsPage.GetProductNamesAsync();
        names.Should().NotBeEmpty(because: "the listing must show at least one product to add");
        var expectedName = names[0];

        await _productsPage.AddProductToCartAtIndexAsync(index: 0);
        await _productsPage.ContinueShoppingAsync();

        await _cartPage.GoToAsync();
        var cartNames = await _cartPage.GetCartProductNamesAsync();

        cartNames.Should().ContainSingle(
            because: "only one product was added, so the cart should have exactly one item")
            .Which.Should().ContainEquivalentOf(expectedName,
                because: "the cart must display the same product name shown on the listing page");
    }

    /// <summary>
    /// Removing a product from the cart leaves the cart empty.
    /// </summary>
    [Test]
    [Regression]
    [Description("Removing the only product from the cart must result in an empty cart.")]
    public async Task RemoveProduct_FromCart_CartBecomesEmpty()
    {
        // Set up: add one product first
        await _productsPage.GoToAsync();
        await _productsPage.AddProductToCartAtIndexAsync(index: 0);
        await _productsPage.ContinueShoppingAsync();

        await _cartPage.GoToAsync();
        var countBefore = await _cartPage.GetCartItemCountAsync();
        countBefore.Should().Be(1,
            because: "the test pre-condition requires exactly one item in the cart before removal");

        LogStep("Remove the item at index 0");
        await _cartPage.RemoveItemAtIndexAsync(index: 0);

        var countAfter = await _cartPage.GetCartItemCountAsync();
        countAfter.Should().Be(0,
            because: "removing the only item from the cart must leave the cart empty");
    }

    /// <summary>
    /// Adding a product via the "View Cart" modal button navigates directly to the cart.
    /// </summary>
    [Test]
    [Regression]
    [Description("Clicking 'View Cart' in the add-to-cart modal must navigate directly to the cart page.")]
    public async Task AddProduct_ThenViewCart_NavigatesToCartPage()
    {
        await _productsPage.GoToAsync();
        await _productsPage.AddProductToCartAtIndexAsync(index: 0);

        LogStep("Click 'View Cart' in the add-to-cart modal");
        await _productsPage.ViewCartFromModalAsync();

        LogStep("Assert: URL is the cart page");
        _cartPage.GetCurrentUrl().Should().Contain(TestConstants.Urls.Cart,
            because: "clicking 'View Cart' must navigate directly to the /view_cart page");

        var count = await _cartPage.GetCartItemCountAsync();
        count.Should().BeGreaterThan(0,
            because: "the cart must contain the product that was just added");
    }
}
