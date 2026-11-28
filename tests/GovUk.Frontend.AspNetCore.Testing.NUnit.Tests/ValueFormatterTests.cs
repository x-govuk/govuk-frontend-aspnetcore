using System.Net;
using AngleSharp.Html.Parser;
using GovUk.Frontend.AspNetCore.ComponentGeneration;
using GovUk.Frontend.AspNetCore.Testing.Tests;

namespace GovUk.Frontend.AspNetCore.Testing.NUnit.Tests;

/// <summary>
/// The formatters that <see cref="GovUkValueFormattersAttribute"/> registers. This project applies the attribute to its
/// assembly as the package does, so these also check NUnit applies it to every test.
/// </summary>
public class ValueFormatterTests
{
    [Test]
    public void Document_WithTitleAndAddress_IncludesBoth()
    {
        var doc = new HtmlParser().ParseDocument("<html><head><title> Apply </title></head><body></body></html>");
        doc.Location.Href = "http://localhost/apply";

        Assert.That(Format(doc), Is.EqualTo("<HTML document \"Apply\" at http://localhost/apply>"));
    }

    [Test]
    public void Document_WithoutTitleOrAddress_SaysWhatItIs()
    {
        var doc = new HtmlParser().ParseDocument("<p>Hi</p>");

        Assert.That(Format(doc), Is.EqualTo("<HTML document>"));
    }

    [Test]
    public void Element_IsItsStartTag()
    {
        var doc = Render.Document("<div class=\"govuk-summary-card\" id=\"card\"><p>Hi</p></div>");

        Assert.That(Format(doc.QuerySelector("div")), Is.EqualTo("<div class=\"govuk-summary-card\" id=\"card\">"));
    }

    [Test]
    public async Task Field_IsItsKindAndLabel()
    {
        var doc = await Render.DocumentAsync(g => g.GenerateInputAsync(new InputOptions
        {
            Id = "email",
            Name = "Email",
            Label = new LabelOptions { Text = "Email address" }
        }));

        Assert.That(Format(doc.GetFieldByName("Email")), Is.EqualTo("<Text input: Email address>"));
    }

    [Test]
    public void Response_Redirect_IncludesLocation()
    {
        using var response = new HttpResponseMessage(HttpStatusCode.Found)
        {
            RequestMessage = new HttpRequestMessage(HttpMethod.Post, "http://localhost/apply"),
        };
        response.Headers.Location = new Uri("/next", UriKind.Relative);

        Assert.That(Format(response), Is.EqualTo("<302 Found response from http://localhost/apply redirecting to http://localhost/next>"));
    }

    [Test]
    public void OtherValues_AreLeftToNUnit()
    {
        Assert.That(Format("text"), Is.EqualTo("\"text\""));
    }

    [Test]
    public void Attribute_IsInEffectInTests()
    {
        // The formatter goes through NUnit's own Is.EqualTo, which formats the actual value with the current context's
        // formatters.
        var doc = new HtmlParser().ParseDocument("<p>Hi</p>");

        var ex = Assert.Throws<AssertionException>(() => Assert.That(doc, Is.Null));

        Assert.That(ex!.Message, Does.Contain("But was:  <HTML document>"));
    }

    private static string Format(object? value)
    {
        // The way NUnit formats a value in a failure message, with the current test's formatters.
        using var writer = new global::NUnit.Framework.Internal.TextMessageWriter();
        writer.WriteActualValue(value);

        return writer.ToString();
    }
}
