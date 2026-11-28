using System.Text;
using AngleSharp.Dom;
using NUnit.Framework;
using NUnit.Framework.Constraints;
using NUnit.Framework.Interfaces;
using NUnit.Framework.Internal;

namespace GovUk.Frontend.AspNetCore.Testing.NUnit;

/// <summary>
/// Registers NUnit value formatters for documents, elements, form fields and responses, so they read well in failure
/// messages.
/// </summary>
/// <remarks>
/// <para>
/// The GOV.UK constraints describe the actual value themselves, but NUnit's combined constraints (<c>Not</c>,
/// <c>Or</c>) format it with NUnit's value formatter, which would otherwise print a document as
/// <c>&lt;AngleSharp.Html.Dom.HtmlDocument&gt;</c>.
/// </para>
/// <para>
/// The package adds this attribute to the assembly of any project that references it. Apply it to an assembly,
/// fixture or test to register the formatters there by hand, e.g. if the project doesn't generate assembly attributes.
/// </para>
/// </remarks>
[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
public sealed class GovUkValueFormattersAttribute : NUnitAttribute, IApplyToContext
{
    /// <inheritdoc/>
    public void ApplyToContext(TestExecutionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        context.AddFormatter(ValueFormatters.Create);
    }
}

internal static class ValueFormatters
{
    public static ValueFormatter Create(ValueFormatter next) => value => Format(value) ?? next(value);

    public static string? Format(object? value) => value switch
    {
        IDocument document => FormatDocument(document),
        IElement element => FormatStartTag(element),
        FormField field => $"<{field}>",
        HttpResponseMessage response => FormatResponse(response),
        _ => null,
    };

    private static string FormatDocument(IDocument document)
    {
        var sb = new StringBuilder("<HTML document");

        if (!string.IsNullOrWhiteSpace(document.Title))
        {
            sb.Append(' ').Append(Text.Quote(document.Title.Trim()));
        }

        if (document.Url is { Length: > 0 } url && url != "about:blank")
        {
            sb.Append(" at ").Append(url);
        }

        return sb.Append('>').ToString();
    }

    private static string FormatStartTag(IElement element)
    {
        var sb = new StringBuilder("<").Append(element.LocalName);

        foreach (var attribute in element.Attributes)
        {
            sb.Append(' ').Append(attribute.Name).Append("=\"").Append(attribute.Value).Append('"');
        }

        return sb.Append('>').ToString();
    }

    private static string FormatResponse(HttpResponseMessage response)
    {
        var sb = new StringBuilder("<").Append(Text.StatusCode(response.StatusCode)).Append(" response");

        if (response.RequestMessage?.RequestUri is { } requestUri)
        {
            sb.Append(" from ").Append(requestUri);
        }

        if (response.GetRedirectLocation() is { } location)
        {
            sb.Append(" redirecting to ").Append(location);
        }
        else if (response.Content.Headers.ContentType?.MediaType is { } mediaType)
        {
            sb.Append(" with the content type ").Append(mediaType);
        }

        return sb.Append('>').ToString();
    }
}
