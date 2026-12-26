using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PublishedCache;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services.Navigation;
using Yoyo.Elevator.Sites;

namespace Yoyo.Elevator.Core.Tests.Sites;

/// <summary>A site whose home pages and settings are the ones given, whatever the page or domain.</summary>
internal sealed class StubSiteResolver(IPublishedContent? home = null, IPublishedContent? settings = null, params IPublishedContent[] homes)
	: SiteResolver(Stub.Of<IPublishedContentCache>(), Stub.Of<IDocumentNavigationQueryService>())
{
	public override IPublishedContent? Home(IPublishedContent page) => home;

	public override IPublishedContent? Home(Domain domain) => home;

	public override IEnumerable<IPublishedContent> Homes() => homes;

	/// <summary>The settings, which only the home page has when there is one.</summary>
	public override T? Settings<T>(IPublishedContent of) where T : class => home is null || of == home ? settings as T : null;
}
