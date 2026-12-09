using ElevatorSite.Core.Models;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PublishedCache;
using Umbraco.Cms.Search.Core.Models.Searching.Filtering;
using Umbraco.Cms.Search.Core.Models.Searching.Sorting;
using Umbraco.Cms.Search.Core.Services;
using SearchConstants = Umbraco.Cms.Search.Core.Constants;

namespace ElevatorSite.Core.Articles;

/// <summary>
/// Finds the published Article Pages of Article Listing Pages with Umbraco Search, in the request's culture, newest Date
/// first, filtered by tags and a page at a time, all in one query.
/// </summary>
public sealed class ArticleSearch(ISearcher searcher, IPublishedContentCache contentCache, IVariationContextAccessor variationContextAccessor)
{
	// Until there's paging, "all" articles means at most this many.
	private const int MaxArticles = 1000;

	// Umbraco Search names a property's field by its alias: the Article Page's Date and Tags.
	private const string DateField = "date";
	private const string TagsField = "tags";

	/// <summary>
	/// The newest articles of the listings, combined. With tags, only the articles with any of them, and with a selected
	/// tag (a visitor's filter), only the ones with that tag as well. A count of 0 or less means all of them. With a page
	/// size, only that page's articles (pages start at 1); the total is of all the pages.
	/// </summary>
	public async Task<ArticleResults> GetArticlesAsync(
		IEnumerable<ArticleListingPage> listings,
		IEnumerable<Tag> tags,
		Tag? selectedTag = null,
		int count = 0,
		int page = 1,
		int pageSize = 0)
	{
		var listingKeys = listings.Select(listing => listing.Key.ToString()).ToArray();
		if (listingKeys.Length == 0)
		{
			return new([], 0);
		}

		List<Filter> filters = [new KeywordFilter(SearchConstants.FieldNames.ParentId, listingKeys, Negate: false)];

		// Umbraco Search indexes a content picker's items by their keys.
		var tagKeys = tags.Select(tag => tag.Key.ToString()).ToArray();
		if (tagKeys.Length > 0)
		{
			filters.Add(new KeywordFilter(TagsField, tagKeys, Negate: false));
		}

		// A second filter on the same field, so an article needs the selected tag too.
		if (selectedTag is not null)
		{
			filters.Add(new KeywordFilter(TagsField, [selectedTag.Key.ToString()], Negate: false));
		}

		// The count caps all the pages together, so the last page may be cut short.
		var limit = count > 0 ? count : MaxArticles;
		var skip = pageSize > 0 ? (Math.Max(page, 1) - 1) * pageSize : 0;
		var take = Math.Min(pageSize > 0 ? pageSize : limit, limit - skip);

		var result = await searcher.SearchAsync(
			indexAlias: SearchConstants.IndexAliases.PublishedContent,
			filters: filters,
			// Newest Date first, then newest created, for articles with the same Date (or none).
			sorters:
			[
				new DateTimeOffsetSorter(DateField, Direction.Descending),
				new DateTimeOffsetSorter(SearchConstants.FieldNames.CreateDate, Direction.Descending),
			],
			culture: variationContextAccessor.VariationContext?.Culture,
			skip: skip,
			take: Math.Max(take, 0));

		return new(
			[.. result.Documents.Select(document => contentCache.GetById(document.Id)).OfType<ArticlePage>()],
			(int)Math.Min(result.Total, limit));
	}
}

/// <summary>A page of articles, and how many there are on all the pages.</summary>
public sealed record ArticleResults(IReadOnlyList<ArticlePage> Articles, int Total);
