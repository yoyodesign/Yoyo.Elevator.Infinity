using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PublishedCache;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services.Navigation;
using Yoyo.Elevator.Extensions;
using Yoyo.Elevator.Seo;
using Yoyo.Elevator.Sites;

namespace Yoyo.Elevator.Core.Tests.Sites;

public class SiteResolverTests
{
	private static readonly IPublishedContent First = Stub.Of<IPublishedContent>(("Name", "First"));
	private static readonly IPublishedContent Second = Stub.Of<IPublishedContent>(("Name", "Second"));

	[Fact]
	public void Home_Domain_IsTheDomainsPage()
	{
		var cache = Stub.Of<IPublishedContentCache>((method, args) => method.Name == "GetById" && args![0] is 12 ? Second : null);

		new SiteResolver(cache, Stub.Of<IDocumentNavigationQueryService>())
			.Home(new Domain(1, "example.com", 12, "en-GB", false, 0)).ShouldBe(Second);
	}

	[Fact]
	public void Homes_AreThePublishedRootPagesInOrder()
	{
		Guid first = Guid.NewGuid(), unpublished = Guid.NewGuid(), second = Guid.NewGuid();
		var cache = Stub.Of<IPublishedContentCache>((method, args) =>
			method.Name != "GetById" ? null : args![0] is Guid key && key == first ? First : args[0] is Guid other && other == second ? Second : null);
		var navigation = Stub.Of<IDocumentNavigationQueryService>((method, args) => Roots(method, args, first, unpublished, second));

		new SiteResolver(cache, navigation).Homes().ShouldBe([First, Second]);
	}

	[Theory]
	[InlineData("Acme", "Acme")]
	[InlineData(" ", "First")]
	[InlineData(null, "First")]
	public void SiteName_IsTheSettingsOrElseTheHomePagesName(string? siteName, string expected) =>
		new StubSiteResolver(First, Stub.Of<ISeoSettings>(("SiteName", siteName))).SiteName(Second).ShouldBe(expected);

	[Fact]
	public void Extensions_AskTheSitesResolver()
	{
		var settings = Stub.Of<ISeoSettings>(("SiteName", "Acme"));
		StaticServiceProvider.Instance = new ServiceCollection().AddSingleton<SiteResolver>(new StubSiteResolver(First, settings)).BuildServiceProvider();

		Second.GetHomePage().ShouldBe(First);
		Second.GetSettings<ISeoSettings>().ShouldBe(settings);
		Second.GetSiteName().ShouldBe("Acme");
	}

	/// <summary>Answers TryGetRootKeys with the keys.</summary>
	private static object? Roots(MethodInfo method, object?[]? args, params Guid[] keys)
	{
		if (method.Name != "TryGetRootKeys")
		{
			return null;
		}

		args![0] = keys;
		return true;
	}
}
