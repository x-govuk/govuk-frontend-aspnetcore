# NUnit constraints

`GovUk.Frontend.AspNetCore.Testing.NUnit` adds constraints for GOV.UK components to NUnit's `Has` and `Is`.
It's built on the [testing package](testing.md), which it brings in, and works with NUnit 4 and 5.

```shell
dotnet add package GovUk.Frontend.AspNetCore.Testing.NUnit
```

The package adds a global using for `GovUk.Frontend.AspNetCore.Testing.NUnit`, so the constraints are found wherever `Has` and `Is` are.
To opt out, add `<Using Remove="GovUk.Frontend.AspNetCore.Testing.NUnit" />` to an `ItemGroup` in your project file.
You'll still want `using GovUk.Frontend.AspNetCore.Testing;` for `FormSubmission` and the component lookups.

See [Testing](README.md) for which package to use and how versions work.

## Example

```cs
using GovUk.Frontend.AspNetCore.Testing;
using Microsoft.AspNetCore.Mvc.Testing;

public class ApplyTests
{
    private WebApplicationFactory<Program> _factory;

    [OneTimeSetUp]
    public void StartApp() => _factory = new WebApplicationFactory<Program>();

    [OneTimeTearDown]
    public void StopApp() => _factory.Dispose();

    [Test]
    public async Task DateOfBirth_WithoutYear_ShowsError()
    {
        var client = _factory.CreateClient();

        var submission = new FormSubmission("/apply/date-of-birth")
        {
            { "DateOfBirth.Day", "27" },
            { "DateOfBirth.Month", "3" },
        };
        await submission.AddAntiforgeryTokenAsync(client);

        using var response = await client.SubmitAsync(submission);

        Assert.That(response, Is.HtmlResponse());
        var doc = await response.GetHtmlDocumentAsync();
        Assert.That(doc, Has.ErrorSummaryContaining("Date of birth must include a year"));
        Assert.That(doc, Has.FieldError("DateOfBirth", "Date of birth must include a year"));
    }

    [Test]
    public async Task DateOfBirth_Valid_RedirectsToCheckAnswers()
    {
        // Don't follow redirects automatically, so the test can check where the post goes
        var client = _factory.CreateClient(new() { AllowAutoRedirect = false });

        var submission = new FormSubmission("/apply/date-of-birth") { { "DateOfBirth", new DateOnly(2000, 3, 27) } };
        await submission.AddAntiforgeryTokenAsync(client);

        using var response = await client.SubmitAsync(submission);

        Assert.That(response, Is.RedirectTo("/apply/check-answers"));

        using var next = await response.FollowRedirectAsync(client);
        Assert.That(next, Is.HtmlResponse());
        var doc = await next.GetHtmlDocumentAsync();
        Assert.That(doc, Has.SummaryListRowWithKey("Date of birth").WithValue("27 March 2000"));
    }
}
```

## Constraints

Except where it says otherwise, each constraint applies to a document, or an element to search within, such as a summary card's `Element`.

### Responses

These apply to an `HttpResponseMessage`. They only read its headers, so parse the page afterwards with `response.GetHtmlDocumentAsync()`.

| Constraint | Checks |
| --- | --- |
| `Is.HtmlResponse(expectedStatusCode)` | The status code (`200 OK` by default) and that the response is HTML. |
| `Is.RedirectTo(expectedLocation)` | That the response redirects to `expectedLocation`. A relative location is resolved against the request, as the `Location` header is. The client mustn't follow redirects itself: create it with `factory.CreateClient(new() { AllowAutoRedirect = false })`. |

### Error summary

| Constraint | Checks |
| --- | --- |
| `Has.ErrorSummaryContaining(expectedError)` | The error summary lists this error. |
| `Has.ErrorSummaryWithErrors(params expectedErrors)` | The error summary lists exactly these errors, in this order. |
| `Has.NoErrorSummary` | There's no error summary. |

### Fields

| Constraint | Checks |
| --- | --- |
| `Has.FieldError(name, expectedError)` | The field with this name shows this error message. |
| `Has.NoFieldError(name)` | The field with this name doesn't show an error message. |
| `Has.ErrorMessage(expectedError)`, `Has.NoErrorMessage` | The same, applied to a `FormField` you've already found. |

Fields are found by the name they're submitted with, as `GetFieldByName()` finds them. That's the name your model state error is keyed by, e.g. `DateOfBirth` for a date input, so the same name goes into the `FormSubmission` and comes out in the constraint.
The field can be of any kind, and error messages are compared without their visually hidden `Error:` prefix.

To find a field by its label or legend instead, find it first and check the field:

```cs
Assert.That(doc.GetFieldByLabelOrLegend("Email address"), Has.ErrorMessage("Enter an email address"));
```

If no field has the name you gave but one has it as its label or legend, the failure says so.

### Summary lists

| Constraint | Checks |
| --- | --- |
| `Has.SummaryListRowWithKey(key)` | There's one row with this key. |
| `Has.SummaryListRowWithKey(key).WithValue(expectedValue)` | There's one row with this key, and it has this value. |
| `Has.SummaryListWithRows(params expectedRows)` | The summary list has exactly these rows, in this order, e.g. `("Name", "Sarah Philips"), ("Email address", "sarah@example.com")`. |

A `null` or empty expected value is a row with no value.
Values are compared with the row's `Value`, which has its lines joined with spaces.
To check one summary card among several, apply the constraint to its `Element`:

```cs
Assert.That(
    doc.GetSummaryCardByTitle("Director 1").Element,
    Has.SummaryListRowWithKey("Email address").WithValue("sarah@example.com"));
```

### Notification banners

| Constraint | Checks |
| --- | --- |
| `Has.NotificationBannerContaining(expectedText)` | A notification banner contains this text. |
| `Has.SuccessNotificationBannerContaining(expectedText)` | A success notification banner contains this text. |

The text has to be a whole line of the banner's content, such as its heading or a paragraph, or all of its content.

### Anything else

Use the [testing package](testing.md)'s lookups with NUnit's own constraints. A lookup that fails throws a `ComponentLookupException` that says what was on the page:

```cs
Assert.That(doc.GetTaskListItemByName("Company directors").Status, Is.EqualTo("Completed"));
Assert.That(doc.GetCheckboxesByLegend("Nationality").GetItemByLabel("British").IsChecked, Is.True);
```

## Failure messages

Failures use NUnit's format, and include the HTML that was checked:

```
  Assert.That(doc, Has.FieldError("Email", "Enter an email address"))
  Expected: a field named "Email" with the error message "Enter an email address"
  But was:  Text input: Email address with the error message "Enter an email address in the correct format"

  HTML:
  <div class="govuk-form-group govuk-form-group--error">
  …
```

The constraints work inside `Assert.Multiple` and `Assert.EnterMultipleScope`, which report each failure in full.

## Combining constraints

The constraints combine with NUnit's operators, e.g. `Has.No.ErrorSummaryContaining("…")`, `Is.Not.HtmlResponse()` or `Has.ErrorSummaryContaining("…").And.FieldError("Email", "…")`.

With `And`, NUnit reports the constraint that failed, so the message is as above.
With `No`, `Not` and `Or`, NUnit describes the value itself.
So that's readable, the package registers NUnit value formatters for documents, elements, fields and responses:

```
  Assert.That(doc, Has.No.ErrorSummaryContaining("Enter your name"))
  Expected: not an error summary containing "Enter your name"
  But was:  <HTML document "What is your name? - GOV.UK" at http://localhost/apply/name>
```

NUnit keeps formatters per test context, so the package registers them with an assembly attribute, `[assembly: GovUkValueFormatters]`, which it adds to your project.
To opt out, add `<AssemblyAttribute Remove="GovUk.Frontend.AspNetCore.Testing.NUnit.GovUkValueFormattersAttribute" />` to an `ItemGroup` in your project file.
If your project doesn't generate assembly attributes (`GenerateAssemblyInfo` is `false`), add `[assembly: GovUkValueFormatters]` yourself.

## Older C# versions

Using the constraints as `Has.X(...)` and `Is.X(...)` needs C# 14, the default for .NET 10.
On older language versions, create them directly instead, e.g. `Assert.That(doc, new ErrorSummaryContainingConstraint("…"))`.
