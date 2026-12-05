using Umbraco.Cms.Core.Models;
using Yoyo.Elevator.Schema;

namespace Yoyo.Elevator.Core.Tests.Schema;

public class OrganizationSchemaProviderTests
{
	[Fact]
	public void Create_EverySetting_IsInTheOrganization()
	{
		var item = OrganizationSchemaProvider.Create(
			"Yoyo",
			"https://example.com/",
			"https://example.com/media/logo.png",
			[new Link { Url = "https://www.linkedin.com/company/yoyo" }, new Link { Url = "https://x.com/yoyo" }]);

		item.ShouldNotBeNull();
		item.Type.ShouldBe("Organization");
		item.Properties["name"]!.GetValue<string>().ShouldBe("Yoyo");
		item.Properties["url"]!.GetValue<string>().ShouldBe("https://example.com/");
		item.Properties["logo"]!.GetValue<string>().ShouldBe("https://example.com/media/logo.png");
		item.Properties["sameAs"]!.AsArray().Select(url => url!.GetValue<string>()).ShouldBe(["https://www.linkedin.com/company/yoyo", "https://x.com/yoyo"]);
	}

	[Fact]
	public void Create_NoLogoOrSocialLinks_LeavesThemOut()
	{
		var item = OrganizationSchemaProvider.Create("Yoyo", "https://example.com/", null, null);

		item.ShouldNotBeNull();
		item.Properties.ToJsonString().ShouldBe("""{"@id":"https://example.com/#organization","name":"Yoyo","url":"https://example.com/"}""");
	}

	[Fact]
	public void Create_SocialLinksThatArentAbsolute_AreLeftOut()
	{
		var item = OrganizationSchemaProvider.Create("Yoyo", "https://example.com/", null, [new Link { Url = "/about/" }, new Link { Url = null }]);

		item.ShouldNotBeNull();
		item.Properties.ContainsKey("sameAs").ShouldBeFalse();
	}
}
