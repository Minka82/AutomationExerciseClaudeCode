# AutomationExercise – test suite

C# · .NET SDK 10, projects target net9.0 (needs the .NET 9 runtime) · NUnit 3 · Playwright · FluentAssertions · Bogus. UI and API tests for https://automationexercise.com.

Before starting work, read the open issues: @BUGS.md

## Commands

- Build (must report 0 warnings, 0 errors): `dotnet build`
- Smoke: `dotnet test --filter "Category=Smoke"`
- Regression: `dotnet test --filter "Category=Regression"`
- One project with parallel run and retry: `dotnet test AutomationExercise.API.Tests --settings AutomationExercise.API.Tests/nunit.runsettings` (same for `AutomationExercise.UI.Tests`)
- Results for analysis: add `--logger trx`
- Playwright browsers (after the first build): `pwsh AutomationExercise.UI.Tests/bin/Debug/net9.0/playwright.ps1 install chromium`
- `nunit.runsettings` files: never write `--` inside an XML comment; `dotnet test` then rejects the whole file.

## Architecture rules (checked in review)

1. No assertions in Page Objects (`BasePage`, `*Page`); assertions belong in test classes.
2. No direct Playwright calls in test classes; go through Page Objects.
3. Selectors: `[data-qa]` > ARIA role/label > `#id` > `[attribute]`. Never `.className`.
4. No `Thread.Sleep`; use Playwright waits.
5. Timeouts only from `Config.Test.*TimeoutMs`; URLs only from `TestConstants.Urls.*`.
6. Set up prerequisites through the API, never through the UI login form.
7. API calls through `BaseApiTest.Http` / `AccountApi` / `ProductApi`. Any other API client comes from `ApiHttpClientFactory.Create(config.Api)` (timeout + transient retry); never `new HttpClient`.
8. Call `RegisterForCleanup(email, password)` right after creating an account.
9. Every FluentAssertions assertion has `.Because("...")`.
10. An unverified selector or constant is marked `[ASSUMED]` and gets a `[MAINT]` entry in BUGS.md.
11. NuGet versions only in `Directory.Packages.props`.
12. Browser contexts only from `ContextFactory` (it blocks Google's cookie consent dialog, shown to EU visitors); never `browser.NewContextAsync`.

## Tagging

- Happy path: `[Smoke, Regression]`. Negative test: `[Regression]`.
- Pinned to a known site defect: `[Bug("BUG-nnn")]` plus an entry in BUGS.md.
- A resolved BUGS.md entry moves to Fixed Issues with the date.

## Secrets

`AutomationExercise.Core/appsettings.local.json` holds real credentials. It is gitignored: never commit it, print it or copy its values. CI uses environment variables.
