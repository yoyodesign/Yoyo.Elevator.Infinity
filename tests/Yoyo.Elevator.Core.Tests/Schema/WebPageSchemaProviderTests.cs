using Yoyo.Elevator.Schema;

namespace Yoyo.Elevator.Core.Tests.Schema;

public class WebPageSchemaProviderTests
{
	[Fact]
	public void Create_EveryValue_IsInThePageLinkedToTheSite()
	{
		var item = WebPageSchemaProvider.Create(
			"WebPage",
			"https://example.com/about/",
			"https://example.com/",
			"About us | Yoyo",
			"Who we are.",
			"en-GB",
			"https://example.com/media/team.jpg",
			new DateTime(2026, 11, 3, 9, 30, 0),
			hasBreadcrumbs: true);

		item.ShouldNotBeNull();
		item.Type.ShouldBe("WebPage");
		item.Properties.ToJsonString().ShouldBe(
			"""
			{"@id":"https://example.com/about/#webpage","url":"https://example.com/about/","name":"About us | Yoyo","description":"Who we are.","inLanguage":"en-GB","primaryImageOfPage":{"@type":"ImageObject","url":"https://example.com/media/team.jpg"},"dateModified":"2026-11-03T09:30:00Z","isPartOf":{"@id":"https://example.com/#website"},"publisher":{"@id":"https://example.com/#organization"},"breadcrumb":{"@id":"https://example.com/about/#breadcrumbs"}}
			""");
	}

	[Fact]
	public void Create_HomePageWithoutADescriptionOrImage_LeavesThemAndBreadcrumbsOut()
	{
		var item = WebPageSchemaProvider.Create("CollectionPage", "https://example.com/", "https://example.com/", "Yoyo", null, "en-GB", null, new DateTime(2026, 11, 3), hasBreadcrumbs: false);

		item.ShouldNotBeNull();
		item.Type.ShouldBe("CollectionPage");
		item.Properties.Select(property => property.Key).ShouldBe(["@id", "url", "name", "inLanguage", "dateModified", "isPartOf", "publisher"]);
	}
}
