using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Umbraco.Cms.Core.Models.PublishedContent;
using Yoyo.Elevator.PropertyEditors;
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

	private static readonly IPublishedContent Page = PageWith();

	/// <summary>A page whose Elevator Schema property has the items, beside a property with another editor.</summary>
	private static IPublishedContent PageWith(params SchemaItem[] added)
	{
		IPublishedProperty Property(string editorAlias, object value) => Stub.Of<IPublishedProperty>((method, _) => method.Name switch
		{
			"get_PropertyType" => Stub.Of<IPublishedPropertyType>(("EditorAlias", editorAlias)),
			"GetValue" => value,
			_ => null,
		});

		return Stub.Of<IPublishedContent>(("Properties", new[]
		{
			Property("Umbraco.TextBox", "Not schema"),
			Property(SchemaPropertyEditor.EditorAlias, added.ToList()),
		}));
	}

	private static string Render(IPublishedContent? page, params ISchemaProvider[] providers) =>
		Render(page, new SchemaCollector(), providers);

	private static string Render(IPublishedContent? page, SchemaCollector collector, params ISchemaProvider[] providers)
	{
		var context = new TagHelperContext("elevator-schema", [], new Dictionary<object, object>(), "test");
		var output = new TagHelperOutput(
			"elevator-schema",
			[],
			(_, _) => Task.FromResult<TagHelperContent>(new DefaultTagHelperContent()));

		new ElevatorSchemaTagHelper(providers, collector) { Value = page }.Process(context, output);

		output.TagName.ShouldBeNull();
		return output.Content.GetContent();
	}

	/// <summary>The script of a JSON-LD graph of the items, each JSON, indented with tabs as the tag helper does.</summary>
	private static string Graph(params string[] items)
	{
		var graph = JsonNode.Parse($$"""{"@context":"https://schema.org","@graph":[{{string.Join(",", items)}}]}""")!;
		var indented = graph.ToJsonString(new JsonSerializerOptions { WriteIndented = true, IndentCharacter = '\t', IndentSize = 1, NewLine = "\n" });
		return $"""<script type="application/ld+json">{indented}</script>""";
	}

	[Fact]
	public void Process_Items_AreIndentedWithTabs()
	{
		var html = Render(Page, new Provider(Item("WebSite", """{"name":"Yoyo"}""")));

		html.ShouldBe(
			"""<script type="application/ld+json">{""" + "\n"
			+ "\t\"@context\": \"https://schema.org\",\n"
			+ "\t\"@graph\": [\n"
			+ "\t\t{\n"
			+ "\t\t\t\"@type\": \"WebSite\",\n"
			+ "\t\t\t\"name\": \"Yoyo\"\n"
			+ "\t\t}\n"
			+ "\t]\n"
			+ "}</script>");
	}

	[Fact]
	public void Process_Providers_RenderOneGraphOfTheirItemsInOrder()
	{
		var html = Render(
			Page,
			new Provider(Item("WebSite", """{"name":"Yoyo"}"""), Item("Organization", """{"sameAs":["https://x.com/yoyo"]}""")),
			new Provider(Item("BreadcrumbList", """{"name":"Trail"}""")));

		html.ShouldBe(Graph(
			"""{"@type":"WebSite","name":"Yoyo"}""",
			"""{"@type":"Organization","sameAs":["https://x.com/yoyo"]}""",
			"""{"@type":"BreadcrumbList","name":"Trail"}"""));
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

	[Fact]
	public void Process_EditorsItem_MergesWithTheProvidersOfItsType()
	{
		var html = Render(
			PageWith(Item("WebSite", """{"name":"Yoyo Design","alternateName":"Yoyo"}""")),
			new Provider(Item("WebSite", """{"name":"Yoyo","url":"https://yoyo.test/"}""")));

		html.ShouldBe(Graph("""{"@type":"WebSite","name":"Yoyo Design","url":"https://yoyo.test/","alternateName":"Yoyo"}"""));
	}

	[Fact]
	public void Process_EditorsSubtype_ReplacesTheProvidersType()
	{
		var html = Render(
			PageWith(SchemaItem.Create("AboutPage", null, keepEmpty: true)!),
			new Provider(Item("WebPage", """{"name":"About us"}""")));

		html.ShouldBe(Graph("""{"@type":"AboutPage","name":"About us"}"""));
	}

	[Fact]
	public void Process_EditorsItemWithoutValuesOrAProvidersToMergeWith_IsLeftOut()
	{
		var html = Render(
			PageWith(SchemaItem.Create("AboutPage", null, keepEmpty: true)!, SchemaItem.Create("ContactPage", null, keepEmpty: true)!),
			new Provider(Item("WebPage", """{"name":"About us"}""")));

		html.ShouldBe(Graph("""{"@type":"AboutPage","name":"About us"}"""));
	}

	[Fact]
	public void Process_ProvidersFallback_IsOnlyRenderedMergedWithAnEditorsItem()
	{
		var fallback = new Provider(Item("Organization", """{"name":"Yoyo","url":"https://yoyo.test/"}""").AsFallback());

		Render(PageWith(), fallback, new Provider(Item("WebPage", """{"name":"About us"}""")))
			.ShouldBe(Graph("""{"@type":"WebPage","name":"About us"}"""));
		Render(PageWith(Item("Organization", """{"telephone":"01234"}""")), fallback)
			.ShouldBe(Graph("""{"@type":"Organization","name":"Yoyo","url":"https://yoyo.test/","telephone":"01234"}"""));
	}

	[Fact]
	public void Process_EditorsOtherItems_FollowTheProviders()
	{
		var html = Render(
			PageWith(Item("LocalBusiness", """{"name":"Yoyo"}"""), Item("WebSite", """{"name":"First"}"""), Item("WebSite", """{"name":"Second"}""")),
			new Provider(Item("WebSite", """{"url":"https://yoyo.test/"}"""), Item("BreadcrumbList", """{"name":"Trail"}""")));

		html.ShouldBe(Graph(
			"""{"@type":"WebSite","url":"https://yoyo.test/","name":"First"}""",
			"""{"@type":"BreadcrumbList","name":"Trail"}""",
			"""{"@type":"LocalBusiness","name":"Yoyo"}""",
			"""{"@type":"WebSite","name":"Second"}"""));
	}

	[Fact]
	public void Process_ViewsItems_MergeUnderTheEditorsThenFollowTheirs()
	{
		var collector = new SchemaCollector();
		collector.Add(Item("FAQPage", """{"name":"From the view","mainEntity":[{"@type":"Question","name":"Why?"}]}"""));
		collector.Add(Item("ItemList", """{"numberOfItems":2}"""));

		var html = Render(
			PageWith(SchemaItem.Create("AboutPage", null, keepEmpty: true)!, Item("LocalBusiness", """{"name":"Yoyo"}""")),
			collector,
			new Provider(Item("WebPage", """{"name":"About us","url":"https://yoyo.test/about/"}""")));

		html.ShouldBe(Graph(
			"""{"@type":"AboutPage","name":"From the view","url":"https://yoyo.test/about/","mainEntity":[{"@type":"Question","name":"Why?"}]}""",
			"""{"@type":"LocalBusiness","name":"Yoyo"}""",
			"""{"@type":"ItemList","numberOfItems":2}"""));
	}
}
