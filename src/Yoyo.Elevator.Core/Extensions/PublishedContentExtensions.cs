using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;
using Yoyo.Elevator.Seo;

namespace Yoyo.Elevator.Extensions;

public static class PublishedContentExtensions
{
	/// <summary>
	/// The content's site settings of the given type: the first child of its home page that is one, or null.
	/// </summary>
	/// <example><code>var seo = Model.GetSettings&lt;ISeoSettings&gt;();</code></example>
	public static T? GetSettings<T>(this IPublishedContent content) where T : class, IPublishedContent =>
		content.Root().FirstChild<T>();

	/// <summary>The name of the content's site: the Site name in its settings, or its home page's name without one.</summary>
	public static string GetSiteName(this IPublishedContent content) =>
		(content.GetSettings<ISeoSettings>()?.SiteName).Or(content.Root().Name);
}
