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

	[Fact]
	public void Process_EditorsItem_MergesWithTheProvidersOfItsType()
	{
		var html = Render(
			PageWith(Item("WebSite", """{"name":"Yoyo Design","alternateName":"Yoyo"}""")),
			new Provider(Item("WebSite", """{"name":"Yoyo","url":"https://yoyo.test/"}""")));

		html.ShouldBe(Script("""{"@context":"https://schema.org","@type":"WebSite","name":"Yoyo Design","url":"https://yoyo.test/","alternateName":"Yoyo"}"""));
	}

	[Fact]
	public void Process_EditorsOtherItems_FollowTheProviders()
	{
		var html = Render(
			PageWith(Item("LocalBusiness", """{"name":"Yoyo"}"""), Item("WebSite", """{"name":"First"}"""), Item("WebSite", """{"name":"Second"}""")),
			new Provider(Item("WebSite", """{"url":"https://yoyo.test/"}"""), Item("BreadcrumbList", """{"name":"Trail"}""")));

		html.ShouldBe(
			Script("""{"@context":"https://schema.org","@type":"WebSite","url":"https://yoyo.test/","name":"First"}""")
			+ Script("""{"@context":"https://schema.org","@type":"BreadcrumbList","name":"Trail"}""")
			+ Script("""{"@context":"https://schema.org","@type":"LocalBusiness","name":"Yoyo"}""")
			+ Script("""{"@context":"https://schema.org","@type":"WebSite","name":"Second"}"""));
	}
}
