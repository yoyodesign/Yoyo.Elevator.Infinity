using System.Text.Json.Nodes;
using Yoyo.Elevator.Schema;

namespace Yoyo.Elevator.Core.Tests.Schema;

public class SchemaItemTests
{
	[Fact]
	public void Create_TypeAndProperties_KeepsThem()
	{
		var item = SchemaItem.Create(" WebSite ", JsonNode.Parse("""{"name":"Yoyo","sameAs":["https://x.com/yoyo"]}"""));

		item.ShouldNotBeNull();
		item.Type.ShouldBe("WebSite");
		item.Properties.ToJsonString().ShouldBe("""{"name":"Yoyo","sameAs":["https://x.com/yoyo"]}""");
	}

	[Fact]
	public void Create_EmptyValues_AreLeftOutAtAnyDepth()
	{
		var item = SchemaItem.Create(
			"BreadcrumbList",
			JsonNode.Parse("""{"name":" ","itemListElement":[{"@type":"ListItem","name":"Home","item":""},{"name":""}]}"""));

		item!.Properties.ToJsonString().ShouldBe("""{"itemListElement":[{"@type":"ListItem","name":"Home"}]}""");
	}

	[Theory]
	[InlineData(null, """{"name":"Yoyo"}""")]
	[InlineData(" ", """{"name":"Yoyo"}""")]
	[InlineData("WebSite", """{"name":" ","sameAs":[]}""")]
	[InlineData("WebSite", "[]")]
	[InlineData("WebSite", null)]
	public void Create_NoTypeOrNoValues_IsNull(string? type, string? properties) =>
		SchemaItem.Create(type, properties is null ? null : JsonNode.Parse(properties)).ShouldBeNull();

	[Fact]
	public void Create_CopiesTheProperties()
	{
		var properties = new JsonObject { ["name"] = "Yoyo" };

		var item = SchemaItem.Create("WebSite", properties);
		properties["name"] = "Changed";

		item!.Properties.ToJsonString().ShouldBe("""{"name":"Yoyo"}""");
	}

	[Theory]
	[InlineData("WebPage", "WebPage", true)]
	[InlineData("AboutPage", "WebPage", true)]
	[InlineData("CollectionPage", "SearchResultsPage", true)]
	[InlineData("TechArticle", "Article", true)]
	[InlineData("Article", "WebPage", false)]
	[InlineData("LocalBusiness", "Organization", false)]
	public void IsKindOf_SameTypeOrBase_IsTheSameKind(string type, string other, bool same) =>
		Item(type).IsKindOf(Item(other)).ShouldBe(same);

	private static SchemaItem Item(string type) => SchemaItem.Create(type, JsonNode.Parse("""{"name":"Yoyo"}"""))!;

	[Fact]
	public void Merge_TakesItsPropertiesWholeAndTheFallbacksOthers()
	{
		var item = SchemaItem.Create("Organization", JsonNode.Parse("""{"name":"Yoyo Design","sameAs":["https://x.com/yoyo"]}"""))!;
		var fallback = SchemaItem.Create("Organization", JsonNode.Parse("""{"name":"Yoyo","logo":"https://yoyo.test/logo.png","sameAs":["https://bsky.app/yoyo"]}"""))!;

		var merged = item.Merge(fallback);

		merged.Type.ShouldBe("Organization");
		merged.Properties.ToJsonString().ShouldBe("""{"name":"Yoyo Design","logo":"https://yoyo.test/logo.png","sameAs":["https://x.com/yoyo"]}""");
	}
}
