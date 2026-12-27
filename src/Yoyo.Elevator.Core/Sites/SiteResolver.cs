using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PublishedCache;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services.Navigation;
using Umbraco.Extensions;
using Yoyo.Elevator.Extensions;
using Yoyo.Elevator.Seo;

namespace Yoyo.Elevator.Sites;

/// <summary>
/// Which home page and settings a page or a request belongs to: a page's root, and the settings under it. Everything in
/// Core that needs to know asks this, so a site that's built another way, such as with one settings page for several home
/// pages or with pages outside its home pages, overrides it here, in a subclass, registered in a composer that composes
/// after <see cref="SitesComposer"/>: <c>builder.Services.AddSingleton&lt;SiteResolver, MySiteResolver&gt;();</c>
/// It's a singleton, so a subclass can't take scoped services.
/// </summary>
public class SiteResolver(IPublishedContentCache contentCache, IDocumentNavigationQueryService navigation)
{
	/// <summary>The page's home page: its root, or itself when it's one. Null when a page has none.</summary>
	public virtual IPublishedContent? Home(IPublishedContent page) => page.Root();

	/// <summary>The home page of a request on the domain, for when there's no page, such as for a URL nothing matches.</summary>
	public virtual IPublishedContent? Home(Domain domain) => contentCache.GetById(domain.ContentId);

	/// <summary>
	/// The home pages to look through for a request without a domain, such as on localhost, in order: every published root
	/// page. The first with the settings that are needed is used.
	/// </summary>
	public virtual IEnumerable<IPublishedContent> Homes() =>
		navigation.TryGetRootKeys(out var keys) ? keys.Select(key => contentCache.GetById(key)).OfType<IPublishedContent>() : [];

	/// <summary>The home page's settings of the type: its first child that is one, or null.</summary>
	public virtual T? Settings<T>(IPublishedContent home) where T : class, IPublishedContent => home.FirstChild<T>();

	/// <summary>The name of the page's site: the Site name in its settings, or its home page's name without one.</summary>
	public virtual string SiteName(IPublishedContent page)
	{
		var home = Home(page);
		var settings = home is null ? null : Settings<ISeoSettings>(home);
		return (settings?.SiteName).Or((home ?? page.Root()).Name);
	}
}
