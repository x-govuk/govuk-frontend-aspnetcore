using AngleSharp.Html.Dom;
using GovUk.Frontend.AspNetCore.ComponentGeneration;
using GovUk.Frontend.AspNetCore.Testing.Tests;
using Microsoft.AspNetCore.Html;

namespace GovUk.Frontend.AspNetCore.Testing.NUnit.Tests;

public class NotificationBannerConstraintTests
{
    private const string SuccessHtml =
        "<h3 class=\"govuk-notification-banner__heading\">Training outcome recorded</h3>" +
        "<p class=\"govuk-body\">Contact us if you think there’s a problem.</p>";

    [TestCase("Training outcome recorded")]
    [TestCase("Contact us if you think there’s a problem.")]
    [TestCase("Training outcome recorded Contact us if you think there’s a problem.")]
    public async Task NotificationBannerContaining_WholeLineOrContent_Passes(string expectedText)
    {
        var doc = await RenderAsync(new NotificationBannerOptions { Type = "success", Html = new HtmlString(SuccessHtml) });

        Assert.That(doc, Has.NotificationBannerContaining(expectedText));
    }

    [Test]
    public async Task NotificationBannerContaining_PartOfALine_FailsWithLinesAndHtml()
    {
        var doc = await RenderAsync(new NotificationBannerOptions { Type = "success", Html = new HtmlString(SuccessHtml) });

        AssertFailure.Throws(
            """
            Assert.That(doc, Has.NotificationBannerContaining("Training outcome"))
            Expected: a notification banner containing "Training outcome"
            But was:  notification banner with ["Training outcome recorded", "Contact us if you think there’s a problem."]
            """,
            () => Assert.That(doc, Has.NotificationBannerContaining("Training outcome")),
            htmlOf: doc.NotificationBanner!.Element);
    }

    [Test]
    public async Task NotificationBannerContaining_MoreThanOneBanner_ChecksEach()
    {
        var doc = await RenderAsync(
            new NotificationBannerOptions { Text = "You have 7 days left to send your application." },
            new NotificationBannerOptions { Type = "success", Html = new HtmlString(SuccessHtml) });

        Assert.That(doc, Has.NotificationBannerContaining("You have 7 days left to send your application."));
        Assert.That(doc, Has.NotificationBannerContaining("Training outcome recorded"));

        AssertFailure.Throws(
            """
            Assert.That(doc, Has.NotificationBannerContaining("Application sent"))
            Expected: a notification banner containing "Application sent"
            But was:  notification banners with ["You have 7 days left to send your application.", "Training outcome recorded", "Contact us if you think there’s a problem."]
            """,
            () => Assert.That(doc, Has.NotificationBannerContaining("Application sent")));
    }

    [Test]
    public void NotificationBannerContaining_NoBanner_Fails()
    {
        var doc = Render.Document("<p>Nothing here</p>");

        AssertFailure.Throws(
            """
            Assert.That(doc, Has.NotificationBannerContaining("Training outcome recorded"))
            Expected: a notification banner containing "Training outcome recorded"
            But was:  no notification banner
            """,
            () => Assert.That(doc, Has.NotificationBannerContaining("Training outcome recorded")));
    }

    [Test]
    public async Task SuccessNotificationBannerContaining_SuccessBanner_Passes()
    {
        var doc = await RenderAsync(new NotificationBannerOptions { Type = "success", Html = new HtmlString(SuccessHtml) });

        Assert.That(doc, Has.SuccessNotificationBannerContaining("Training outcome recorded"));
    }

    [Test]
    public async Task SuccessNotificationBannerContaining_NotSuccessVariant_FailsWithTitleAndHtml()
    {
        var doc = await RenderAsync(new NotificationBannerOptions { Text = "Training outcome recorded" });

        AssertFailure.Throws(
            """
            Assert.That(doc, Has.SuccessNotificationBannerContaining("Training outcome recorded"))
            Expected: a success notification banner containing "Training outcome recorded"
            But was:  notification banner with the title "Important", which is not the success variant
            """,
            () => Assert.That(doc, Has.SuccessNotificationBannerContaining("Training outcome recorded")),
            htmlOf: doc.NotificationBanner!.Element);
    }

    [Test]
    public void SuccessNotificationBannerContaining_NoBanner_Fails()
    {
        var doc = Render.Document("<p>Nothing here</p>");

        AssertFailure.Throws(
            """
            Assert.That(doc, Has.SuccessNotificationBannerContaining("Training outcome recorded"))
            Expected: a success notification banner containing "Training outcome recorded"
            But was:  no notification banner
            """,
            () => Assert.That(doc, Has.SuccessNotificationBannerContaining("Training outcome recorded")));
    }

    private static Task<IHtmlDocument> RenderAsync(params NotificationBannerOptions[] banners) =>
        Render.DocumentAsync(banners
            .Select<NotificationBannerOptions, Func<DefaultComponentGenerator, ValueTask<GovUkComponent>>>(b => g => g.GenerateNotificationBannerAsync(b))
            .ToArray());
}
