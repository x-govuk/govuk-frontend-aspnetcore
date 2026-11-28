using System.Net;
using System.Net.Http.Headers;

namespace GovUk.Frontend.AspNetCore.Testing.NUnit.Tests;

public class HttpConstraintTests
{
    [Test]
    public void HtmlResponse_HtmlWithExpectedStatusCode_Passes()
    {
        using var response = Response(HttpStatusCode.OK, "text/html");

        Assert.That(response, Is.HtmlResponse());
    }

    [Test]
    public void HtmlResponse_NoContentType_Passes()
    {
        using var response = Response(HttpStatusCode.OK, contentType: null);

        Assert.That(response, Is.HtmlResponse());
    }

    [Test]
    public void HtmlResponse_OtherStatusCodeExpected_ChecksThatOne()
    {
        using var response = Response(HttpStatusCode.OK, "text/html");

        AssertFailure.Throws(
            """
            Assert.That(response, Is.HtmlResponse(HttpStatusCode.BadRequest))
            Expected: an HTML response with the status code 400 Bad Request
            But was:  200 OK with the content type text/html
            """,
            () => Assert.That(response, Is.HtmlResponse(HttpStatusCode.BadRequest)));
    }

    [Test]
    public void HtmlResponse_Redirect_FailsWithLocation()
    {
        using var response = Response(HttpStatusCode.Found, contentType: null);
        response.Headers.Location = new Uri("/next", UriKind.Relative);

        AssertFailure.Throws(
            """
            Assert.That(response, Is.HtmlResponse())
            Expected: an HTML response with the status code 200 OK
            But was:  302 Found redirecting to http://localhost/next
            """,
            () => Assert.That(response, Is.HtmlResponse()));
    }

    [Test]
    public void HtmlResponse_NotHtml_Fails()
    {
        using var response = Response(HttpStatusCode.OK, "text/plain");

        AssertFailure.Throws(
            """
            Assert.That(response, Is.HtmlResponse())
            Expected: an HTML response with the status code 200 OK
            But was:  200 OK with the content type text/plain
            """,
            () => Assert.That(response, Is.HtmlResponse()));
    }

    [TestCase("/next")]
    [TestCase("http://localhost/next")]
    public void RedirectTo_MatchingLocation_Passes(string expectedLocation)
    {
        using var response = Redirect(HttpStatusCode.Found, "/next");

        Assert.That(response, Is.RedirectTo(expectedLocation));
    }

    [TestCase(HttpStatusCode.MovedPermanently)]
    [TestCase(HttpStatusCode.SeeOther)]
    [TestCase(HttpStatusCode.TemporaryRedirect)]
    [TestCase(HttpStatusCode.PermanentRedirect)]
    public void RedirectTo_OtherRedirectStatusCodes_Pass(HttpStatusCode statusCode)
    {
        using var response = Redirect(statusCode, "/next");

        Assert.That(response, Is.RedirectTo("/next"));
    }

    [Test]
    public void RedirectTo_DifferentLocation_FailsWithResolvedLocations()
    {
        using var response = Redirect(HttpStatusCode.Found, "/next");

        AssertFailure.Throws(
            """
            Assert.That(response, Is.RedirectTo("/other"))
            Expected: a redirect to http://localhost/other
            But was:  302 Found redirecting to http://localhost/next
            """,
            () => Assert.That(response, Is.RedirectTo("/other")));
    }

    [Test]
    public void RedirectTo_NotARedirect_Fails()
    {
        using var response = Response(HttpStatusCode.OK, "text/html");

        AssertFailure.Throws(
            """
            Assert.That(response, Is.RedirectTo("/next"))
            Expected: a redirect to http://localhost/next
            But was:  200 OK
            """,
            () => Assert.That(response, Is.RedirectTo("/next")));
    }

    [Test]
    public void RedirectTo_NoLocationHeader_Fails()
    {
        using var response = Response(HttpStatusCode.Found, contentType: null);

        AssertFailure.Throws(
            """
            Assert.That(response, Is.RedirectTo("/next"))
            Expected: a redirect to http://localhost/next
            But was:  302 Found with no Location header
            """,
            () => Assert.That(response, Is.RedirectTo("/next")));
    }

    [Test]
    public void RedirectTo_WithoutRequest_ComparesRelativeLocationsAsWritten()
    {
        using var response = new HttpResponseMessage(HttpStatusCode.Found);
        response.Headers.Location = new Uri("/next", UriKind.Relative);

        Assert.That(response, Is.RedirectTo("/next"));

        AssertFailure.Throws(
            """
            Assert.That(response, Is.RedirectTo("/other"))
            Expected: a redirect to /other
            But was:  302 Found redirecting to /next
            """,
            () => Assert.That(response, Is.RedirectTo("/other")));
    }

    private static HttpResponseMessage Response(HttpStatusCode statusCode, string? contentType)
    {
        var response = new HttpResponseMessage(statusCode)
        {
            RequestMessage = new HttpRequestMessage(HttpMethod.Get, "http://localhost/start"),
            Content = new ByteArrayContent([]),
        };

        if (contentType is not null)
        {
            response.Content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        }

        return response;
    }

    private static HttpResponseMessage Redirect(HttpStatusCode statusCode, string location)
    {
        var response = Response(statusCode, contentType: null);
        response.Headers.Location = new Uri(location, UriKind.RelativeOrAbsolute);

        return response;
    }
}
