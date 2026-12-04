using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Umbraco.Cms.Core.Models.PublishedContent;
using Yoyo.Elevator.Schema;
using Yoyo.Elevator.Seo;
using Yoyo.Elevator.TagHelpers;

namespace Yoyo.Elevator.Core.Tests.TagHelpers;

public class ElevatorSchemaTagHelperTests
{
	private sealed class Provider(params SchemaItem[] items) : ISchemaProvider
	{
		public IEnumerable<SchemaItem> GetSchema(IPublishedContent content) => items;
	}

	private static SchemaItem Item(string type, string properties) => SchemaItem.Create(type, JsonNode.Parse(properties))!;

	private static readonly IPublishedContent Page = Stub.Of<IPublishedContent>();

	private static string Render(IPublishedContent? page, params ISchemaProvider[] providers)
	{
		var context = new TagHelperContext("elevator-schema", [], new Dictionary<object, object>(), "test");
		var output = new TagHelperOutput(
			"elevator-schema",
			[],
			(_, _) => Task.FromResult<TagHelperContent>(new DefaultTagHelperContent()));

		new ElevatorSchemaTagHelper(providers) { Value = page }.Process(context, output);

		output.TagName.ShouldBeNull();
		return output.Content.GetContent();
	}

	private static string Script(string jsonLd) => $"""<script type="application/ld+json">{jsonLd}</script>""";

	[Fact]
	public void Process_Providers_RenderAScriptOfJsonLdForEachItemInOrder()
	{
		var html = Render(
			Page,
			new Provider(Item("WebSite", """{"name":"Yoyo"}"""), Item("Organization", """{"sameAs":["https://x.com/yoyo"]}""")),
			new Provider(Item("BreadcrumbList", """{"name":"Trail"}""")));

		html.ShouldBe(
			Script("""{"@context":"https://schema.org","@type":"WebSite","name":"Yoyo"}""")
			+ Script("""{"@context":"https://schema.org","@type":"Organization","sameAs":["https://x.com/yoyo"]}""")
			+ Script("""{"@context":"https://schema.org","@type":"BreadcrumbList","name":"Trail"}"""));
	}

	[Fact]
	public void Process_ValueClosingTheScript_IsEscaped()
	{
		var html = Render(Page, new Provider(Item("WebSite", """{"name":"</script><script>alert(1)</script>"}""")));

		html.ShouldNotContain("</script><script>alert");
		html.ShouldContain("\u003C/script\u003E");
	}

	[Fact]
	public void Process_PageHiddenFromSearch_RendersNothing()
	{
		var hidden = Stub.Of<ISeoPage>(("NoIndex", true));

		Render(hidden, new Provider(Item("WebSite", """{"name":"Yoyo"}"""))).ShouldBeEmpty();
	}

	[Fact]
	public void Process_NoItems_RendersNothing()
	{
		Render(null, new Provider(Item("WebSite", """{"name":"Yoyo"}"""))).ShouldBeEmpty();
		Render(Page, new Provider()).ShouldBeEmpty();
	}
}
