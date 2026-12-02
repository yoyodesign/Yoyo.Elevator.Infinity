using Umbraco.Cms.Core.Models.PublishedContent;

namespace Yoyo.Elevator.Search;

/// <summary>
/// The page that searches the site (<see cref="SiteSearch"/>). It's never shown to search engines (<c>noindex</c>, and
/// left out of the sitemap) or in its own results. Taken on by the site's Search Page model.
/// </summary>
public interface ISearchPage : IPublishedContent
{
	/// <summary>How many results to show a page at a time. 0 or less means <see cref="SiteSearch.DefaultPageSize"/>.</summary>
	int PageSize { get; }
}
