# AutomationExercise – End-to-End Test Suite

Production-quality, browser-agnostic test automation for [automationexercise.com](https://automationexercise.com) built with **C# / .NET 9**, **NUnit 3**, and **Playwright**.

---

## Table of Contents

1. [Overview](#overview)
2. [Architecture](#architecture)
3. [Prerequisites](#prerequisites)
4. [Quick Start](#quick-start)
5. [Configuration](#configuration)
6. [Running Tests](#running-tests)
7. [Test Categories](#test-categories)
8. [Project Structure](#project-structure)
9. [CI / CD](#cicd)
10. [Architecture Rules](#architecture-rules)
11. [Known Issues](#known-issues)

---

## Overview

| Metric | Value |
|---|---|
| UI Tests | 41 |
| API Tests | 53 |
| Total Tests | **94** |
| Smoke Gate | ~15 tests, < 10 min |
| Full Regression | 94 tests |
| Browser | Chromium (headless in CI) |
| Parallelism | 2 workers (UI) · 2 workers (API) |

### What is tested

**UI flows** — RegisterTests · LoginTests · ProductListingTests · ProductDetailTests · ProductSearchTests · ProductFilterTests · CartTests · CheckoutTests · ContactUsTests · NewsletterTests

**API endpoints** — `GET /api/productsList` · `POST /api/searchProduct` · `GET /api/brandsList` · `POST /api/createAccount` · `DELETE /api/deleteAccount` · `POST /api/verifyLogin` · `GET /api/getUserDetailByEmail` · Method-not-allowed (405) guards on all read-only endpoints

---

## Architecture

```
AutomationExercise/
├── AutomationExercise.Core/          # Shared infrastructure (no test runner dependency)
│   ├── Attributes/                   # [Smoke] [Regression] [Bug] custom NUnit categories
│   ├── Builders/                     # UserBuilder (Bogus-powered test data factory)
│   ├── Configuration/                # TestSettings / BrowserSettings / ApiSettings (loaded from JSON + env)
│   ├── Constants/                    # TestConstants · ErrorMessages · ApiEndpoints
│   ├── Helpers/
│   │   ├── Api/                      # AccountApiHelper · ProductApiHelper · ApiRequestBuilder · AuthHelper
│   │   ├── Base/                     # BaseTest · BaseApiTest · BasePage
│   │   ├── Browser/                  # BrowserFactory · ContextFactory · PlaywrightExtensions
│   │   ├── Logging/                  # TestLogger
│   │   └── Retry/                    # RetryPolicy (Polly v8) · FlakySafeExecutor · TransientHttpRetryHandler
│   ├── Models/
│   │   ├── Domain/                   # User · Product (decoupled from HTTP)
│   │   ├── Request/                  # CreateUserRequest · SearchProductRequest
│   │   └── Response/                 # ApiStatusResponse · ProductListResponse · BrandListResponse · UserDetailResponse
│   └── Pages/                        # Page Objects (HomePage … AccountPage)
│
├── AutomationExercise.UI.Tests/      # Playwright UI test runner
│   ├── Fixtures/UITestFixture.cs     # [SetUpFixture] – suite-level sanity check
│   └── Tests/
│       ├── Auth/                     # RegisterTests · LoginTests
│       ├── Cart/                     # CartTests · CheckoutTests
│       ├── Contact/                  # ContactUsTests · NewsletterTests
│       └── Products/                 # ProductListingTests · ProductDetailTests · SearchTests · FilterTests
│
├── AutomationExercise.API.Tests/     # NUnit API test runner (no browser)
│   ├── Fixtures/ApiTestFixture.cs    # [SetUpFixture] – connectivity check
│   └── Tests/
│       ├── Account/                  # CreateAccountTests · DeleteAccountTests · VerifyLoginTests · GetUserTests
│       ├── Brands/                   # GetBrandsListTests
│       └── Products/                 # GetProductsListTests · SearchProductTests · ProductsMethodTests
│
├── .github/
│   ├── workflows/
│   │   ├── smoke.yml                 # Every push / PR → [Smoke] only
│   │   ├── regression.yml            # Merge to main → [Regression]
│   │   └── nightly.yml               # 00:30 UTC daily → full suite
│   └── pull_request_template.md
│
├── BUGS.md                           # [MAINT] / [BUG] / [ARCH] issue log
├── Directory.Build.props             # Central MSBuild: net9.0 · Nullable · TreatWarningsAsErrors
├── Directory.Packages.props          # Central Package Management – single source of NuGet versions
└── global.json                       # Requires .NET SDK 10 (projects target net9.0)
```

### Key design decisions

| Decision | Why |
|---|---|
| **One `IBrowserContext` per test** | Full isolation — no shared cookies between tests |
| **API state injection** | Prerequisites (register / login) go through the API, not the UI, so tests are faster and failures are unambiguous |
| **`UserBuilder` + Bogus** | Unique email per test run (`user_{Guid}@test.com`) — zero collision risk in parallel runs |
| **Central Package Management** | All NuGet versions in one file — prevents version drift between projects |
| **`[ASSUMED]` markers** | Every unverified selector is marked and logged in `BUGS.md` — nothing silently fails in Step 0 |
| **`TreatWarningsAsErrors=true`** | Warnings never accumulate; the build fails if code quality drops |

---

## Prerequisites

| Tool | Version | Notes |
|---|---|---|
| .NET SDK | 10.0.x | `global.json` requires SDK 10. Projects target net9.0, so the .NET 9 runtime is needed too |
| PowerShell | 7+ | Required by Playwright's `playwright.ps1` install script |
| Git | Any | — |

---

## Quick Start

```bash
# 1. Clone
git clone https://github.com/<your-org>/AutomationExercise.git
cd AutomationExercise

# 2. Restore & build
dotnet restore
dotnet build

# 3. Install Playwright browsers (Chromium only)
pwsh AutomationExercise.UI.Tests/bin/Debug/net9.0/playwright.ps1 install chromium

# 4. Create your local config (never commit this file)
cp AutomationExercise.Core/appsettings.local.example.json \
   AutomationExercise.Core/appsettings.local.json
# Edit appsettings.local.json → set Credentials section

# 5. Run smoke tests
dotnet test --filter "Category=Smoke"
```

---

## Configuration

Configuration is layered (later sources override earlier ones):

| Priority | Source | Tracked by Git |
|---|---|---|
| 1 (lowest) | `appsettings.json` | Yes – public defaults |
| 2 | `appsettings.local.json` | **No** – gitignored |
| 3 (highest) | Environment variables | CI only |

### `appsettings.local.json` (local development)

Copy the example file and fill in the `Credentials` section:

```json
{
  "Browser": {
    "Headless": false,
    "SlowMo": 50
  },
  "Credentials": {
    "ExistingUserEmail": "your.real.email@example.com",
    "ExistingUserPassword": "YourPassword123!"
  }
}
```

### Environment variables (CI)

Use the `__` separator for nested sections (standard .NET convention):

```
Browser__Headless=true
Credentials__ExistingUserEmail=<secret>
Credentials__ExistingUserPassword=<secret>
Test__ScreenshotOnFailure=true
Test__ScreenshotDirectory=TestResults/Screenshots
```

### GitHub Secrets required

Go to **Settings → Secrets and variables → Actions** and add:

| Secret name | Value |
|---|---|
| `EXISTING_USER_EMAIL` | Email of a permanently maintained test account |
| `EXISTING_USER_PASSWORD` | Password for the above account |

---

## Running Tests

### All tests

```bash
dotnet test
```

### By project

```bash
dotnet test AutomationExercise.UI.Tests
dotnet test AutomationExercise.API.Tests
```

### By category

```bash
# Smoke only (fast gate, ~10 min)
dotnet test --filter "Category=Smoke"

# Full regression
dotnet test --filter "Category=Regression"
```

### With runsettings (recommended – enables parallel execution and retry)

```bash
dotnet test AutomationExercise.UI.Tests \
  --settings AutomationExercise.UI.Tests/nunit.runsettings

dotnet test AutomationExercise.API.Tests \
  --settings AutomationExercise.API.Tests/nunit.runsettings
```

### Headed browser (local debugging)

Set in `appsettings.local.json`:
```json
{ "Browser": { "Headless": false, "SlowMo": 100 } }
```
Then run any UI test normally — the browser window opens on screen.

---

## Test Categories

| Attribute | Filter | Purpose |
|---|---|---|
| `[Smoke]` | `Category=Smoke` | Critical happy-path flows only. Every PR must pass this gate. |
| `[Regression]` | `Category=Regression` | Full coverage including negative tests. Runs on merge to `main`. |
| `[Bug("BUG-nnn")]` | `Category=Bug-nnn` | Pinned to a known defect. Skipped from the main suites. |

Tests tagged with both `[Smoke, Regression]` run in both suites.

---

## CI/CD

| Workflow | File | Trigger | Scope |
|---|---|---|---|
| **Smoke Tests** | `smoke.yml` | Every push / PR to `main` | `[Smoke]` — API + UI in **parallel** |
| **Regression Tests** | `regression.yml` | Push to `main`, manual | `[Regression]` — API then UI |
| **Nightly Full Suite** | `nightly.yml` | 00:30 UTC daily, manual | All tests — detailed artifacts (30-day retention) |

All workflows upload **TRX test result files** and **failure screenshots** as GitHub Actions artifacts.

---

## Architecture Rules

These rules are enforced by code review and the PR template checklist:

1. **No assertions in Page Objects** — `BasePage` and all `*Page` classes must never call `Should()` or `Assert.*`.
2. **No CSS class selectors** — `[data-qa]` > ARIA role/label > `#id` > `[attribute]` priority. `.className` is forbidden everywhere.
3. **No `Thread.Sleep`** — Use Playwright's built-in waits (`WaitForAsync`, `WaitForLoadStateAsync`, etc.).
4. **No hardcoded timeouts** — All timeout values come from `Config.Test.*TimeoutMs`.
5. **No hardcoded URLs in tests** — Use `TestConstants.Urls.*`.
6. **API state injection for prerequisites** — Never use the UI login form to set up test data.
7. **`RegisterForCleanup` immediately after creation** — So accounts are deleted even if the test fails before the assertion.
8. **All assertions have `.Because("...")`** — Provides diagnostic context in the test output.
9. **`[ASSUMED]` + `BUGS.md`** — Every unverified selector or constant is marked and logged until Step 0 confirms it.
10. **Central Package Management** — All NuGet versions are in `Directory.Packages.props` only.

---

## Known Issues

All open issues are tracked in [`BUGS.md`](BUGS.md).

Current open categories:

| Tag | Count | Description |
|---|---|---|
| `[MAINT]` | 36 | Selectors and constants awaiting Step 0 verification against the live site |
| `[BUG]` | 0 | No confirmed site defects yet |
| `[ARCH]` | 0 | No architecture violations |

To resolve a `[MAINT]` entry:
1. Open the site in headed mode (`"Headless": false` in `appsettings.local.json`).
2. Inspect the element and confirm the selector / constant value.
3. Update the code and change `[ASSUMED]` to `[VERIFIED YYYY-MM-DD]`.
4. Move the entry in `BUGS.md` to the **Fixed Issues** section.
