using Umbraco.Cms.Core.Models.PublishedContent;
using Yoyo.Elevator.Errors;

namespace Yoyo.Elevator.Seo;

public static class SeoExtensions
{
	/// <summary>
	/// Whether the page is hidden from search engines: it's set to be, or it's an Error Page, which never is. Hidden pages
	/// get <c>noindex</c> and are left out of the sitemap.
	/// </summary>
	public static bool IsHiddenFromSearch(this IPublishedContent page) => page is ISeoPage { NoIndex: true } or IErrorPage;
}
