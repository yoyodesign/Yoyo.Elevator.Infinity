using Yoyo.Elevator.Schema;

namespace Yoyo.Elevator.Core.Tests.Schema;

public class ArticleSchemaProviderTests
{
	[Fact]
	public void Create_EveryValue_IsInTheArticle()
	{
		var item = ArticleSchemaProvider.Create(
			"Colour contrast",
			"https://example.com/news/colour-contrast/",
			"https://example.com/",
			new DateTime(2026, 11, 2),
			new DateTime(2026, 11, 3, 9, 30, 0),
			"https://example.com/media/photo.jpg",
			["Ada", "Grace"]);

		item.ShouldNotBeNull();
		item.Type.ShouldBe("Article");
		item.Properties["headline"]!.GetValue<string>().ShouldBe("Colour contrast");
		item.Properties["url"]!.GetValue<string>().ShouldBe("https://example.com/news/colour-contrast/");
		item.Properties["datePublished"]!.GetValue<string>().ShouldBe("2026-11-02T00:00:00Z");
		item.Properties["dateModified"]!.GetValue<string>().ShouldBe("2026-11-03T09:30:00Z");
		item.Properties["image"]!.GetValue<string>().ShouldBe("https://example.com/media/photo.jpg");
		item.Properties["author"]!.AsArray().Select(author => author!["name"]!.GetValue<string>()).ShouldBe(["Ada", "Grace"]);
		item.Properties["author"]![0]!["@type"]!.GetValue<string>().ShouldBe("Person");
		item.Properties["@id"]!.GetValue<string>().ShouldBe("https://example.com/news/colour-contrast/#article");
		item.Properties["publisher"]!.ToJsonString().ShouldBe("""{"@id":"https://example.com/#organization"}""");
		item.Properties["mainEntityOfPage"]!.ToJsonString().ShouldBe("""{"@id":"https://example.com/news/colour-contrast/#webpage"}""");
	}

	[Fact]
	public void Create_NoImageAuthorsOrDate_LeavesThemOut()
	{
		var item = ArticleSchemaProvider.Create("Colour contrast", "https://example.com/news/colour-contrast/", "https://example.com/", default, new DateTime(2026, 11, 3), null, null);

		item.ShouldNotBeNull();
		item.Properties.Select(property => property.Key).ShouldBe(["@id", "headline", "url", "dateModified", "publisher", "mainEntityOfPage"]);
	}
}
