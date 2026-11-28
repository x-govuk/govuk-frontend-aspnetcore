using System.Globalization;
using AngleSharp.Dom;

namespace GovUk.Frontend.AspNetCore.Testing.NUnit;

/// <summary>
/// Checks that there's a summary list row with a key and, optionally, a value.
/// </summary>
/// <remarks>
/// <para>
/// Use <see cref="GovUkConstraints.SummaryListRowWithKey(string)">Has.SummaryListRowWithKey(…)</see> to create one,
/// and <see cref="WithValue"/> to check the row's value. The actual value is the document, or an element to search
/// within.
/// </para>
/// <para>
/// The row is found as <see cref="ComponentQueryExtensions.GetSummaryListRowByKey"/> finds it, across every summary
/// list in the actual value; to check a row in a particular card, pass the card's <see cref="SummaryCard.Element"/>.
/// The value is compared with <see cref="SummaryListRow.Value"/>, which has its lines joined with spaces.
/// </para>
/// </remarks>
public sealed class SummaryListRowConstraint : GovUkConstraint<IParentNode>
{
    private readonly string _key;
    private bool _checkValue;
    private string? _expectedValue;

    /// <summary>
    /// Creates a new <see cref="SummaryListRowConstraint"/>.
    /// </summary>
    /// <param name="key">The row's key, e.g. <c>Email address</c>.</param>
    public SummaryListRowConstraint(string key)
        : base(key)
    {
        ArgumentNullException.ThrowIfNull(key);

        _key = key;
    }

    /// <inheritdoc/>
    public override string Description =>
        _checkValue
            ? $"a summary list row with the key {Text.Quote(_key)} and {(string.IsNullOrEmpty(_expectedValue) ? "no value" : $"the value {Text.Quote(_expectedValue)}")}"
            : $"a summary list row with the key {Text.Quote(_key)}";

    /// <summary>
    /// Checks the row's value too.
    /// </summary>
    /// <param name="expectedValue">
    /// The row's value, or <see langword="null"/> or an empty string if the row has no value.
    /// </param>
    /// <returns>This constraint.</returns>
    public SummaryListRowConstraint WithValue(string? expectedValue)
    {
        _checkValue = true;
        _expectedValue = expectedValue;

        return this;
    }

    private protected override GovUkConstraintResult Apply(IParentNode actual)
    {
        SummaryListRow row;

        try
        {
            row = actual.GetSummaryListRowByKey(_key);
        }
        catch (ComponentLookupException ex)
        {
            return FromLookup(actual, ex.Failure);
        }

        var description = string.IsNullOrEmpty(row.Value) ? "a row with no value" : $"a row with the value {Text.Quote(row.Value)}";

        return !_checkValue || row.Value == (_expectedValue ?? "")
            ? Success(actual, description)
            : Failure(actual, description, row.Element);
    }
}

/// <summary>
/// Checks that a summary list has exactly these rows, in this order.
/// </summary>
/// <remarks>
/// Use <see cref="GovUkConstraints">Has.SummaryListWithRows(…)</see> to create one. The actual
/// value must contain exactly one summary list; to check one of several, pass its card's
/// <see cref="SummaryCard.Element"/> or another element that contains only that list. Values are compared with
/// <see cref="SummaryListRow.Value"/>, which has its lines joined with spaces.
/// </remarks>
public sealed class SummaryListWithRowsConstraint : GovUkConstraint<IParentNode>
{
    private readonly (string Key, string Value)[] _expectedRows;

    /// <summary>
    /// Creates a new <see cref="SummaryListWithRowsConstraint"/>.
    /// </summary>
    /// <param name="expectedRows">
    /// The rows' keys and values, in order; a <see langword="null"/> or empty value is a row with no value.
    /// </param>
    public SummaryListWithRowsConstraint(params (string Key, string? Value)[] expectedRows)
        : base(expectedRows)
    {
        ArgumentNullException.ThrowIfNull(expectedRows);

        _expectedRows = [.. expectedRows.Select(r => (r.Key, r.Value ?? ""))];
        Description = Text.IndentContinuationLines(DescribeRows("a summary list with", expectedRows));
    }

    /// <inheritdoc/>
    public override string Description { get; }

    private protected override GovUkConstraintResult Apply(IParentNode actual)
    {
        var lists = actual.SummaryLists;

        if (lists.Count == 0)
        {
            return Failure(actual, "no summary lists", actual as INode);
        }

        if (lists.Count > 1)
        {
            return Failure(
                actual,
                $"{lists.Count.ToString(CultureInfo.InvariantCulture)} summary lists",
                actual as INode,
                hint: "pass a summary card's Element, or another element that contains one summary list");
        }

        var list = lists[0];
        var actualRows = list.Rows.Select(r => (r.Key, r.Value)).ToArray();
        var description = DescribeRows("summary list with", [.. actualRows.Select(r => (r.Key, (string?)r.Value))]);

        return actualRows.SequenceEqual(_expectedRows)
            ? Success(actual, description)
            : Failure(actual, description, list.Element);
    }

    private static string DescribeRows(string prefix, (string Key, string? Value)[] rows) =>
        rows.Length == 0 ? $"{prefix} no rows" : $"{prefix} the rows\n{Text.Rows(rows)}";
}
