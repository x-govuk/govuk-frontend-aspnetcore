using AngleSharp.Html.Dom;
using GovUk.Frontend.AspNetCore.ComponentGeneration;
using GovUk.Frontend.AspNetCore.Testing.Tests;

namespace GovUk.Frontend.AspNetCore.Testing.NUnit.Tests;

public class ErrorSummaryConstraintTests
{
    [Test]
    public async Task ErrorSummaryContaining_ListedError_Passes()
    {
        var doc = await RenderAsync("Enter your name", "Enter an email address");

        Assert.That(doc, Has.ErrorSummaryContaining("Enter an email address"));
    }

    [Test]
    public async Task ErrorSummaryContaining_ErrorNotListed_FailsWithErrorsAndHtml()
    {
        var doc = await RenderAsync("Enter an email address");

        AssertFailure.Throws(
            """
            Assert.That(doc, Has.ErrorSummaryContaining("Enter your name"))
            Expected: an error summary containing "Enter your name"
            But was:  error summary with ["Enter an email address"]
            """,
            () => Assert.That(doc, Has.ErrorSummaryContaining("Enter your name")),
            htmlOf: doc.ErrorSummary!.Element);
    }

    [Test]
    public void ErrorSummaryContaining_NoErrorSummary_Fails()
    {
        var doc = Render.Document("<p>Nothing here</p>");

        AssertFailure.Throws(
            """
            Assert.That(doc, Has.ErrorSummaryContaining("Enter your name"))
            Expected: an error summary containing "Enter your name"
            But was:  no error summary
            """,
            () => Assert.That(doc, Has.ErrorSummaryContaining("Enter your name")));
    }

    [Test]
    public void ErrorSummaryContaining_NoErrorSummaryInScope_FailsWithScopeHtml()
    {
        var doc = Render.Document("<main><p>Nothing here</p></main>");
        var main = doc.QuerySelector("main")!;

        AssertFailure.Throws(
            """
            Assert.That(main, Has.ErrorSummaryContaining("Enter your name"))
            Expected: an error summary containing "Enter your name"
            But was:  no error summary
            """,
            () => Assert.That(main, Has.ErrorSummaryContaining("Enter your name")),
            htmlOf: main);
    }

    [Test]
    public async Task ErrorSummaryContaining_MoreThanOneErrorSummary_Fails()
    {
        var summary = (await RenderAsync("Enter your name")).Body!.InnerHtml;
        var doc = Render.Document(summary + summary);

        AssertFailure.Throws(
            """
            Assert.That(doc, Has.ErrorSummaryContaining("Enter your name"))
            Expected: an error summary containing "Enter your name"
            But was:  2 error summaries
            """,
            () => Assert.That(doc, Has.ErrorSummaryContaining("Enter your name")));
    }

    [Test]
    public async Task ErrorSummaryWithErrors_SameErrorsInOrder_Passes()
    {
        var doc = await RenderAsync("Enter your name", "Enter an email address");

        Assert.That(doc, Has.ErrorSummaryWithErrors("Enter your name", "Enter an email address"));
    }

    [Test]
    public async Task ErrorSummaryWithErrors_DifferentOrder_FailsWithErrorsAndHtml()
    {
        var doc = await RenderAsync("Enter your name", "Enter an email address");

        AssertFailure.Throws(
            """
            Assert.That(doc, Has.ErrorSummaryWithErrors("Enter an email address", "Enter your name"))
            Expected: an error summary with ["Enter an email address", "Enter your name"]
            But was:  error summary with ["Enter your name", "Enter an email address"]
            """,
            () => Assert.That(doc, Has.ErrorSummaryWithErrors("Enter an email address", "Enter your name")),
            htmlOf: doc.ErrorSummary!.Element);
    }

    [Test]
    public void ErrorSummaryWithErrors_NoErrorSummary_Fails()
    {
        var doc = Render.Document("<p>Nothing here</p>");

        AssertFailure.Throws(
            """
            Assert.That(doc, Has.ErrorSummaryWithErrors("Enter your name"))
            Expected: an error summary with ["Enter your name"]
            But was:  no error summary
            """,
            () => Assert.That(doc, Has.ErrorSummaryWithErrors("Enter your name")));
    }

    [Test]
    public void ErrorSummaryWithErrors_NoExpectedErrors_ThrowsArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() => Has.ErrorSummaryWithErrors());

        Assert.That(ex!.Message, Does.StartWith("At least one error is required. To check there are no errors, use Has.NoErrorSummary."));
    }

    [Test]
    public void NoErrorSummary_NoErrorSummary_Passes()
    {
        var doc = Render.Document("<p>Nothing here</p>");

        Assert.That(doc, Has.NoErrorSummary);
    }

    [Test]
    public async Task NoErrorSummary_ErrorSummary_FailsWithErrorsAndHtml()
    {
        var doc = await RenderAsync("Enter your name");

        AssertFailure.Throws(
            """
            Assert.That(doc, Has.NoErrorSummary)
            Expected: no error summary
            But was:  error summary with ["Enter your name"]
            """,
            () => Assert.That(doc, Has.NoErrorSummary),
            htmlOf: doc.ErrorSummary!.Element);
    }

    [Test]
    public async Task NoErrorSummary_MoreThanOneErrorSummary_FailsWithTheFirst()
    {
        var first = (await RenderAsync("Enter your name")).Body!.InnerHtml;
        var second = (await RenderAsync("Enter an email address")).Body!.InnerHtml;
        var doc = Render.Document(first + second);

        AssertFailure.Throws(
            """
            Assert.That(doc, Has.NoErrorSummary)
            Expected: no error summary
            But was:  error summary with ["Enter your name"]
            """,
            () => Assert.That(doc, Has.NoErrorSummary),
            htmlOf: doc.QuerySelector(".govuk-error-summary"));
    }

    private static Task<IHtmlDocument> RenderAsync(params string[] errors) =>
        Render.DocumentAsync(g => g.GenerateErrorSummaryAsync(new ErrorSummaryOptions
        {
            TitleText = "There is a problem",
            ErrorList = errors.Select((e, i) => new ErrorSummaryOptionsErrorItem { Text = e, Href = $"#Field{i + 1}" }).ToArray()
        }));
}
