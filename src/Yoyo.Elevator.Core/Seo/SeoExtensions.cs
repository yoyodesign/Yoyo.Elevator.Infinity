using Umbraco.Cms.Core.Models.PublishedContent;
using Yoyo.Elevator.Errors;
using Yoyo.Elevator.Search;

namespace Yoyo.Elevator.Seo;

public static class SeoExtensions
{
	/// <summary>
	/// Whether the page is hidden from search engines: it's set to be, or it's an Error Page or Search Page, which never
	/// are. Hidden pages get <c>noindex</c> and are left out of the sitemap.
	/// </summary>
	public static bool IsHiddenFromSearch(this IPublishedContent page) => page is ISeoPage { NoIndex: true } or IErrorPage or ISearchPage;
}
