using System.Net;
using AngleSharp.Html.Dom;
using GovUk.Frontend.AspNetCore.ComponentGeneration;
using GovUk.Frontend.AspNetCore.Testing.Tests;

namespace GovUk.Frontend.AspNetCore.Testing.NUnit.Tests;

/// <summary>
/// The constraints combined with NUnit's own operators, and inside <c>Assert.Multiple</c>.
/// </summary>
public class CombinedConstraintTests
{
    [Test]
    public async Task No_ErrorNotListed_Passes()
    {
        var doc = await RenderAsync("Enter your name");

        Assert.That(doc, Has.No.ErrorSummaryContaining("Enter an email address"));
    }

    [Test]
    public async Task No_ErrorListed_FailsWithTheDocumentFormatted()
    {
        var doc = await RenderAsync("Enter your name");

        // NUnit's NotConstraint writes the actual value with the value formatter, not the constraint's own text.
        AssertFailure.Throws(
            """
            Assert.That(doc, Has.No.ErrorSummaryContaining("Enter your name"))
            Expected: not an error summary containing "Enter your name"
            But was:  <HTML document "Test">
            """,
            () => Assert.That(doc, Has.No.ErrorSummaryContaining("Enter your name")));
    }

    [Test]
    public async Task Or_NeitherMatches_FailsWithTheDocumentFormatted()
    {
        var doc = await RenderAsync("Enter your name");

        AssertFailure.Throws(
            """
            Assert.That(doc, Has.ErrorSummaryContaining("Enter an email address").Or.ErrorSummaryContaining("Enter a phone number"))
            Expected: an error summary containing "Enter an email address" or an error summary containing "Enter a phone number"
            But was:  <HTML document "Test">
            """,
            () => Assert.That(doc, Has.ErrorSummaryContaining("Enter an email address").Or.ErrorSummaryContaining("Enter a phone number")));
    }

    [Test]
    public async Task Or_OneMatches_Passes()
    {
        var doc = await RenderAsync("Enter your name");

        Assert.That(doc, Has.ErrorSummaryContaining("Enter an email address").Or.ErrorSummaryContaining("Enter your name"));
    }

    [Test]
    public async Task And_SecondFails_FailsWithItsOwnText()
    {
        var doc = await RenderAsync("Enter your name");

        // NUnit's AndConstraint writes the failing constraint's result, so its own text and HTML are kept.
        AssertFailure.Throws(
            """
            Assert.That(doc, Has.ErrorSummaryContaining("Enter your name").And.FieldError("Email", "Enter an email address"))
            Expected: an error summary containing "Enter your name" and a field named "Email" with the error message "Enter an email address"
            But was:  no fields
            """,
            () => Assert.That(doc, Has.ErrorSummaryContaining("Enter your name").And.FieldError("Email", "Enter an email address")));
    }

    [Test]
    public void IsNot_Html_FailsWithTheResponseFormatted()
    {
        using var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            RequestMessage = new HttpRequestMessage(HttpMethod.Get, "http://localhost/start"),
            Content = new StringContent("<p>Hi</p>", System.Text.Encoding.UTF8, "text/html"),
        };

        AssertFailure.Throws(
            """
            Assert.That(response, Is.Not.HtmlResponse())
            Expected: not an HTML response with the status code 200 OK
            But was:  <200 OK response from http://localhost/start with the content type text/html>
            """,
            () => Assert.That(response, Is.Not.HtmlResponse()));
    }

    [Test]
    public async Task Multiple_ReportsEveryFailure()
    {
        var doc = await RenderAsync("Enter your name");

        var ex = Assert.Throws<MultipleAssertException>(() => Assert.Multiple(() =>
        {
            Assert.That(doc, Has.ErrorSummaryContaining("Enter an email address"));
            Assert.That(doc, Has.NoErrorSummary);
        }));

        // Each failure is reported in full, numbered.
        Assert.That(
            ex!.Message,
            Does.Contain("1) " + AssertFailure.Message(
                """
                Assert.That(doc, Has.ErrorSummaryContaining("Enter an email address"))
                Expected: an error summary containing "Enter an email address"
                But was:  error summary with ["Enter your name"]
                """,
                htmlOf: doc.ErrorSummary!.Element)));
        Assert.That(
            ex.Message,
            Does.Contain("2) " + AssertFailure.Message(
                """
                Assert.That(doc, Has.NoErrorSummary)
                Expected: no error summary
                But was:  error summary with ["Enter your name"]
                """,
                htmlOf: doc.ErrorSummary!.Element)));
    }

    [Test]
    public async Task EnterMultipleScope_ReportsEveryFailure()
    {
        var doc = await RenderAsync("Enter your name");

        var ex = Assert.Throws<MultipleAssertException>(() =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(doc, Has.NoErrorSummary);
                Assert.That(doc, Has.NotificationBannerContaining("Application sent"));
            }
        });

        Assert.That(ex!.Message, Does.Contain("1) " + AssertFailure.Message(
            """
            Assert.That(doc, Has.NoErrorSummary)
            Expected: no error summary
            But was:  error summary with ["Enter your name"]
            """,
            htmlOf: doc.ErrorSummary!.Element)));
        Assert.That(ex.Message, Does.Contain("2) " + AssertFailure.Message(
            """
            Assert.That(doc, Has.NotificationBannerContaining("Application sent"))
            Expected: a notification banner containing "Application sent"
            But was:  no notification banner
            """)));
    }

    [Test]
    public void NullActualValue_Fails()
    {
        IHtmlDocument? doc = null;

        AssertFailure.Throws(
            """
            Assert.That(doc, Has.NoErrorSummary)
            Expected: no error summary
            But was:  null
            """,
            () => Assert.That(doc, Has.NoErrorSummary));
    }

    [Test]
    public void WrongActualType_ThrowsArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() => Assert.That("<p>Hi</p>", Has.NoErrorSummary));

        Assert.That(
            ex!.Message,
            Does.StartWith("The actual value must be an IParentNode, such as an IHtmlDocument or an IElement, but was System.String."));
    }

    private static Task<IHtmlDocument> RenderAsync(params string[] errors) =>
        Render.DocumentAsync(g => g.GenerateErrorSummaryAsync(new ErrorSummaryOptions
        {
            TitleText = "There is a problem",
            ErrorList = errors.Select((e, i) => new ErrorSummaryOptionsErrorItem { Text = e, Href = $"#Field{i + 1}" }).ToArray()
        }));
}
