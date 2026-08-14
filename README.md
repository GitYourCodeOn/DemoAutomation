# C# Reqnroll + Selenium shop e2e

BDD UI framework for an e-commerce shop, written in C# with Reqnroll (SpecFlow successor), NUnit, Selenium 4 and the page object model.

The original Azure DevOps project targeted [automationpractice.com](http://automationpractice.com), which is no longer available. The same journeys now run against [Automation Exercise](https://www.automationexercise.com/), a public demo shop with account, catalogue, basket and contact flows.

## What it covers

| Feature | Journey |
| --- | --- |
| Account | Unique signup, required fields, duplicate-email rejection |
| Basket | Add a product, delete it, assert the cart is empty |
| Product category | Open Women → Dress and assert the heading |
| Product search | Search for Dress and assert matching results |
| Contact us | Submit the contact form and assert success |

Tests run in parallel (two fixtures) and capture a screenshot when a step fails.

## Requirements

- .NET 8 SDK
- Google Chrome (Selenium Manager installs the matching driver)

## Run locally

```bash
dotnet restore
HEADLESS=true dotnet test --configuration Release
```

Omit `HEADLESS=true` to watch Chrome. In GitHub Actions, headless mode is automatic.

## Azure DevOps

The original pipeline lives in `azure-pipelines.yml`. This copy also runs on GitHub Actions (`.github/workflows/e2e.yml`).

## Notes for reviewers

- Locators prefer stable `data-qa` attributes from the demo site.
- Clicks fall back to JavaScript when ads intercept the native click.
- Signup emails are generated per run so the suite can be re-run without cleaning data.
