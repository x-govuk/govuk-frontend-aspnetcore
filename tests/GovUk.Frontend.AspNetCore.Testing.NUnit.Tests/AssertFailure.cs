using AngleSharp.Dom;

namespace GovUk.Frontend.AspNetCore.Testing.NUnit.Tests;

internal static class AssertFailure
{
    /// <summary>
    /// Checks that <paramref name="assertion"/> fails with exactly <paramref name="expectedMessage"/>, followed by the
    /// HTML of <paramref name="htmlOf"/> if it's given.
    /// </summary>
    /// <param name="expectedMessage">
    /// The message's lines, without the two spaces NUnit indents each one with; this saves repeating them.
    /// </param>
    public static void Throws(string expectedMessage, Action assertion, INode? htmlOf = null)
    {
        var ex = Assert.Throws<AssertionException>(() => assertion());

        Assert.That(ex!.Message, Is.EqualTo(Message(expectedMessage, htmlOf)));
    }

    /// <summary>
    /// Builds a failure message as NUnit writes it: every line indented, ending in a new line, with the HTML of
    /// <paramref name="htmlOf"/> after a blank line.
    /// </summary>
    public static string Message(string expectedMessage, INode? htmlOf = null)
    {
        var lines = expectedMessage.Split('\n').Select(l => "  " + l + Environment.NewLine);
        var message = string.Concat(lines);

        if (htmlOf is not null)
        {
            message += Environment.NewLine + "  HTML:" + Environment.NewLine +
                string.Concat(LookupFailure.FormatHtml(htmlOf)!.Split('\n').Select(l => "  " + l + Environment.NewLine));
        }

        return message;
    }
}
