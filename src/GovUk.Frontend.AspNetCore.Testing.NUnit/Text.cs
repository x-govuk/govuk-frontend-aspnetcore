using System.Globalization;
using System.Net;
using AngleSharp.Dom;
using Microsoft.AspNetCore.WebUtilities;

namespace GovUk.Frontend.AspNetCore.Testing.NUnit;

/// <summary>
/// Formats values for failure messages.
/// </summary>
internal static class Text
{
    /// <summary>
    /// The indent NUnit gives every line of a failure message.
    /// </summary>
    public const string Indent = "  ";

    /// <summary>
    /// The width of NUnit's <c>  Expected: </c> and <c>  But was:  </c> prefixes, which continuation lines line up with.
    /// </summary>
    private const int PrefixLength = 12;

    public static string Quote(string? value) => value is null ? "null" : LookupFailure.Quote(value);

    /// <summary>
    /// Formats values as a list, e.g. <c>["Enter your name", "Enter an email address"]</c>.
    /// </summary>
    public static string List(IEnumerable<string> values) => $"[{LookupFailure.QuoteAll(values)}]";

    /// <summary>
    /// Formats a status code with its reason phrase, e.g. <c>302 Found</c>.
    /// </summary>
    public static string StatusCode(HttpStatusCode statusCode)
    {
        var code = (int)statusCode;
        var phrase = ReasonPhrases.GetReasonPhrase(code);

        return phrase.Length == 0 ? code.ToString(CultureInfo.InvariantCulture) : $"{code} {phrase}";
    }

    /// <summary>
    /// Formats a summary list value, which is empty when the row has no value.
    /// </summary>
    public static string Value(string? value) => string.IsNullOrEmpty(value) ? "no value" : Quote(value);

    /// <summary>
    /// Formats summary list rows one per line, e.g. <c>"Name": "Ada"</c>.
    /// </summary>
    public static string Rows(IReadOnlyCollection<(string Key, string? Value)> rows) =>
        string.Join("\n", rows.Select(r => $"{Quote(r.Key)}: {Value(r.Value)}"));

    /// <summary>
    /// Indents every line after the first so it lines up after NUnit's <c>Expected:</c> and <c>But was:</c> prefixes.
    /// </summary>
    public static string IndentContinuationLines(string value) =>
        value.Replace("\n", Environment.NewLine + new string(' ', PrefixLength), StringComparison.Ordinal);

    public static string TypeDescription(Type type) =>
        type == typeof(IParentNode) ? "an IParentNode, such as an IHtmlDocument or an IElement"
            : type == typeof(HttpResponseMessage) ? "an HttpResponseMessage"
            : $"a {type.Name}";
}
