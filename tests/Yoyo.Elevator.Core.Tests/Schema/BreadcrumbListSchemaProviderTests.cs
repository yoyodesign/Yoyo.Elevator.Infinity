using Yoyo.Elevator.Schema;

namespace Yoyo.Elevator.Core.Tests.Schema;

public class BreadcrumbListSchemaProviderTests
{
	[Fact]
	public void Create_Trail_IsAListItemForEachPageInOrder()
	{
		var item = BreadcrumbListSchemaProvider.Create(
		[
			("Home", "https://example.com/"),
			("Services", "https://example.com/services/"),
			("Design", "https://example.com/services/design/"),
		]);

		item.ShouldNotBeNull();
		item.Type.ShouldBe("BreadcrumbList");
		item.Properties.ToJsonString().ShouldBe(
			"""{"@id":"https://example.com/services/design/#breadcrumbs","itemListElement":["""
			+ """{"@type":"ListItem","position":1,"name":"Home","item":"https://example.com/"},"""
			+ """{"@type":"ListItem","position":2,"name":"Services","item":"https://example.com/services/"},"""
			+ """{"@type":"ListItem","position":3,"name":"Design","item":"https://example.com/services/design/"}]}""");
	}

	[Theory]
	[InlineData(0)]
	[InlineData(1)]
	public void Create_FewerThanTwoPages_IsNull(int pages) =>
		BreadcrumbListSchemaProvider.Create(Enumerable.Repeat(("Home", "https://example.com/"), pages)).ShouldBeNull();
}
