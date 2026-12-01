using Microsoft.Extensions.Options;
using Yoyo.Elevator.Social;

namespace Yoyo.Elevator.Core.Tests.Social;

public class SocialIconsTests
{
	private static SocialIcons Icons(Action<SocialIconOptions>? configure = null)
	{
		var options = new SocialIconOptions();
		configure?.Invoke(options);
		return new SocialIcons(Options.Create(options));
	}

	[Theory]
	[InlineData("https://www.linkedin.com/company/example", "linkedin", "LinkedIn")]
	[InlineData("https://uk.linkedin.com/company/example", "linkedin", "LinkedIn")]
	[InlineData("https://twitter.com/example", "x", "X")]
	[InlineData("https://youtu.be/abc", "youtube", "YouTube")]
	public void Find_KnownSite_IsItsIconInCoresSpriteAndItsName(string url, string icon, string name)
	{
		var site = Icons().Find(url).ShouldNotBeNull();

		site.Icon.Name.ShouldBe(icon);
		site.Icon.SpritePath.ShouldBe(SocialIconOptions.DefaultSpritePath);
		site.Name.ShouldBe(name);
	}

	[Theory]
	[InlineData("https://example.com/")]
	[InlineData("https://notlinkedin.com/")]
	[InlineData("/contact/")]
	[InlineData("")]
	[InlineData(null)]
	public void Find_UnknownSiteOrNoUrl_IsNull(string? url) =>
		Icons().Find(url).ShouldBeNull();

	[Fact]
	public void DefaultSpritePath_IsCoresSpriteWithItsVersion() =>
		SocialIconOptions.DefaultSpritePath.ShouldStartWith("/App_Plugins/Yoyo.Elevator/social.svg?v=");

	[Fact]
	public void Find_SitesOwnSprite_IsUsedForEverySite() =>
		Icons(options => options.SpritePath = "/assets/social.svg").Find("https://www.instagram.com/example")!.Value.Icon.SpritePath
			.ShouldBe("/assets/social.svg");

	[Fact]
	public void Find_SiteAddedWithItsOwnSprite_IsFound()
	{
		var site = Icons(options => options.Sites["mastodon.social"] = new("mastodon", "Mastodon", "/assets/more.svg"))
			.Find("https://mastodon.social/@example").ShouldNotBeNull();

		site.Icon.ShouldBe(new("mastodon", "/assets/more.svg"));
		site.Name.ShouldBe("Mastodon");
	}
}
