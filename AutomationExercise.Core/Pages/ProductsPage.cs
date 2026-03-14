using AutomationExercise.Configuration;
using AutomationExercise.Constants;
using AutomationExercise.Helpers.Base;
using AutomationExercise.Helpers.Logging;
using Microsoft.Playwright;

namespace AutomationExercise.Pages;

/// <summary>
/// Page Object for the Products listing page (/products).
///
/// Responsibilities:
///   - Search products by keyword
///   - Filter by category (sidebar)
///   - Filter by brand (sidebar)
///   - Read product cards (name, price)
///   - Add product to cart from listing
///   - Navigate to product detail page
///
/// Architecture rules:
///   - NO assertions – assertions live in test classes only.
///   - All selectors use data-qa > ARIA > id > attribute priority. No CSS classes.
/// </summary>
public sealed class ProductsPage : BasePage
{
    // ── Selectors ─────────────────────────────────────────────────────────────
    // [ASSUMED] – verify all selectors in Step 0. See BUGS.md MAINT-014.

    // Search
    private const string SearchInput       = "[data-qa='search-product']";
    private const string SearchSubmitBtn   = "[data-qa='submit-search']";

    // Product cards – each product appears in a container with a specific structure.
    // Selecting all product cards on the page:
    // [ASSUMED] – using data-qa or a stable attribute if available; fallback to item structure.
    private const string ProductCardList   = ".product-image-wrapper";   // scoped below
    private const string ProductNameInCard = "p";                         // first <p> in card

    // "View Product" link within a card – navigates to product detail page
    // [ASSUMED] – href contains /product_details/
    private const string ViewProductLink   = "a[href*='/product_details/']";

    // "Add to cart" overlay button within a card
    // [ASSUMED]
    private const string AddToCartOverlay  = "[data-qa='add-to-cart']";

    // Modal shown after adding to cart
    // [ASSUMED]
    private const string AddedToCartModal  = "[data-qa='modal-add-to-cart']";
    private const string ContinueShoppingBtn = "[data-qa='continue-shopping']";
    private const string ViewCartBtn       = "[data-qa='view-cart']";

    // Sidebar category links – parameterised in method below
    // [ASSUMED]
    private const string CategorySidebarLink = "a[href*='/category_products/']";

    // Sidebar brand links
    // [ASSUMED]
    private const string BrandSidebarLink  = "a[href*='/brand_products/']";

    // ── Constructor ───────────────────────────────────────────────────────────

    public ProductsPage(IPage page, TestSuiteSettings settings) : base(page, settings) { }

    // ── Navigation ────────────────────────────────────────────────────────────

    /// <summary>Navigates directly to the products page.</summary>
    public async Task GoToAsync()
    {
        TestLogger.Step("Navigate to Products page");
        await NavigateToAsync(TestConstants.Urls.Products);
    }

    // ── Search ────────────────────────────────────────────────────────────────

    /// <summary>
    /// Types a search term and submits the search form.
    /// Does NOT assert results – callers verify count/names.
    /// </summary>
    public async Task SearchAsync(string searchTerm)
    {
        TestLogger.Step($"Search products for: '{searchTerm}'");

        TestLogger.Action(SearchInput, "fill", searchTerm);
        await FillAsync(SearchInput, searchTerm);

        TestLogger.Action(SearchSubmitBtn, "click", null);
        await ScrollAndClickAsync(SearchSubmitBtn);
        await WaitForLoadAsync();
    }

    // ── Product count & names ─────────────────────────────────────────────────

    /// <summary>
    /// Returns the number of product cards currently visible on the page.
    /// </summary>
    public async Task<int> GetProductCountAsync()
    {
        var cards = Page.Locator(ProductCardList);
        return await cards.CountAsync();
    }

    /// <summary>
    /// Returns a list of all product names visible on the page.
    /// </summary>
    public async Task<IReadOnlyList<string>> GetProductNamesAsync()
    {
        var cards = Page.Locator(ProductCardList);
        var count = await cards.CountAsync();
        var names = new List<string>(count);

        for (var i = 0; i < count; i++)
        {
            var name = await cards.Nth(i).Locator(ProductNameInCard).InnerTextAsync();
            names.Add(name.Trim());
        }

        return names;
    }

    // ── Navigation to detail ──────────────────────────────────────────────────

    /// <summary>
    /// Clicks the "View Product" link for the product at the given 0-based index.
    /// Navigates to the product detail page.
    /// </summary>
    public async Task ViewProductAtIndexAsync(int index)
    {
        TestLogger.Step($"View product at index {index}");
        var cards = Page.Locator(ProductCardList);
        var link  = cards.Nth(index).Locator(ViewProductLink);
        await link.ScrollIntoViewIfNeededAsync();
        await link.ClickAsync();
        await WaitForLoadAsync();
    }

    /// <summary>
    /// Clicks the "View Product" link for the first product whose name contains
    /// <paramref name="productName"/> (case-insensitive).
    /// </summary>
    public async Task ViewProductByNameAsync(string productName)
    {
        TestLogger.Step($"View product by name: '{productName}'");

        // Navigate via the href that contains /product_details/ after scoping to a
        // card whose inner text contains the product name.
        var card = Page.Locator(ProductCardList)
                       .Filter(new LocatorFilterOptions
                       {
                           HasText = productName
                       })
                       .First;

        var link = card.Locator(ViewProductLink);
        await link.ScrollIntoViewIfNeededAsync();
        await link.ClickAsync();
        await WaitForLoadAsync();
    }

    // ── Add to cart from listing ──────────────────────────────────────────────

    /// <summary>
    /// Hovers over the product card at the given 0-based index and clicks "Add to Cart".
    /// </summary>
    public async Task AddProductToCartAtIndexAsync(int index)
    {
        TestLogger.Step($"Add product at index {index} to cart from listing");

        var card = Page.Locator(ProductCardList).Nth(index);
        await card.HoverAsync();

        var addBtn = card.Locator(AddToCartOverlay);
        await addBtn.WaitForAsync(new LocatorWaitForOptions
        {
            State   = WaitForSelectorState.Visible,
            Timeout = Settings.DefaultTimeoutMs
        });
        await addBtn.ClickAsync();
    }

    /// <summary>
    /// After "Add to Cart" shows the modal, clicks "Continue Shopping".
    /// </summary>
    public async Task ContinueShoppingAsync()
    {
        TestLogger.Action(ContinueShoppingBtn, "click", null);
        await ScrollAndClickAsync(ContinueShoppingBtn);
    }

    /// <summary>
    /// After "Add to Cart" shows the modal, clicks "View Cart".
    /// </summary>
    public async Task ViewCartFromModalAsync()
    {
        TestLogger.Action(ViewCartBtn, "click", null);
        await ScrollAndClickAsync(ViewCartBtn);
        await WaitForLoadAsync();
    }

    // ── Category filter ───────────────────────────────────────────────────────

    /// <summary>
    /// Clicks the sidebar link for the given category name.
    /// Example: "Women", "Men", "Kids".
    /// </summary>
    public async Task FilterByCategoryAsync(string categoryName)
    {
        TestLogger.Step($"Filter by category: '{categoryName}'");

        // Category links in sidebar contain the category name as visible text.
        var link = Page.Locator(CategorySidebarLink)
                       .Filter(new LocatorFilterOptions { HasText = categoryName })
                       .First;

        await link.ScrollIntoViewIfNeededAsync();
        await link.ClickAsync();
        await WaitForLoadAsync();
    }

    /// <summary>
    /// Clicks the sidebar sub-category link (e.g. "Dress" under "Women").
    /// </summary>
    public async Task FilterBySubCategoryAsync(string subCategoryName)
    {
        TestLogger.Step($"Filter by sub-category: '{subCategoryName}'");

        var link = Page.Locator(CategorySidebarLink)
                       .Filter(new LocatorFilterOptions { HasText = subCategoryName })
                       .First;

        await link.ScrollIntoViewIfNeededAsync();
        await link.ClickAsync();
        await WaitForLoadAsync();
    }

    // ── Brand filter ──────────────────────────────────────────────────────────

    /// <summary>
    /// Clicks the sidebar link for the given brand name.
    /// Example: "Polo", "H&amp;M".
    /// </summary>
    public async Task FilterByBrandAsync(string brandName)
    {
        TestLogger.Step($"Filter by brand: '{brandName}'");

        var link = Page.Locator(BrandSidebarLink)
                       .Filter(new LocatorFilterOptions { HasText = brandName })
                       .First;

        await link.ScrollIntoViewIfNeededAsync();
        await link.ClickAsync();
        await WaitForLoadAsync();
    }
}
