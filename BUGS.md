# BUGS.md – AutomationExercise Test Suite

Log of all known issues, wrong selectors, and architecture violations.
**Always check this file before starting new work.**

---

## Legend

| Tag | Meaning |
|---|---|
| `[MAINT]` | Selector or constant not yet verified against the live site |
| `[BUG]` | Confirmed defect in automationexercise.com |
| `[ARCH]` | Architecture violation in our code |
| `[FIXED]` | Issue resolved – moved to the Fixed section with date |

---

## Open Issues

### [MAINT] – Selectors & Constants requiring Step 0 verification

| ID | File | Value | What to verify |
|---|---|---|---|
| MAINT-001 | `AuthHelper.cs:17-19` | `[data-qa='login-email']`, `[data-qa='login-password']`, `[data-qa='login-button']` | Confirm data-qa attributes exist on the login form |
| MAINT-002 | `TestConstants.cs – Urls` | `/login`, `/view_cart`, `/checkout`, `/contact_us`, `/account`, `/delete_account` | Confirm all URL paths are correct and stable |
| MAINT-003 | `TestConstants.cs – Products` | Product IDs 1 & 2, names "Blue Top" & "Men Tshirt" | Verify via GET /api/productsList that IDs and names match |
| MAINT-004 | `TestConstants.cs – Categories` | "Women", "Dress", "Tops", "Saree", "Men", "T-Shirts", "Jeans", "Kids" | Confirm exact category names in the sidebar on /products |
| MAINT-005 | `TestConstants.cs – Brands` | "Polo", "H&M", "Madame", "Mast & Harbour", etc. | Confirm exact brand names in the Brands panel on /products |
| MAINT-006 | `TestConstants.cs – Account` | `"ACCOUNT CREATED!"`, `"ACCOUNT DELETED!"`, `"Logged in as"` | Verify exact text shown after registration and deletion |
| MAINT-007 | `TestConstants.cs – ContactForm` | `"Success! Your details have been submitted successfully."` | Verify exact success message on Contact Us form |
| MAINT-008 | `ErrorMessages.cs – Login` | `"Your email or password is incorrect!"` | Verify exact error text shown for wrong credentials |
| MAINT-009 | `ErrorMessages.cs – Registration` | `"Email Address already exist!"` | Verify exact error text for duplicate email on register |
| MAINT-010 | `ErrorMessages.cs – Cart` | `"Register / Login account to proceed on checkout."` | Verify exact text shown on checkout page when not logged in |
| MAINT-011 | `ErrorMessages.cs – Api` | All API error message strings | Verify via negative API tests (Phase 9) |
| MAINT-012 | `TestConstants.cs – Products.SearchTermWithResults` | `"top"` | Confirm search returns ≥1 result for this term |
| MAINT-013 | `AuthHelper.cs` | URL after login – assumed to NOT contain `/login` | Confirm post-login redirect URL in Step 0 |
| MAINT-014 | `HomePage.cs` | `#susbscribe_email`, `#subscribe`, `[data-qa='success-subscribe']`, `#scrollUp` | Verify newsletter form ids and scroll-up button id on home page |
| MAINT-015 | `HomePage.cs` | `li:has(a[href='/logout'])` | Confirm "Logged in as" banner selector; extract username text correctly |
| MAINT-016 | `LoginPage.cs` | `[data-qa='login-error']`, `[data-qa='signup-error']` | Verify error message data-qa attributes on login and signup forms |
| MAINT-017 | `RegisterPage.cs` | `#id_gender1`, `#id_gender2` | Confirm gender radio button ids on the registration form |
| MAINT-018 | `RegisterPage.cs` | `[data-qa='name']`, `[data-qa='password']`, `[data-qa='days']`, `[data-qa='months']`, `[data-qa='years']` | Verify account info field data-qa attributes |
| MAINT-019 | `RegisterPage.cs` | `[data-qa='first_name']`, `[data-qa='last_name']`, `[data-qa='company']`, `[data-qa='address']`, `[data-qa='address2']`, `[data-qa='country']`, `[data-qa='state']`, `[data-qa='city']`, `[data-qa='zipcode']`, `[data-qa='mobile_number']` | Verify address field data-qa attributes on registration form |
| MAINT-020 | `RegisterPage.cs` | `[data-qa='create-account']`, `[data-qa='account-created']`, `[data-qa='continue-button']` | Verify submit and success element data-qa attributes |
| MAINT-021 | `ProductsPage.cs` | `.product-image-wrapper`, `p` (product name in card), `a[href*='/product_details/']` | Verify product card container and inner element selectors; check if CSS class `.product-image-wrapper` needs replacement with a data attribute |
| MAINT-022 | `ProductsPage.cs` | `[data-qa='add-to-cart']`, `[data-qa='modal-add-to-cart']`, `[data-qa='continue-shopping']`, `[data-qa='view-cart']` | Verify add-to-cart overlay and post-add modal data-qa attributes |
| MAINT-023 | `ProductsPage.cs` | `a[href*='/category_products/']`, `a[href*='/brand_products/']` | Confirm sidebar category and brand link href patterns |
| MAINT-024 | `ProductDetailPage.cs` | `[data-qa='product-name']`, `[data-qa='product-category']`, `[data-qa='product-price']`, `[data-qa='product-availability']`, `[data-qa='product-condition']`, `[data-qa='product-brand']` | Verify product detail info data-qa attributes |
| MAINT-025 | `ProductDetailPage.cs` | `[data-qa='quantity']`, `[data-qa='add-to-cart']` | Verify quantity input and add-to-cart button data-qa on detail page |
| MAINT-026 | `ProductDetailPage.cs` | `[data-qa='review-name']`, `[data-qa='review-email']`, `[data-qa='review-message']`, `[data-qa='review-button']`, `[data-qa='review-submitted']` | Verify review form data-qa attributes |
| MAINT-027 | `CartPage.cs` | `#cart_info_table`, `td[data-qa='cart-product-title']`, `td[data-qa='cart-price']`, `td[data-qa='cart-quantity']`, `td[data-qa='cart-total']`, `td[data-qa='cart-delete'] a` | Verify cart table id and row cell data-qa attributes |
| MAINT-028 | `CartPage.cs` | `[data-qa='proceed-to-checkout']`, `[data-qa='register-login']` | Verify checkout button and guest modal link data-qa attributes |
| MAINT-029 | `CheckoutPage.cs` | `[data-qa='delivery-address']`, `[data-qa='delivery-firstname']`, `[data-qa='delivery-lastname']`, `[data-qa='delivery-address1']`, `[data-qa='delivery-city']`, `[data-qa='delivery-country']` | Verify delivery address block data-qa attributes |
| MAINT-030 | `CheckoutPage.cs` | `[data-qa='order-comment']`, `[data-qa='place-order']` | Verify order comment textarea and place-order button data-qa |
| MAINT-031 | `CheckoutPage.cs` | `[data-qa='name-on-card']`, `[data-qa='card-number']`, `[data-qa='cvc']`, `[data-qa='expiry-month']`, `[data-qa='expiry-year']`, `[data-qa='pay-and-confirm-order']` | Verify payment form data-qa attributes |
| MAINT-032 | `CheckoutPage.cs` | `[data-qa='order-placed']`, `[data-qa='download-invoice']`, `[data-qa='continue-button']` | Verify order success and continue data-qa attributes |
| MAINT-033 | `ContactUsPage.cs` | `[data-qa='name']`, `[data-qa='email']`, `[data-qa='subject']`, `[data-qa='message']`, `[data-qa='upload-file']`, `[data-qa='submit-button']` | Verify contact form data-qa attributes |
| MAINT-034 | `ContactUsPage.cs` | `[data-qa='contact-us-success']`, `[data-qa='home-button']` | Verify success message and home button data-qa attributes |
| MAINT-035 | `AccountPage.cs` | `[data-qa='logged-in-as']`, `[data-qa='account-deleted']`, `[data-qa='continue-button']` | Verify account page heading and delete confirmation data-qa attributes |
| MAINT-036 | `AccountPage.cs` | `a[href='/logout']`, `a[href='/delete_account']` | Confirm logout and delete account nav link hrefs |

---

### [ARCH] – Architecture violations

*None open.*

---

### [BUG] – Confirmed site defects

*None found yet – will be populated during Step 0 inspection and test execution.*

---

## Fixed Issues

*None yet.*

---

## How to resolve MAINT entries

1. Open the site in headed Playwright mode (set `Headless: false` in `appsettings.local.json`).
2. Inspect the element and confirm the selector/value.
3. Update the relevant constant or selector.
4. Move the MAINT entry to the **Fixed Issues** section with today's date.
5. Change `[ASSUMED]` comment in code to `[VERIFIED YYYY-MM-DD]`.
