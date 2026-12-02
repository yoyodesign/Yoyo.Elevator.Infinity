using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PublishedCache;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Search.Core.Models.Searching.Filtering;
using Umbraco.Cms.Search.Core.Services;
using Umbraco.Extensions;
using Yoyo.Elevator.Errors;
using SearchConstants = Umbraco.Cms.Search.Core.Constants;

namespace Yoyo.Elevator.Search;

/// <summary>
/// Searches the pages of a search page's site with Umbraco Search, a page of results at a time, best matches first. Each
/// word matches whole words and the start of longer ones ("volunt" finds "volunteer"), and a page needs them all. Only
/// pages with a template are found, and never Error Pages, Search Pages or pages hidden from search engines.
/// </summary>
public class SiteSearch(
	ISearcher searcher,
	IPublishedContentCache contentCache,
	IContentTypeService contentTypeService,
	IPublishedModelFactory modelFactory)
{
	/// <summary>The page size when the search page doesn't have one.</summary>
	public const int DefaultPageSize = 10;

	/// <summary>A page of results (pages start at 1), best matches first.</summary>
	public virtual async Task<SiteSearchResults> SearchAsync(ISearchPage searchPage, string? query, int page = 1)
	{
		if (query.IsNullOrWhiteSpace())
		{
			return new([], 0, 0);
		}

		var pageSize = searchPage.PageSize > 0 ? searchPage.PageSize : DefaultPageSize;
		var result = await searcher.SearchAsync(
			indexAlias: SearchConstants.IndexAliases.PublishedContent,
			// Each word also matches the start of longer ones, which isn't lowercased like whole words are.
			query: query.Trim().ToLowerInvariant(),
			filters: Filters(searchPage),
			skip: (Math.Max(page, 1) - 1) * pageSize,
			take: pageSize);

		var total = (int)result.Total;
		return new(
			[.. result.Documents.Select(document => contentCache.GetById(document.Id)).OfType<IPublishedContent>()],
			total,
			(total + pageSize - 1) / pageSize);
	}

	/// <summary>What the pages found must be: in the search page's site, of a searchable type, and not hidden.</summary>
	protected virtual IEnumerable<Filter> Filters(ISearchPage searchPage) =>
	[
		new KeywordFilter(SearchConstants.FieldNames.PathIds, [Root(searchPage).Key.ToString()], Negate: false),
		new KeywordFilter(SearchConstants.FieldNames.ContentTypeId, [.. SearchableContentTypes().Select(type => type.Key.ToString())], Negate: false),
		new IntegerExactFilter(NoIndexField, [1], Negate: true),
	];

	/// <summary>The search page's site: its home page.</summary>
	protected virtual IPublishedContent Root(IPublishedContent page) => page.Root();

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

/// <summary>A page of search results, how many there are on all the pages, and how many pages there are.</summary>
public sealed record SiteSearchResults(IReadOnlyList<IPublishedContent> Pages, int Total, int PageCount);
