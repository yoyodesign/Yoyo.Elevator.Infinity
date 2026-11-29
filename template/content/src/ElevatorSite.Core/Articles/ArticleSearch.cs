using ElevatorSite.Core.Models;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.PublishedCache;
using Umbraco.Cms.Search.Core.Models.Searching.Filtering;
using Umbraco.Cms.Search.Core.Models.Searching.Sorting;
using Umbraco.Cms.Search.Core.Services;
using SearchConstants = Umbraco.Cms.Search.Core.Constants;

namespace ElevatorSite.Core.Articles;

/// <summary>
/// Finds the published Article Pages of Article Listing Pages with Umbraco Search, newest Date first, so filters (dates, tags)
/// and paging can be added to the one query later.
/// </summary>
public sealed class ArticleSearch(ISearcher searcher, IPublishedContentCache contentCache)
{
	// Until there's paging, "all" articles means at most this many.
	private const int MaxArticles = 1000;

	// Umbraco Search names a property's field by its alias: the Article Page's Date and Tags.
	private const string DateField = "date";
	private const string TagsField = "tags";

	/// <summary>
	/// The newest articles of the listings, combined. With tags, only the articles with any of them, and with a selected
	/// tag (a visitor's filter), only the ones with that tag as well. A count of 0 or less means all of them.
	/// </summary>
	public async Task<IReadOnlyList<ArticlePage>> GetArticlesAsync(
		IEnumerable<ArticleListingPage> listings, IEnumerable<Tag> tags, Tag? selectedTag = null, int count = 0)
	{
		var listingKeys = listings.Select(listing => listing.Key.ToString()).ToArray();
		if (listingKeys.Length == 0)
		{
			return [];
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

		var result = await searcher.SearchAsync(
			indexAlias: SearchConstants.IndexAliases.PublishedContent,
			filters: filters,
			// Newest Date first, then newest created, for articles with the same Date (or none).
			sorters:
			[
				new DateTimeOffsetSorter(DateField, Direction.Descending),
				new DateTimeOffsetSorter(SearchConstants.FieldNames.CreateDate, Direction.Descending),
			],
			take: count > 0 ? count : MaxArticles);

		return [.. result.Documents.Select(document => contentCache.GetById(document.Id)).OfType<ArticlePage>()];
	}
}
