using Yoyo.Elevator.Schema;

namespace Yoyo.Elevator.Core.Tests.Schema;

public class WebSiteSchemaProviderTests
{
	[Fact]
	public void Create_NameAndUrl_AreTheSitePublishedByTheOrganization()
	{
		var item = WebSiteSchemaProvider.Create("Yoyo", "https://example.com/");

		item.ShouldNotBeNull();
		item.Type.ShouldBe("WebSite");
		item.Properties.ToJsonString().ShouldBe(
			"""{"@id":"https://example.com/#website","name":"Yoyo","url":"https://example.com/","publisher":{"@id":"https://example.com/#organization"}}""");
	}
}
