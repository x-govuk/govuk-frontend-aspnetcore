using AngleSharp.Dom;
using NUnit.Framework.Constraints;

namespace GovUk.Frontend.AspNetCore.Testing.NUnit;

/// <summary>
/// Checks that the field with a name shows an error message.
/// </summary>
/// <remarks>
/// <para>
/// Use <see cref="GovUkConstraints.FieldError(string, string)">Has.FieldError(…)</see> to create one.
/// The actual value is the document, or an element to search within.
/// </para>
/// <para>
/// The field can be of any kind. It's found as <see cref="ComponentQueryExtensions.GetFieldByName"/> finds it, so the
/// name is the one the field is submitted with and its model state error is keyed by, e.g. <c>DateOfBirth</c> for a
/// date input, or the name of any of its inputs. The error message is compared without its visually hidden
/// <c>Error:</c> prefix.
/// </para>
/// </remarks>
public sealed class FieldErrorConstraint : GovUkConstraint<IParentNode>
{
    private readonly string _name;
    private readonly string _expectedError;

    /// <summary>
    /// Creates a new <see cref="FieldErrorConstraint"/>.
    /// </summary>
    /// <param name="name">The field's name, e.g. <c>Email</c>.</param>
    /// <param name="expectedError">The error message, e.g. <c>Enter an email address</c>.</param>
    public FieldErrorConstraint(string name, string expectedError)
        : base(name, expectedError)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(expectedError);

        _name = name;
        _expectedError = expectedError;
        Description = $"a field named {Text.Quote(name)} with the error message {Text.Quote(expectedError)}";
    }

    /// <inheritdoc/>
    public override string Description { get; }

    private protected override GovUkConstraintResult Apply(IParentNode actual) =>
        FieldLookup.Apply(this, actual, _name, field => FieldLookup.CheckError(this, actual, field, _expectedError), "Has.ErrorMessage(…)");
}

/// <summary>
/// Checks that the field with a name doesn't show an error message.
/// </summary>
/// <remarks>
/// <para>
/// Use <see cref="GovUkConstraints.NoFieldError(string)">Has.NoFieldError(…)</see> to create one.
/// The actual value is the document, or an element to search within.
/// </para>
/// <para>
/// The field is found as <see cref="ComponentQueryExtensions.GetFieldByName"/> finds it, so the name is the one the
/// field is submitted with and its model state error is keyed by.
/// </para>
/// </remarks>
public sealed class NoFieldErrorConstraint : GovUkConstraint<IParentNode>
{
    private readonly string _name;

    /// <summary>
    /// Creates a new <see cref="NoFieldErrorConstraint"/>.
    /// </summary>
    /// <param name="name">The field's name, e.g. <c>Email</c>.</param>
    public NoFieldErrorConstraint(string name)
        : base(name)
    {
        ArgumentNullException.ThrowIfNull(name);

        _name = name;
        Description = $"a field named {Text.Quote(name)} with no error message";
    }

    /// <inheritdoc/>
    public override string Description { get; }

    private protected override GovUkConstraintResult Apply(IParentNode actual) =>
        FieldLookup.Apply(this, actual, _name, field => FieldLookup.CheckNoError(this, actual, field), "Has.NoErrorMessage");
}

/// <summary>
/// Checks that a field shows an error message.
/// </summary>
/// <remarks>
/// Use <see cref="GovUkConstraints.ErrorMessage(string)">Has.ErrorMessage(…)</see> to create one.
/// The actual value is a <see cref="FormField"/>, e.g. one found by its label or legend with
/// <see cref="ComponentQueryExtensions.GetFieldByLabelOrLegend"/>. The error message is compared without its visually
/// hidden <c>Error:</c> prefix.
/// </remarks>
public sealed class ErrorMessageConstraint : GovUkConstraint<FormField>
{
    private readonly string _expectedError;

    /// <summary>
    /// Creates a new <see cref="ErrorMessageConstraint"/>.
    /// </summary>
    /// <param name="expectedError">The error message, e.g. <c>Enter an email address</c>.</param>
    public ErrorMessageConstraint(string expectedError)
        : base(expectedError)
    {
        ArgumentNullException.ThrowIfNull(expectedError);

        _expectedError = expectedError;
        Description = $"a field with the error message {Text.Quote(expectedError)}";
    }

    /// <inheritdoc/>
    public override string Description { get; }

    private protected override GovUkConstraintResult Apply(FormField actual) =>
        FieldLookup.CheckError(this, actual, actual, _expectedError);
}

/// <summary>
/// Checks that a field doesn't show an error message.
/// </summary>
/// <remarks>
/// Use <see cref="GovUkConstraints">Has.NoErrorMessage</see> to create one.
/// The actual value is a <see cref="FormField"/>, e.g. one found by its label or legend with
/// <see cref="ComponentQueryExtensions.GetFieldByLabelOrLegend"/>.
/// </remarks>
public sealed class NoErrorMessageConstraint : GovUkConstraint<FormField>
{
    /// <summary>
    /// Creates a new <see cref="NoErrorMessageConstraint"/>.
    /// </summary>
    public NoErrorMessageConstraint()
    {
    }

    /// <inheritdoc/>
    public override string Description => "a field with no error message";

    private protected override GovUkConstraintResult Apply(FormField actual) =>
        FieldLookup.CheckNoError(this, actual, actual);
}

internal static class FieldLookup
{
    /// <summary>
    /// Finds the field with the name <paramref name="name"/> and checks it. If there isn't one but there's a field
    /// labelled <paramref name="name"/>, the failure says how to check it by its label instead.
    /// </summary>
    public static GovUkConstraintResult Apply(
        GovUkConstraint<IParentNode> constraint,
        IParentNode actual,
        string name,
        Func<FormField, GovUkConstraintResult> check,
        string fieldConstraint)
    {
        FormField field;

        try
        {
            field = actual.GetFieldByName(name);
        }
        catch (ComponentLookupException ex)
        {
            var hint = !actual.Fields.Any(f => f.Names.Contains(name)) && actual.Fields.Any(f => f.Label == name)
                ? $"there's a field labelled {Text.Quote(name)}; to check it by its label or legend, use " +
                    $"Assert.That(doc.GetFieldByLabelOrLegend({Text.Quote(name)}), {fieldConstraint})"
                : null;

            return new GovUkConstraintResult(constraint, actual, isSuccess: false, ex.Failure.Found, hint, ex.Failure.Html);
        }

        return check(field);
    }

    public static GovUkConstraintResult CheckError(IConstraint constraint, object actual, FormField field, string expectedError) =>
        new(
            constraint,
            actual,
            isSuccess: field.ErrorMessage == expectedError,
            Describe(field),
            html: field.ErrorMessage == expectedError ? null : LookupFailure.FormatHtml(field.Element));

    public static GovUkConstraintResult CheckNoError(IConstraint constraint, object actual, FormField field) =>
        new(
            constraint,
            actual,
            isSuccess: field.ErrorMessage is null,
            Describe(field),
            html: field.ErrorMessage is null ? null : LookupFailure.FormatHtml(field.Element));

    private static string Describe(FormField field) =>
        field.ErrorMessage is null
            ? $"{field} with no error message"
            : $"{field} with the error message {Text.Quote(field.ErrorMessage)}";
}
