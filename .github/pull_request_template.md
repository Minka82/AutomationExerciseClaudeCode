## Description

<!-- What does this PR change and why? Link to any related issue. -->

## Type of change

- [ ] New test(s)
- [ ] Bug fix (corrected selector / constant / test logic)
- [ ] Refactoring (no functional change)
- [ ] Infrastructure / CI change
- [ ] Documentation update

## Checklist

### Code quality
- [ ] Build passes locally: `dotnet build` reports 0 warnings, 0 errors
- [ ] No CSS class selectors (`.className`) introduced in Page Objects or BasePage
- [ ] All new selectors use `data-qa` > ARIA > `#id` > `[attribute]` priority
- [ ] All new `[ASSUMED]` selectors/constants are logged in `BUGS.md` as `[MAINT]` entries
- [ ] All FluentAssertions have a `.Because("...")` clause

### Tests
- [ ] New happy-path tests are tagged `[Smoke, Regression]`
- [ ] New negative tests are tagged `[Regression]`
- [ ] Tests that create accounts call `RegisterForCleanup(email, password)` immediately after creation
- [ ] No `Thread.Sleep` — only Playwright built-in waits
- [ ] No direct Playwright calls inside test classes — all interactions go through Page Objects

### Architecture
- [ ] No assertions in Page Objects (assertions belong in test classes only)
- [ ] No hardcoded URLs — `TestConstants.Urls.*` used
- [ ] No hardcoded timeouts — `Config.Test.*TimeoutMs` used
- [ ] No inline `HttpClient` creation in test classes — `BaseApiTest.Http` / `AccountApi` / `ProductApi` used

## BUGS.md
<!-- List any new [MAINT], [BUG], or [ARCH] entries added/resolved. -->

## Screenshots / Evidence
<!-- Attach test run output, screenshots, or a link to the CI run if applicable. -->
