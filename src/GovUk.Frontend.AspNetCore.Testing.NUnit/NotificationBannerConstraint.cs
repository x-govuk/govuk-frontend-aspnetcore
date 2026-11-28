using AngleSharp.Dom;

namespace GovUk.Frontend.AspNetCore.Testing.NUnit;

/// <summary>
/// Checks that a notification banner, or a success notification banner, contains some text.
/// </summary>
/// <remarks>
/// <para>
/// Use <see cref="GovUkConstraints.NotificationBannerContaining(string)">Has.NotificationBannerContaining(…)</see> or
/// <see cref="GovUkConstraints.SuccessNotificationBannerContaining(string)">Has.SuccessNotificationBannerContaining(…)</see>
/// to create one. The actual value is the document, or an element to search within.
/// </para>
/// <para>
/// The text has to be a whole line of a banner's content, such as its heading or a paragraph (see
/// <see cref="NotificationBanner.ContentLines"/>), or all of its content. A part of a line doesn't match. Every banner
/// is checked.
/// </para>
/// </remarks>
public sealed class NotificationBannerContainingConstraint : GovUkConstraint<IParentNode>
{
    private readonly string _expectedText;
    private readonly bool _requireSuccess;

    /// <summary>
    /// Creates a new <see cref="NotificationBannerContainingConstraint"/>.
    /// </summary>
    /// <param name="expectedText">The text.</param>
    /// <param name="requireSuccess">Whether the banner has to be the success variant.</param>
    public NotificationBannerContainingConstraint(string expectedText, bool requireSuccess = false)
        : base(expectedText)
    {
        ArgumentNullException.ThrowIfNull(expectedText);

        _expectedText = expectedText;
        _requireSuccess = requireSuccess;
        Description = $"{(requireSuccess ? "a success notification banner" : "a notification banner")} containing {Text.Quote(expectedText)}";
    }

    /// <inheritdoc/>
    public override string Description { get; }

    private protected override GovUkConstraintResult Apply(IParentNode actual)
    {
        var banners = actual.NotificationBanners;

        if (banners.Count == 0)
        {
            return Failure(actual, "no notification banner", actual as INode);
        }

        var containing = banners
            .Where(b => b.Content == _expectedText || b.ContentLines.Contains(_expectedText, StringComparer.Ordinal))
            .ToArray();

        if (containing.Length == 0)
        {
            var lines = Text.List(banners.SelectMany(b => b.ContentLines));

            return Failure(
                actual,
                banners.Count == 1 ? $"notification banner with {lines}" : $"notification banners with {lines}",
                banners.Count == 1 ? banners[0].Element : actual as INode);
        }

        if (!_requireSuccess)
        {
            return Success(actual, $"notification banner containing {Text.Quote(_expectedText)}");
        }

        if (containing.Any(b => b.IsSuccess))
        {
            return Success(actual, $"success notification banner containing {Text.Quote(_expectedText)}");
        }

        return Failure(
            actual,
            $"notification banner with the title {Text.Quote(containing[0].Title)}, which is not the success variant",
            containing[0].Element);
    }
}
