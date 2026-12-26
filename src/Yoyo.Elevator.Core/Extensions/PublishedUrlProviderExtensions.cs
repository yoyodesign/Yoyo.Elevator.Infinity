using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Routing;
using Yoyo.Elevator.Sites;

namespace Yoyo.Elevator.Extensions;

internal static class PublishedUrlProviderExtensions
{
	/// <summary>The page's absolute URL, in the culture or else the request's, or null when it has none, which Umbraco gives as "#".</summary>
	public static string? GetAbsoluteUrl(this IPublishedUrlProvider urlProvider, IPublishedContent page, string? culture = null) =>
		urlProvider.GetUrl(page, UrlMode.Absolute, culture) is { Length: > 0 } url && url[0] != '#' ? url : null;

	/// <summary>The absolute URL of the page's home page (see <see cref="SiteResolver"/>), or null when it has none, or no home page.</summary>
	public static string? GetHomeUrl(this IPublishedUrlProvider urlProvider, SiteResolver sites, IPublishedContent page) =>
		sites.Home(page) is { } home ? urlProvider.GetAbsoluteUrl(home) : null;
}
