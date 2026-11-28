# Testing

Four packages help you test an ASP.NET Core app built with this library. They find components the way a user would, by their labels, legends, keys and headings, and when something isn't on the page their failure messages say what was looked for and what was there.

| Package | Use it for | Docs |
| --- | --- | --- |
| `GovUk.Frontend.AspNetCore.Testing` | Reading the components on a rendered page and submitting forms over HTTP, with any test framework | [Testing package](testing.md) |
| `GovUk.Frontend.AspNetCore.Testing.Xunit.v3` | xUnit v3 assertions, added to `Assert`, on top of the testing package | [xUnit assertions](xunit.md) |
| `GovUk.Frontend.AspNetCore.Testing.NUnit` | NUnit constraints, added to `Has` and `Is`, on top of the testing package | [NUnit constraints](nunit.md) |
| `GovUk.Frontend.AspNetCore.Testing.Playwright` | Locators, actions and assertions for testing in a browser with Playwright | [Playwright](playwright.md) |

Which to reference:

- An xUnit v3 project that tests over HTTP references `GovUk.Frontend.AspNetCore.Testing.Xunit.v3`, which brings in the testing package.
- An NUnit project that tests over HTTP references `GovUk.Frontend.AspNetCore.Testing.NUnit`, which brings in the testing package.
- A project that tests over HTTP with another framework, such as MSTest, references `GovUk.Frontend.AspNetCore.Testing` and uses its own framework's assertions.
- A browser test project references `GovUk.Frontend.AspNetCore.Testing.Playwright`.

## Versions

The testing packages share one version, separate from `GovUk.Frontend.AspNetCore`'s.
They don't depend on the library, since they only read the HTML your app renders, so they work with any version that renders the same GOV.UK Frontend markup.
`GovUk.Frontend.AspNetCore.Testing.Xunit.v3` and `GovUk.Frontend.AspNetCore.Testing.NUnit` depend on exactly the same version of `GovUk.Frontend.AspNetCore.Testing`, so upgrade the testing packages together.

| Testing packages | GovUk.Frontend.AspNetCore | GOV.UK Frontend |
| ---------------- | ------------------------- | --------------- |
| 0.1.x            | 5.1.x, 6.x                | 6.x             |

The packages need C# 14, the default for .NET 10.

## Testing over HTTP

Host your app with [`WebApplicationFactory`](https://learn.microsoft.com/aspnet/core/test/integration-tests), request a page and read it with the testing package:

```cs
using GovUk.Frontend.AspNetCore.Testing;
using Microsoft.AspNetCore.Mvc.Testing;

public class NameTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Post_WithNoName_ShowsError()
    {
        var client = factory.CreateClient();

        var submission = new FormSubmission("/apply/name") { { "Name", "" } };
        await submission.AddAntiforgeryTokenAsync(client);

        using var response = await client.SubmitAsync(submission);

        var doc = await Assert.HtmlResponseAsync(response);
        Assert.ErrorSummaryIs(doc, "Enter your name");
        Assert.FieldHasError(doc, "Name", "Enter your name");
    }
}
```

`Assert.HtmlResponseAsync`, `Assert.ErrorSummaryIs` and `Assert.FieldHasError` come from the [xUnit package](xunit.md).
With NUnit, the [NUnit package](nunit.md) has the same checks as constraints, e.g. `Assert.That(doc, Has.FieldError("Name", "Enter your name"))`.
Without it, `response.GetHtmlDocumentAsync()` parses the page and `doc.ErrorSummary` and `doc.GetFieldByName("Name")` give you the components to check with your own assertions; see the [testing package](testing.md).

## Testing in a browser

The [Playwright package](playwright.md) adds locators for the components to Playwright's `IPage` and `ILocator`:

```cs
await page.GotoAsync("/apply/name");
await page.SubmitFormByButtonTextAsync("Continue");

await Expect(page.ErrorSummary.Items).ToHaveErrorSummaryErrorsAsync(["Enter your name"]);
await Expect(page.GetTextInputByLabel("Full name").ErrorMessage).ToHaveErrorMessageAsync("Enter your name");
```
