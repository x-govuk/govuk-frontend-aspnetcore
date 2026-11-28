# NUnit constraints for GovUk.Frontend.AspNetCore

NUnit constraints for testing ASP.NET Core applications that use [GovUk.Frontend.AspNetCore](https://www.nuget.org/packages/GovUk.Frontend.AspNetCore) to render the GOV.UK Design System.

The constraints are added to NUnit's `Has` and `Is` classes, and their failure messages say what was expected, what was on the page and the HTML that was checked:

```cs
Assert.That(response, Is.HtmlResponse());
var doc = await response.GetHtmlDocumentAsync();

Assert.That(doc, Has.ErrorSummaryContaining("Enter your name"));
Assert.That(doc, Has.FieldError("Name", "Enter your name"));
```

```
  Expected: an error summary containing "Enter your name"
  But was:  error summary with ["Enter an email address"]
```

`FieldError` finds the field by the name it's submitted with, which is the name its model state error is keyed by. To find it by its label or legend instead, check the field: `Assert.That(doc.GetFieldByLabelOrLegend("Full name"), Has.ErrorMessage("Enter your name"))`.

Using them as `Has.X(...)` and `Is.X(...)` needs C# 14, the default for `net10.0`. On older language versions, create the constraints directly instead, e.g. `new ErrorSummaryContainingConstraint("…")`.

The package adds a global using for `GovUk.Frontend.AspNetCore.Testing.NUnit`. To opt out, add `<Using Remove="GovUk.Frontend.AspNetCore.Testing.NUnit" />` to an `ItemGroup` in your project file.

It also adds `[assembly: GovUkValueFormatters]` to your test project, so documents and responses are described well when a constraint is combined with `Not` or `Or`. To opt out, add `<AssemblyAttribute Remove="GovUk.Frontend.AspNetCore.Testing.NUnit.GovUkValueFormattersAttribute" />`.

This package depends on exactly the same version of GovUk.Frontend.AspNetCore.Testing, but not on GovUk.Frontend.AspNetCore: the constraints only read the HTML your app renders, and it's versioned separately.
See [Versions](https://github.com/x-govuk/govuk-frontend-aspnetcore/blob/main/docs/testing/README.md#versions) for which versions of GovUk.Frontend.AspNetCore it supports.

See the [NUnit constraints docs](https://github.com/x-govuk/govuk-frontend-aspnetcore/blob/main/docs/testing/nunit.md) for every constraint.
