using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.Extensions.Options;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Web;
using Yoyo.Elevator.Scripts;
using static Yoyo.Elevator.Core.Tests.Scripts.ScriptStubs;

namespace Yoyo.Elevator.Core.Tests.Scripts;

public class ElevatorScriptsTagHelperTests
{
	/// <summary>An Umbraco context whose current page is the given one, or none.</summary>
	private sealed class Accessor(IPublishedContent? page) : IUmbracoContextAccessor
	{
		public bool TryGetUmbracoContext([MaybeNullWhen(false)] out IUmbracoContext umbracoContext)
		{
			umbracoContext = page is null
				? null
				: Stub.Of<IUmbracoContext>(("PublishedRequest", Stub.Of<IPublishedRequest>(("PublishedContent", page))));
			return umbracoContext is not null;
		}

		public void Clear() { }

		public void Set(IUmbracoContext umbracoContext) { }
	}

	/// <summary>Scripts with no ancestors, so a page's own scripts are all there is.</summary>
	private sealed class OwnScripts() : PageScripts(Options.Create(new ScriptOptions()))
	{
		protected override IEnumerable<IPublishedContent> Ancestors(IPublishedContent page) => [];
	}

	private static TagHelperOutput Render(IPublishedContent? page)
	{
		var context = new TagHelperContext("elevator-scripts", [], new Dictionary<object, object>(), "test");
		var output = new TagHelperOutput("elevator-scripts", [], (_, _) => Task.FromResult<TagHelperContent>(new DefaultTagHelperContent()));

		new ElevatorScriptsTagHelper(new OwnScripts(), new Accessor(page)) { Position = ScriptPosition.HeadStart }.Process(context, output);
		return output;
	}

	[Fact]
	public void Process_Scripts_AreAddedAsTheyAre_BetweenCommentsWithTheirNames()
	{
		var output = Render(Page(Script("<script>gtm()</script>", name: "Google Tag Manager"), Script("<script>other()</script>")));

		output.TagName.ShouldBeNull();
		output.Content.GetContent().ShouldBe(
			"<!-- Google Tag Manager -->\n<script>gtm()</script>\n<!-- /Google Tag Manager -->\n<script>other()</script>\n");
	}

	[Fact]
	public void Process_NameWithDoubleHyphens_CantEndTheCommentEarly() =>
		Render(Page(Script("code", name: "A -- B")))
			.Content.GetContent().ShouldBe("<!-- A  B -->\ncode\n<!-- /A  B -->\n");

	[Fact]
	public void Process_NoCurrentPage_RendersNothing()
	{
		var output = Render(null);

		output.TagName.ShouldBeNull();
		output.Content.GetContent().ShouldBeEmpty();
	}
}
