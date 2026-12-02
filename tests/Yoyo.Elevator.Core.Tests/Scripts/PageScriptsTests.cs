using Microsoft.Extensions.Options;
using Umbraco.Cms.Core.Models.PublishedContent;
using Yoyo.Elevator.Scripts;
using static Yoyo.Elevator.Core.Tests.Scripts.ScriptStubs;

namespace Yoyo.Elevator.Core.Tests.Scripts;

public class PageScriptsTests
{
	/// <summary>The scripts, with the page's ancestors given (nearest first) rather than looked up from the content tree.</summary>
	private sealed class TestPageScripts(IPublishedContent[] ancestors, ScriptOptions options) : PageScripts(Options.Create(options))
	{
		protected override IEnumerable<IPublishedContent> Ancestors(IPublishedContent page) => ancestors;
	}

	private static string?[] Codes(IPublishedContent page, ScriptPosition position = ScriptPosition.HeadStart, IPublishedContent[]? ancestors = null, ScriptOptions? options = null) =>
		[.. new TestPageScripts(ancestors ?? [], options ?? new ScriptOptions()).Get(page, position).Select(script => script.ScriptCode)];

	[Fact]
	public void Get_PagesOwnScripts_AreThoseForThePosition()
	{
		var page = Page(Script("head"), Script("body", "End of <body>"), Script("head 2"));

		Codes(page).ShouldBe(["head", "head 2"]);
		Codes(page, ScriptPosition.BodyEnd).ShouldBe(["body"]);
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("Somewhere else")]
	public void Get_ScriptWithoutAKnownPosition_IsLeftOut(string? position) =>
		Codes(Page(Script("code", position))).ShouldBeEmpty();

	[Theory]
	[InlineData(null)]
	[InlineData(" ")]
	public void Get_ScriptWithoutCode_IsLeftOut(string? code) =>
		Codes(Page(Script(code))).ShouldBeEmpty();

	[Fact]
	public void Get_AncestorsScripts_AreOnlyThoseThatApplyToDescendants_FromTheHomePageDown()
	{
		var home = Page(Script("home, whole site", applyToDescendants: true), Script("home only"));
		var section = Page(Script("section, and below", applyToDescendants: true));
		var page = Page(Script("page"));

		Codes(page, ancestors: [section, home]).ShouldBe(["home, whole site", "section, and below", "page"]);
	}

	[Fact]
	public void Get_PageWithoutScriptsTab_GetsItsAncestorsScripts() =>
		Codes(Stub.Of<IPublishedContent>(), ancestors: [Page(Script("home", applyToDescendants: true))]).ShouldBe(["home"]);

	[Fact]
	public void Get_Disabled_IsEmpty() =>
		Codes(Page(Script("code")), options: new ScriptOptions { Enabled = false }).ShouldBeEmpty();

	[Fact]
	public void Get_SitesOwnPositionLabels_AreUsed()
	{
		var options = new ScriptOptions();
		options.Positions["In the head"] = ScriptPosition.HeadEnd;

		Codes(Page(Script("code", "In the head")), ScriptPosition.HeadEnd, options: options).ShouldBe(["code"]);
	}
}
