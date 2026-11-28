using AngleSharp.Dom;
using NUnit.Framework.Constraints;

namespace GovUk.Frontend.AspNetCore.Testing.NUnit;

/// <summary>
/// The base class for the GOV.UK Frontend constraints.
/// </summary>
/// <typeparam name="TActual">The type of the actual value the constraint applies to.</typeparam>
public abstract class GovUkConstraint<TActual> : Constraint
    where TActual : class
{
    private protected GovUkConstraint(params object?[] args)
        : base(args)
    {
    }

    /// <inheritdoc/>
    public override ConstraintResult ApplyTo<T>(T actual)
    {
        if (actual is null)
        {
            return new GovUkConstraintResult(this, null, isSuccess: false, "null");
        }

        if (actual is not TActual typed)
        {
            throw new ArgumentException(
                $"The actual value must be {Text.TypeDescription(typeof(TActual))}, but was {actual.GetType()}.",
                nameof(actual));
        }

        return Apply(typed);
    }

    private protected abstract GovUkConstraintResult Apply(TActual actual);

    /// <summary>
    /// Creates the result for a failed lookup in the core package.
    /// </summary>
    private protected GovUkConstraintResult FromLookup(object actual, LookupFailure failure, string? hint = null) =>
        new(this, actual, isSuccess: false, failure.Found, hint, failure.Html);

    private protected GovUkConstraintResult Success(object actual, string actualText) =>
        new(this, actual, isSuccess: true, actualText);

    private protected GovUkConstraintResult Failure(object actual, string actualText, INode? htmlOf = null, string? hint = null) =>
        new(this, actual, isSuccess: false, actualText, hint, htmlOf is null ? null : LookupFailure.FormatHtml(htmlOf));
}

/// <summary>
/// A constraint result that describes the actual value in its own words, and adds a hint and the HTML that was checked
/// below NUnit's <c>Expected:</c> and <c>But was:</c> lines.
/// </summary>
internal sealed class GovUkConstraintResult(
    IConstraint constraint,
    object? actualValue,
    bool isSuccess,
    string actualText,
    string? hint = null,
    string? html = null)
    : ConstraintResult(constraint, actualValue, isSuccess)
{
    public string ActualText { get; } = actualText;

    public string? Hint { get; } = hint;

    public string? Html { get; } = html;

    public override void WriteActualValueTo(MessageWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);

        writer.Write(Text.IndentContinuationLines(ActualText));
    }

    public override void WriteAdditionalLinesTo(MessageWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);

        if (Hint is not null)
        {
            writer.WriteLine(Text.Indent + "Hint:     " + Text.IndentContinuationLines(Hint));
        }

        if (Html is not null)
        {
            writer.WriteLine();
            writer.WriteLine(Text.Indent + "HTML:");

            foreach (var line in Html.Split('\n'))
            {
                writer.WriteLine(Text.Indent + line);
            }
        }
    }
}
