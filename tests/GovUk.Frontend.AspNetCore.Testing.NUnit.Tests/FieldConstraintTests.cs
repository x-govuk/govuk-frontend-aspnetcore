using AngleSharp.Html.Dom;
using GovUk.Frontend.AspNetCore.ComponentGeneration;
using GovUk.Frontend.AspNetCore.Testing.Tests;

namespace GovUk.Frontend.AspNetCore.Testing.NUnit.Tests;

public class FieldConstraintTests
{
    [Test]
    public async Task FieldError_ErrorMatches_Passes()
    {
        var doc = await RenderAsync(emailError: "Enter an email address");

        Assert.That(doc, Has.FieldError("Email", "Enter an email address"));
    }

    [Test]
    public async Task FieldError_DateInputItemName_FindsTheField()
    {
        var doc = await Render.DocumentAsync(g => g.GenerateDateInputAsync(new DateInputOptions
        {
            Id = "dob",
            NamePrefix = "DateOfBirth",
            Fieldset = new FieldsetOptions { Legend = new FieldsetOptionsLegend { Text = "Date of birth" } },
            ErrorMessage = new ErrorMessageOptions { Text = "Enter your date of birth" },
            Items =
            [
                new DateInputOptionsItem { Name = "Day" },
                new DateInputOptionsItem { Name = "Month" },
                new DateInputOptionsItem { Name = "Year" },
            ]
        }));

        Assert.That(doc, Has.FieldError("DateOfBirth", "Enter your date of birth"));
        Assert.That(doc, Has.FieldError("DateOfBirth-Day", "Enter your date of birth"));
    }

    [Test]
    public async Task FieldError_DifferentError_FailsWithFieldAndHtml()
    {
        var doc = await RenderAsync(emailError: "Enter an email address in the correct format");

        AssertFailure.Throws(
            """
            Assert.That(doc, Has.FieldError("Email", "Enter an email address"))
            Expected: a field named "Email" with the error message "Enter an email address"
            But was:  Text input: Email address with the error message "Enter an email address in the correct format"
            """,
            () => Assert.That(doc, Has.FieldError("Email", "Enter an email address")),
            htmlOf: doc.GetFieldByName("Email").Element);
    }

    [Test]
    public async Task FieldError_NoError_Fails()
    {
        var doc = await RenderAsync();

        AssertFailure.Throws(
            """
            Assert.That(doc, Has.FieldError("Email", "Enter an email address"))
            Expected: a field named "Email" with the error message "Enter an email address"
            But was:  Text input: Email address with no error message
            """,
            () => Assert.That(doc, Has.FieldError("Email", "Enter an email address")),
            htmlOf: doc.GetFieldByName("Email").Element);
    }

    [Test]
    public async Task FieldError_FieldNotFound_FailsWithNamesOnThePage()
    {
        var doc = await RenderAsync();

        AssertFailure.Throws(
            """
            Assert.That(doc, Has.FieldError("Phone", "Enter a phone number"))
            Expected: a field named "Phone" with the error message "Enter a phone number"
            But was:  fields named "Name" (text input), "Email" (text input)
            """,
            () => Assert.That(doc, Has.FieldError("Phone", "Enter a phone number")));
    }

    [Test]
    public async Task FieldError_LabelInsteadOfName_FailsWithHint()
    {
        var doc = await RenderAsync(emailError: "Enter an email address");

        AssertFailure.Throws(
            """
            Assert.That(doc, Has.FieldError("Email address", "Enter an email address"))
            Expected: a field named "Email address" with the error message "Enter an email address"
            But was:  fields named "Name" (text input), "Email" (text input)
            Hint:     there's a field labelled "Email address"; to check it by its label or legend, use Assert.That(doc.GetFieldByLabelOrLegend("Email address"), Has.ErrorMessage(…))
            """,
            () => Assert.That(doc, Has.FieldError("Email address", "Enter an email address")));
    }

    [Test]
    public async Task NoFieldError_NoError_Passes()
    {
        var doc = await RenderAsync();

        Assert.That(doc, Has.NoFieldError("Email"));
    }

    [Test]
    public async Task NoFieldError_Error_FailsWithFieldAndHtml()
    {
        var doc = await RenderAsync(emailError: "Enter an email address");

        AssertFailure.Throws(
            """
            Assert.That(doc, Has.NoFieldError("Email"))
            Expected: a field named "Email" with no error message
            But was:  Text input: Email address with the error message "Enter an email address"
            """,
            () => Assert.That(doc, Has.NoFieldError("Email")),
            htmlOf: doc.GetFieldByName("Email").Element);
    }

    [Test]
    public async Task NoFieldError_LabelInsteadOfName_FailsWithHint()
    {
        var doc = await RenderAsync();

        AssertFailure.Throws(
            """
            Assert.That(doc, Has.NoFieldError("Email address"))
            Expected: a field named "Email address" with no error message
            But was:  fields named "Name" (text input), "Email" (text input)
            Hint:     there's a field labelled "Email address"; to check it by its label or legend, use Assert.That(doc.GetFieldByLabelOrLegend("Email address"), Has.NoErrorMessage)
            """,
            () => Assert.That(doc, Has.NoFieldError("Email address")));
    }

    [Test]
    public async Task ErrorMessage_FieldFoundByLabel_Passes()
    {
        var doc = await RenderAsync(emailError: "Enter an email address");

        Assert.That(doc.GetFieldByLabelOrLegend("Email address"), Has.ErrorMessage("Enter an email address"));
    }

    [Test]
    public async Task ErrorMessage_DifferentError_FailsWithFieldAndHtml()
    {
        var doc = await RenderAsync(emailError: "Enter an email address in the correct format");
        var field = doc.GetFieldByLabelOrLegend("Email address");

        AssertFailure.Throws(
            """
            Assert.That(field, Has.ErrorMessage("Enter an email address"))
            Expected: a field with the error message "Enter an email address"
            But was:  Text input: Email address with the error message "Enter an email address in the correct format"
            """,
            () => Assert.That(field, Has.ErrorMessage("Enter an email address")),
            htmlOf: field.Element);
    }

    [Test]
    public async Task NoErrorMessage_NoError_Passes()
    {
        var doc = await RenderAsync();

        Assert.That(doc.GetFieldByLabelOrLegend("Email address"), Has.NoErrorMessage);
    }

    [Test]
    public async Task NoErrorMessage_Error_FailsWithFieldAndHtml()
    {
        var doc = await RenderAsync(emailError: "Enter an email address");
        var field = doc.GetFieldByLabelOrLegend("Email address");

        AssertFailure.Throws(
            """
            Assert.That(field, Has.NoErrorMessage)
            Expected: a field with no error message
            But was:  Text input: Email address with the error message "Enter an email address"
            """,
            () => Assert.That(field, Has.NoErrorMessage),
            htmlOf: field.Element);
    }

    [Test]
    public async Task ErrorMessage_AppliedToADocument_ThrowsArgumentException()
    {
        var doc = await RenderAsync(emailError: "Enter an email address");

        var ex = Assert.Throws<ArgumentException>(() => Assert.That(doc, Has.ErrorMessage("Enter an email address")));

        Assert.That(ex!.Message, Does.StartWith("The actual value must be a FormField, but was AngleSharp.Html.Dom.HtmlDocument."));
    }

    private static Task<IHtmlDocument> RenderAsync(string? emailError = null) =>
        Render.DocumentAsync(
            g => g.GenerateInputAsync(new InputOptions
            {
                Id = "name",
                Name = "Name",
                Label = new LabelOptions { Text = "Full name" }
            }),
            g => g.GenerateInputAsync(new InputOptions
            {
                Id = "email",
                Name = "Email",
                Label = new LabelOptions { Text = "Email address" },
                ErrorMessage = emailError is null ? null : new ErrorMessageOptions { Text = emailError }
            }));
}
