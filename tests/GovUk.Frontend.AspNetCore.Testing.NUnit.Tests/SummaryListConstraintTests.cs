using AngleSharp.Html.Dom;
using GovUk.Frontend.AspNetCore.ComponentGeneration;
using GovUk.Frontend.AspNetCore.Testing.Tests;
using Microsoft.AspNetCore.Html;

namespace GovUk.Frontend.AspNetCore.Testing.NUnit.Tests;

public class SummaryListConstraintTests
{
    [Test]
    public async Task SummaryListRowWithKey_RowExists_Passes()
    {
        var doc = await RenderListAsync(Row("Name", "Sarah Philips"));

        Assert.That(doc, Has.SummaryListRowWithKey("Name"));
    }

    [Test]
    public async Task SummaryListRowWithKey_ValueMatches_Passes()
    {
        var doc = await RenderListAsync(Row("Name", "Sarah Philips"), Row("Phone", "07700 900457"));

        Assert.That(doc, Has.SummaryListRowWithKey("Phone").WithValue("07700 900457"));
    }

    [Test]
    public async Task SummaryListRowWithKey_MultiLineValue_ComparesLinesJoinedWithSpaces()
    {
        var doc = await RenderListAsync(Row("Address", new HtmlString("72 Guild Street<br>London")));

        Assert.That(doc, Has.SummaryListRowWithKey("Address").WithValue("72 Guild Street London"));
    }

    [Test]
    public async Task SummaryListRowWithKey_DifferentValue_FailsWithRowHtml()
    {
        var doc = await RenderListAsync(Row("Name", "Sarah Philips"));

        AssertFailure.Throws(
            """
            Assert.That(doc, Has.SummaryListRowWithKey("Name").WithValue("Ben Jones"))
            Expected: a summary list row with the key "Name" and the value "Ben Jones"
            But was:  a row with the value "Sarah Philips"
            """,
            () => Assert.That(doc, Has.SummaryListRowWithKey("Name").WithValue("Ben Jones")),
            htmlOf: doc.GetSummaryListRowByKey("Name").Element);
    }

    [TestCase(null)]
    [TestCase("")]
    public async Task SummaryListRowWithKey_NoValueExpected_PassesForARowWithNoValue(string? expectedValue)
    {
        var doc = await RenderListAsync(Row("Name", "Sarah Philips"), Row("Middle name", ""));

        Assert.That(doc, Has.SummaryListRowWithKey("Middle name").WithValue(expectedValue));
    }

    [Test]
    public async Task SummaryListRowWithKey_NoValueExpectedButRowHasOne_FailsWithNoValue()
    {
        var doc = await RenderListAsync(Row("Name", "Sarah Philips"));

        AssertFailure.Throws(
            """
            Assert.That(doc, Has.SummaryListRowWithKey("Name").WithValue(null))
            Expected: a summary list row with the key "Name" and no value
            But was:  a row with the value "Sarah Philips"
            """,
            () => Assert.That(doc, Has.SummaryListRowWithKey("Name").WithValue(null)),
            htmlOf: doc.GetSummaryListRowByKey("Name").Element);
    }

    [Test]
    public async Task SummaryListRowWithKey_ValueExpectedButRowHasNone_FailsWithNoValue()
    {
        var doc = await RenderListAsync(Row("Middle name", ""));

        AssertFailure.Throws(
            """
            Assert.That(doc, Has.SummaryListRowWithKey("Middle name").WithValue("Ann"))
            Expected: a summary list row with the key "Middle name" and the value "Ann"
            But was:  a row with no value
            """,
            () => Assert.That(doc, Has.SummaryListRowWithKey("Middle name").WithValue("Ann")),
            htmlOf: doc.GetSummaryListRowByKey("Middle name").Element);
    }

    [Test]
    public async Task SummaryListRowWithKey_RowNotFound_FailsWithKeys()
    {
        var doc = await RenderListAsync(Row("Name", "Sarah Philips"), Row("Phone", "07700 900457"));

        AssertFailure.Throws(
            """
            Assert.That(doc, Has.SummaryListRowWithKey("Email address"))
            Expected: a summary list row with the key "Email address"
            But was:  rows with the keys "Name", "Phone"
            """,
            () => Assert.That(doc, Has.SummaryListRowWithKey("Email address")));
    }

    [Test]
    public async Task SummaryListRowWithKey_ScopedToCard_ChecksThatCardsRow()
    {
        var doc = await RenderCardsAsync();

        Assert.That(doc.GetSummaryCardByTitle("Director 2").Element, Has.SummaryListRowWithKey("Name").WithValue("Ben Jones"));
    }

    [Test]
    public async Task SummaryListWithRows_SameRowsInOrder_Passes()
    {
        var doc = await RenderListAsync(Row("Name", "Sarah Philips"), Row("Phone", "07700 900457"));

        Assert.That(doc, Has.SummaryListWithRows(("Name", "Sarah Philips"), ("Phone", "07700 900457")));
    }

    [Test]
    public async Task SummaryListWithRows_RowsDiffer_FailsWithRowsAndHtml()
    {
        var doc = await RenderListAsync(Row("Name", "Sarah Philips"), Row("Email address", "sarah@example.com"));

        AssertFailure.Throws(
            """
            Assert.That(doc, Has.SummaryListWithRows(("Name", "Sarah Philips"), ("Phone", "07700 900457")))
            Expected: a summary list with the rows
                      "Name": "Sarah Philips"
                      "Phone": "07700 900457"
            But was:  summary list with the rows
                      "Name": "Sarah Philips"
                      "Email address": "sarah@example.com"
            """,
            () => Assert.That(doc, Has.SummaryListWithRows(("Name", "Sarah Philips"), ("Phone", "07700 900457"))),
            htmlOf: doc.SummaryLists[0].Element);
    }

    [Test]
    public async Task SummaryListWithRows_NullValue_MatchesARowWithNoValue()
    {
        var doc = await RenderListAsync(Row("Name", "Sarah Philips"), Row("Middle name", ""));

        Assert.That(doc, Has.SummaryListWithRows(("Name", "Sarah Philips"), ("Middle name", null)));
    }

    [Test]
    public async Task SummaryListWithRows_NoRowsExpected_FailsWithNoRows()
    {
        var doc = await RenderListAsync(Row("Middle name", ""));

        AssertFailure.Throws(
            """
            Assert.That(doc, Has.SummaryListWithRows())
            Expected: a summary list with no rows
            But was:  summary list with the rows
                      "Middle name": no value
            """,
            () => Assert.That(doc, Has.SummaryListWithRows()),
            htmlOf: doc.SummaryLists[0].Element);
    }

    [Test]
    public void SummaryListWithRows_NoSummaryList_Fails()
    {
        var doc = Render.Document("<p>Nothing here</p>");

        AssertFailure.Throws(
            """
            Assert.That(doc, Has.SummaryListWithRows(("Name", "Sarah Philips")))
            Expected: a summary list with the rows
                      "Name": "Sarah Philips"
            But was:  no summary lists
            """,
            () => Assert.That(doc, Has.SummaryListWithRows(("Name", "Sarah Philips"))));
    }

    [Test]
    public async Task SummaryListWithRows_MoreThanOneSummaryList_FailsWithHint()
    {
        var doc = await RenderCardsAsync();

        AssertFailure.Throws(
            """
            Assert.That(doc, Has.SummaryListWithRows(("Name", "Sarah Philips")))
            Expected: a summary list with the rows
                      "Name": "Sarah Philips"
            But was:  2 summary lists
            Hint:     pass a summary card's Element, or another element that contains one summary list
            """,
            () => Assert.That(doc, Has.SummaryListWithRows(("Name", "Sarah Philips"))));
    }

    [Test]
    public async Task SummaryListWithRows_ScopedToCard_ChecksThatCardsList()
    {
        var doc = await RenderCardsAsync();

        Assert.That(doc.GetSummaryCardByTitle("Director 2").Element, Has.SummaryListWithRows(("Name", "Ben Jones")));
    }

    private static Task<IHtmlDocument> RenderListAsync(params SummaryListOptionsRow[] rows) =>
        Render.DocumentAsync(g => g.GenerateSummaryListAsync(new SummaryListOptions { Rows = rows }));

    private static Task<IHtmlDocument> RenderCardsAsync() =>
        Render.DocumentAsync(
            g => g.GenerateSummaryListAsync(new SummaryListOptions
            {
                Card = new SummaryListOptionsCard { Title = new SummaryListOptionsCardTitle { Text = "Director 1" } },
                Rows = [Row("Name", "Sarah Philips")]
            }),
            g => g.GenerateSummaryListAsync(new SummaryListOptions
            {
                Card = new SummaryListOptionsCard { Title = new SummaryListOptionsCardTitle { Text = "Director 2" } },
                Rows = [Row("Name", "Ben Jones")]
            }));

    private static SummaryListOptionsRow Row(string key, string value) =>
        new()
        {
            Key = new SummaryListOptionsRowKey { Text = key },
            Value = new SummaryListOptionsRowValue { Text = value }
        };

    private static SummaryListOptionsRow Row(string key, IHtmlContent value) =>
        Row(key, "") with { Value = new SummaryListOptionsRowValue { Html = value } };
}
