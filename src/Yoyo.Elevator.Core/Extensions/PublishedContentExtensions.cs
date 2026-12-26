using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Core.Models.PublishedContent;
using Yoyo.Elevator.Sites;

namespace Yoyo.Elevator.Extensions;

/// <summary>
/// The content's site, for views. They ask the site's <see cref="SiteResolver"/>, so replacing that changes them too.
/// </summary>
public static class PublishedContentExtensions
{
	/// <summary>The content's home page: its root, unless the site's <see cref="SiteResolver"/> says otherwise. Null when it has none.</summary>
	public static IPublishedContent? GetHomePage(this IPublishedContent content) => Sites.Home(content);

	/// <summary>
	/// The content's site settings of the given type: the first child of its home page that is one, or null.
	/// </summary>
	/// <example><code>var seo = Model.GetSettings&lt;ISeoSettings&gt;();</code></example>
	public static T? GetSettings<T>(this IPublishedContent content) where T : class, IPublishedContent =>
		Sites.Home(content) is { } home ? Sites.Settings<T>(home) : null;

	/// <summary>The name of the content's site: the Site name in its settings, or its home page's name without one.</summary>
	public static string GetSiteName(this IPublishedContent content) => Sites.SiteName(content);

	private static SiteResolver Sites => StaticServiceProvider.Instance.GetRequiredService<SiteResolver>();
}
