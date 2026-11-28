using AngleSharp.Dom;

namespace GovUk.Frontend.AspNetCore.Testing.NUnit;

/// <summary>
/// Checks that the error summary lists an error.
/// </summary>
/// <remarks>
/// Use <see cref="GovUkConstraints.ErrorSummaryContaining(string)">Has.ErrorSummaryContaining(…)</see> to create one.
/// The actual value is the document, or an element to search within.
/// </remarks>
public sealed class ErrorSummaryContainingConstraint : GovUkConstraint<IParentNode>
{
    private readonly string _expectedError;

    /// <summary>
    /// Creates a new <see cref="ErrorSummaryContainingConstraint"/>.
    /// </summary>
    /// <param name="expectedError">The error's text, e.g. <c>Enter your name</c>.</param>
    public ErrorSummaryContainingConstraint(string expectedError)
        : base(expectedError)
    {
        ArgumentNullException.ThrowIfNull(expectedError);

        _expectedError = expectedError;
        Description = $"an error summary containing {Text.Quote(expectedError)}";
    }

    /// <inheritdoc/>
    public override string Description { get; }

    private protected override GovUkConstraintResult Apply(IParentNode actual) =>
        ErrorSummaryLookup.Apply(this, actual, summary => summary.Items.Any(i => i.Text == _expectedError));
}

/// <summary>
/// Checks that the error summary lists exactly these errors, in this order.
/// </summary>
/// <remarks>
/// Use <see cref="GovUkConstraints.ErrorSummaryWithErrors(string[])">Has.ErrorSummaryWithErrors(…)</see> to create
/// one. The actual value is the document, or an element to search within.
/// </remarks>
public sealed class ErrorSummaryWithErrorsConstraint : GovUkConstraint<IParentNode>
{
    private readonly string[] _expectedErrors;

    /// <summary>
    /// Creates a new <see cref="ErrorSummaryWithErrorsConstraint"/>.
    /// </summary>
    /// <param name="expectedErrors">The errors' text, in the order they should be listed.</param>
    /// <exception cref="ArgumentException"><paramref name="expectedErrors"/> is empty.</exception>
    public ErrorSummaryWithErrorsConstraint(params string[] expectedErrors)
        : base(expectedErrors)
    {
        ArgumentNullException.ThrowIfNull(expectedErrors);

        if (expectedErrors.Length == 0)
        {
            throw new ArgumentException(
                "At least one error is required. To check there are no errors, use Has.NoErrorSummary.",
                nameof(expectedErrors));
        }

        _expectedErrors = [.. expectedErrors];
        Description = $"an error summary with {Text.List(expectedErrors)}";
    }

    /// <inheritdoc/>
    public override string Description { get; }

    private protected override GovUkConstraintResult Apply(IParentNode actual) =>
        ErrorSummaryLookup.Apply(
            this,
            actual,
            summary => summary.Items.Select(i => i.Text).SequenceEqual(_expectedErrors, StringComparer.Ordinal));
}

/// <summary>
/// Checks that there's no error summary.
/// </summary>
/// <remarks>
/// Use <see cref="GovUkConstraints">Has.NoErrorSummary</see> to create one.
/// The actual value is the document, or an element to search within.
/// </remarks>
public sealed class NoErrorSummaryConstraint : GovUkConstraint<IParentNode>
{
    /// <summary>
    /// Creates a new <see cref="NoErrorSummaryConstraint"/>.
    /// </summary>
    public NoErrorSummaryConstraint()
    {
    }

    /// <inheritdoc/>
    public override string Description => "no error summary";

    private protected override GovUkConstraintResult Apply(IParentNode actual)
    {
        // Not the ErrorSummary property, which would report more than one summary as a lookup failure.
        if (actual.QuerySelector(ErrorSummary.Selector) is { } element)
        {
            return Failure(actual, ErrorSummaryLookup.Describe(new ErrorSummary(element)), element);
        }

        return Success(actual, "no error summary");
    }
}

internal static class ErrorSummaryLookup
{
    public static string Describe(ErrorSummary summary) => $"error summary with {Text.List(summary.Items.Select(i => i.Text))}";

    public static GovUkConstraintResult Apply(
        GovUkConstraint<IParentNode> constraint,
        IParentNode actual,
        Func<ErrorSummary, bool> matches)
    {
        ErrorSummary? summary;

        try
        {
            summary = actual.ErrorSummary;
        }
        catch (ComponentLookupException ex)
        {
            return new GovUkConstraintResult(constraint, actual, isSuccess: false, ex.Failure.Found, html: ex.Failure.Html);
        }

        if (summary is null)
        {
            return new GovUkConstraintResult(
                constraint,
                actual,
                isSuccess: false,
                "no error summary",
                html: actual is INode node ? LookupFailure.FormatHtml(node) : null);
        }

        var isSuccess = matches(summary);

        return new GovUkConstraintResult(
            constraint,
            actual,
            isSuccess,
            Describe(summary),
            html: isSuccess ? null : LookupFailure.FormatHtml(summary.Element));
    }
}
