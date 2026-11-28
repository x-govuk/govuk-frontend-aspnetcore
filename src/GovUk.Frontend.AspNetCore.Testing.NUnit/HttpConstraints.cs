using System.Net;

namespace GovUk.Frontend.AspNetCore.Testing.NUnit;

/// <summary>
/// Checks that a response has a status code and is HTML.
/// </summary>
/// <remarks>
/// Use <see cref="GovUkConstraints.HtmlResponse(HttpStatusCode)">Is.HtmlResponse(…)</see> to create one. The actual
/// value is an <see cref="HttpResponseMessage"/>. A response with no content type passes, as long as the status code
/// matches. The constraint only reads the headers; parse the document afterwards with
/// <see cref="HttpResponseMessageExtensions.GetHtmlDocumentAsync"/>.
/// </remarks>
public sealed class HtmlResponseConstraint : GovUkConstraint<HttpResponseMessage>
{
    private readonly HttpStatusCode _expectedStatusCode;

    /// <summary>
    /// Creates a new <see cref="HtmlResponseConstraint"/>.
    /// </summary>
    /// <param name="expectedStatusCode">The expected status code.</param>
    public HtmlResponseConstraint(HttpStatusCode expectedStatusCode = HttpStatusCode.OK)
        : base(expectedStatusCode)
    {
        _expectedStatusCode = expectedStatusCode;
        Description = $"an HTML response with the status code {Text.StatusCode(expectedStatusCode)}";
    }

    /// <inheritdoc/>
    public override string Description { get; }

    private protected override GovUkConstraintResult Apply(HttpResponseMessage actual)
    {
        var statusCode = Text.StatusCode(actual.StatusCode);
        var mediaType = actual.Content.Headers.ContentType?.MediaType;

        if (actual.StatusCode != _expectedStatusCode)
        {
            return actual.GetRedirectLocation() is { } location
                ? Failure(actual, $"{statusCode} redirecting to {location}")
                : Failure(actual, mediaType is null ? statusCode : $"{statusCode} with the content type {mediaType}");
        }

        if (mediaType is not null && !mediaType.Equals("text/html", StringComparison.OrdinalIgnoreCase))
        {
            return Failure(actual, $"{statusCode} with the content type {mediaType}");
        }

        return Success(actual, mediaType is null ? statusCode : $"{statusCode} with the content type {mediaType}");
    }
}

/// <summary>
/// Checks that a response redirects to a location.
/// </summary>
/// <remarks>
/// Use <see cref="GovUkConstraints.RedirectTo(string)">Is.RedirectTo(…)</see> to create one. The actual value is an
/// <see cref="HttpResponseMessage"/>. Any of <c>301</c>, <c>302</c>, <c>303</c>, <c>307</c> and <c>308</c> is a
/// redirect. A relative expected location is resolved against the request's URI, as the <c>Location</c> header is, so
/// <c>/next</c> and <c>http://localhost/next</c> both match a redirect to <c>/next</c> from <c>http://localhost/</c>.
/// </remarks>
public sealed class RedirectConstraint : GovUkConstraint<HttpResponseMessage>
{
    private readonly string _expectedLocation;

    /// <summary>
    /// Creates a new <see cref="RedirectConstraint"/>.
    /// </summary>
    /// <param name="expectedLocation">The URL the response should redirect to, relative or absolute.</param>
    public RedirectConstraint(string expectedLocation)
        : base(expectedLocation)
    {
        ArgumentNullException.ThrowIfNull(expectedLocation);

        _expectedLocation = expectedLocation;
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Before the constraint is applied the location is as given; afterwards it's resolved against the request's URI.
    /// </remarks>
    public override string Description => $"a redirect to {ResolvedLocation?.ToString() ?? _expectedLocation}";

    private Uri? ResolvedLocation { get; set; }

    private protected override GovUkConstraintResult Apply(HttpResponseMessage actual)
    {
        var requestUri = actual.RequestMessage?.RequestUri;
        var expected = new Uri(_expectedLocation, UriKind.RelativeOrAbsolute);

        if (!expected.IsAbsoluteUri && requestUri is { IsAbsoluteUri: true })
        {
            expected = new Uri(requestUri, expected);
        }

        ResolvedLocation = expected;

        var statusCode = Text.StatusCode(actual.StatusCode);

        if (!HttpResponseMessageExtensions.IsRedirect(actual))
        {
            return Failure(actual, statusCode);
        }

        if (actual.GetRedirectLocation() is not { } location)
        {
            return Failure(actual, $"{statusCode} with no Location header");
        }

        // Without an absolute request URI to resolve against, relative locations can only be compared as written.
        var matches = expected.IsAbsoluteUri && location.IsAbsoluteUri
            ? Uri.Compare(expected, location, UriComponents.AbsoluteUri, UriFormat.SafeUnescaped, StringComparison.Ordinal) == 0
            : expected.IsAbsoluteUri == location.IsAbsoluteUri && expected.OriginalString == location.OriginalString;

        var description = $"{statusCode} redirecting to {location}";

        return matches ? Success(actual, description) : Failure(actual, description);
    }
}
