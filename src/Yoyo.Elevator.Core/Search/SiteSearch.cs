using Microsoft.Extensions.Options;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PublishedCache;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Search.Core.Models.Searching;
using Umbraco.Cms.Search.Core.Models.Searching.Faceting;
using Umbraco.Cms.Search.Core.Models.Searching.Filtering;
using Umbraco.Cms.Search.Core.Services;
using Umbraco.Extensions;
using Yoyo.Elevator.Errors;
using Yoyo.Elevator.Extensions;
using SearchConstants = Umbraco.Cms.Search.Core.Constants;

namespace Yoyo.Elevator.Search;

/// <summary>
/// Searches the pages of a search page's site with Umbraco Search, in the request's culture, a page of results at a time,
/// best matches first. Each word matches whole words and the start of longer ones ("volunt" finds "volunteer"), and a
/// page needs them all. Only pages with a template are found, and never Error Pages, Search Pages or pages hidden from
/// search engines. Visitors can narrow them down with one of <see cref="SearchOptions.Filters"/>.
/// </summary>
public class SiteSearch(
	ISearcher searcher,
	IPublishedContentCache contentCache,
	IContentTypeService contentTypeService,
	IPublishedModelFactory modelFactory,
	IVariationContextAccessor variationContextAccessor,
	IOptions<SearchOptions> options)
{
	/// <summary>The page size when the search page doesn't have one.</summary>
	public const int DefaultPageSize = 10;

	/// <summary>The filters visitors can pick from, in order.</summary>
	public virtual IReadOnlyList<SearchFilter> Filters => options.Value.Filters;

	/// <summary>The filter with the key, e.g. from <c>?type=</c>, or none.</summary>
	public SearchFilter? Filter(string? key) => Filters.FirstOrDefault(filter => filter.Key == key);

	/// <summary>
	/// A page of results (pages start at 1), best matches first, only of the filter's types when there's one, and the
	/// filters that would find any of the results without it.
	/// </summary>
	public virtual async Task<SiteSearchResults> SearchAsync(ISearchPage searchPage, string? query, int page = 1, SearchFilter? filter = null)
	{
		var searchable = SearchableContentTypes().ToList();
		var contentTypes = Keys(searchable.Where(type => filter is null || filter.ContentTypes.Contains(type.Alias)));

		// With no types to find, such as a filter for types that can't be found, there's nothing to search for.
		if (query.IsNullOrWhiteSpace() || contentTypes.Length == 0)
		{
			return new([], 0, 0, []);
		}

		// Each word also matches the start of longer ones, which isn't lowercased like whole words are.
		query = query.Trim().ToLowerInvariant();
		var pageSize = searchPage.PageSize > 0 ? searchPage.PageSize : DefaultPageSize;
		var result = await SearchAsync(searchPage, query, contentTypes, (Math.Max(page, 1) - 1) * pageSize, pageSize);

		// Which types were found, to know the filters with results. With a filter, that needs a search without it.
		var unfiltered = filter is null || Filters.Count == 0 ? result : await SearchAsync(searchPage, query, Keys(searchable), 0, 0);
		var found = unfiltered.Facets
			.SelectMany(facet => facet.Values)
			.OfType<KeywordFacetValue>()
			.Where(value => value.Count > 0)
			.Select(value => value.Key)
			.ToHashSet();
		var filters = Filters
			.Where(searchFilter => searchable.Any(type => searchFilter.ContentTypes.Contains(type.Alias) && found.Contains(type.Key.ToString())))
			.ToList();

		var total = (int)result.Total;
		return new(
			[.. result.Documents.Select(document => contentCache.GetById(document.Id)).OfType<IPublishedContent>()],
			total,
			(total + pageSize - 1) / pageSize,
			filters);
	}

	/// <summary>A search of the types (by key), counting the pages found of each type.</summary>
	private Task<SearchResult> SearchAsync(ISearchPage searchPage, string query, string[] contentTypes, int skip, int take) =>
		searcher.SearchAsync(
			indexAlias: SearchConstants.IndexAliases.PublishedContent,
			query: query,
			filters: IndexFilters(searchPage, contentTypes),
			facets: [new KeywordFacet(SearchConstants.FieldNames.ContentTypeId)],
			culture: variationContextAccessor.VariationContext?.Culture,
			skip: skip,
			take: take);

	private static string[] Keys(IEnumerable<IContentType> types) => [.. types.Select(type => type.Key.ToString())];

	/// <summary>What the pages found must be: in the search page's site, of one of the types (by key), and not hidden.</summary>
	protected virtual IEnumerable<Filter> IndexFilters(ISearchPage searchPage, IReadOnlyCollection<string> contentTypes) =>
	[
		new KeywordFilter(SearchConstants.FieldNames.PathIds, [Root(searchPage).Key.ToString()], Negate: false),
		new KeywordFilter(SearchConstants.FieldNames.ContentTypeId, [.. contentTypes], Negate: false),
		new IntegerExactFilter(NoIndexField, [1], Negate: true),
	];

	/// <summary>The search page's site: its home page.</summary>
	protected virtual IPublishedContent Root(IPublishedContent page) => page.GetHomePage() ?? page.Root();

	/// <summary>
	/// The property that hides a page from search engines (<see cref="Seo.ISeoPage.NoIndex"/>), as Umbraco Search names
	/// its field: by the property's alias.
	/// </summary>
	protected virtual string NoIndexField => "noIndex";

	/// <summary>The document types whose pages can be found: those with a template, except Error and Search Pages.</summary>
	protected virtual IEnumerable<IContentType> SearchableContentTypes() =>
		contentTypeService.GetAll().Where(type => type.DefaultTemplateId > 0 && !IsHidden(modelFactory.GetModelType(type.Alias)));

	private static bool IsHidden(Type modelType) =>
		modelType.IsAssignableTo(typeof(IErrorPage)) || modelType.IsAssignableTo(typeof(ISearchPage));
}

/// <summary>
/// A page of search results, how many there are on all the pages, how many pages there are, and the filters that would
/// find any of them without the one picked, in order.
/// </summary>
public sealed record SiteSearchResults(IReadOnlyList<IPublishedContent> Pages, int Total, int PageCount, IReadOnlyList<SearchFilter> Filters);
