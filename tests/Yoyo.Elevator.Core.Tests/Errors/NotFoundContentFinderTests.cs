using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Routing;
using Yoyo.Elevator.Core.Tests.Sites;
using Yoyo.Elevator.Errors;
using Yoyo.Elevator.Sites;

namespace Yoyo.Elevator.Core.Tests.Errors;

public class NotFoundContentFinderTests
{
	private static readonly IPublishedContent NotFound = Stub.Of<IPublishedContent>();
	private static readonly IErrorSettings Settings = Stub.Of<IErrorSettings>(("NotFoundPage", NotFound));
	private static readonly IPublishedContent Home = Stub.Of<IPublishedContent>();
	private static readonly IPublishedContent Other = Stub.Of<IPublishedContent>();

	/// <summary>The page shown for a request nothing matched, on a domain or not.</summary>
	private static async Task<IPublishedContent?> Find(SiteResolver sites, bool hasDomain)
	{
		IPublishedContent? shown = null;
		var domain = new DomainAndUri(new Domain(1, "https://example.com", 12, "en-GB", false, 0), new Uri("https://example.com/"));
		var request = Stub.Of<IPublishedRequestBuilder>((method, args) =>
		{
			if (method.Name == "SetPublishedContent")
			{
				shown = (IPublishedContent?)args![0];
			}

			return method.Name == "get_Domain" && hasDomain ? domain : null;
		});

		(await new NotFoundContentFinder(sites).TryFindContent(request)).ShouldBe(shown is not null);
		return shown;
	}

	[Fact]
	public async Task TryFindContent_Domain_ShowsThePageInItsHomePagesSettings() =>
		(await Find(new StubSiteResolver(Home, Settings), hasDomain: true)).ShouldBe(NotFound);

	[Fact]
	public async Task TryFindContent_NoDomain_ShowsThePageOfTheFirstHomePageWithSettings()
	{
		(await Find(new StubSiteResolver(Home, Settings, Other, Home), hasDomain: false)).ShouldBe(NotFound);
		(await Find(new StubSiteResolver(Home, Settings, Other), hasDomain: false)).ShouldBeNull();
	}
}
