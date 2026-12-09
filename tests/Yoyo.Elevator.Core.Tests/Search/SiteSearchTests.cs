using System.Reflection;
using Microsoft.Extensions.Options;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PublishedCache;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Search.Core.Models.Searching;
using Umbraco.Cms.Search.Core.Models.Searching.Faceting;
using Umbraco.Cms.Search.Core.Models.Searching.Filtering;
using Umbraco.Cms.Search.Core.Services;
using Yoyo.Elevator.Errors;
using Yoyo.Elevator.Search;
using SearchConstants = Umbraco.Cms.Search.Core.Constants;

namespace Yoyo.Elevator.Core.Tests.Search;

public class SiteSearchTests
{
	private static readonly IPublishedContent Home = Stub.Of<IPublishedContent>(("Key", Guid.NewGuid()));

	/// <summary>The search, with the search page's home page given rather than looked up from the content tree.</summary>
	private sealed class TestSiteSearch(ISearcher searcher, IPublishedContentCache cache, IContentTypeService types, IPublishedModelFactory models, SearchOptions options)
		: SiteSearch(searcher, cache, types, models, Stub.Of<IVariationContextAccessor>(("VariationContext", new VariationContext("en-GB"))), Options.Create(options))
	{
		protected override IPublishedContent Root(IPublishedContent page) => Home;
	}

	/// <summary>
	/// What the search asked Umbraco Search for, by parameter name, each time. It finds the pages, and counts pages of
	/// the types (by key) given.
	/// </summary>
	private sealed class Searcher(Guid[]? found = null, Dictionary<IContentType, long>? typeCounts = null)
	{
		public List<Dictionary<string, object?>> Calls { get; } = [];

		/// <summary>The first search, for the page of results.</summary>
		public Dictionary<string, object?>? Call => Calls.FirstOrDefault();

		public ISearcher Stub => Tests.Stub.Of<ISearcher>((method, args) =>
		{
			Calls.Add(method.GetParameters().Zip(args!).ToDictionary(pair => pair.First.Name!, pair => pair.Second));
			FacetResult facet = new(
				SearchConstants.FieldNames.ContentTypeId,
				[.. (typeCounts ?? []).Select(count => new KeywordFacetValue(count.Key.Key.ToString(), count.Value))]);
			return Task.FromResult(new SearchResult(
				(found?.Length ?? 0) + 20,
				[.. (found ?? []).Select(key => new Document(key, UmbracoObjectTypes.Document))],
				[facet],
				[]));
		});
	}

	private static IContentType Type(string alias, int templateId = 1) =>
		Stub.Of<IContentType>(("Alias", alias), ("Key", Guid.NewGuid()), ("DefaultTemplateId", templateId));

	private static ISearchPage SearchPage(int pageSize = 0) => Stub.Of<ISearchPage>(("PageSize", pageSize));

	private interface IContentPage : IPublishedContent;

	private static readonly SearchFilter Articles = new("articles", "Search_Filters_Articles", "Articles", ["articlePage"]);

	private static readonly SearchFilter Pages = new("pages", "Search_Filters_Pages", "Pages", ["contentPage", "homePage"]);

	private static SiteSearch Search(Searcher searcher, IContentType[]? types = null, Dictionary<Guid, IPublishedContent>? pages = null)
	{
		types ??= [Type("contentPage")];
		var options = new SearchOptions();
		options.Filters.AddRange([Articles, Pages]);
		var models = new Dictionary<string, Type> { ["errorPage"] = typeof(IErrorPage), ["searchPage"] = typeof(ISearchPage) };

		return new TestSiteSearch(
			searcher.Stub,
			Stub.Of<IPublishedContentCache>((method, args) =>
				method.Name == "GetById" && args![^1] is Guid key ? pages?.GetValueOrDefault(key) : null),
			Stub.Of<IContentTypeService>((method, _) => method.Name == "GetAll" ? types : null),
			Stub.Of<IPublishedModelFactory>((method, args) =>
				method.Name == "GetModelType" ? models.GetValueOrDefault((string)args![0]!, typeof(IContentPage)) : null),
			options);
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("  ")]
	public async Task SearchAsync_NoQuery_FindsNothing_WithoutSearching(string? query)
	{
		var searcher = new Searcher();

		var results = await Search(searcher).SearchAsync(SearchPage(), query);

		results.Pages.ShouldBeEmpty();
		results.Total.ShouldBe(0);
		results.PageCount.ShouldBe(0);
		searcher.Call.ShouldBeNull();
	}

	[Fact]
	public async Task SearchAsync_SearchesInTheRequestsCulture()
	{
		var searcher = new Searcher();

		await Search(searcher).SearchAsync(SearchPage(), "volunteer");

		searcher.Call!["culture"].ShouldBe("en-GB");
	}

	[Fact]
	public async Task SearchAsync_Query_IsTrimmedAndLowercased_ForTheStartsOfWords()
	{
		var searcher = new Searcher();

		await Search(searcher).SearchAsync(SearchPage(), "  Volunt Days ");

		searcher.Call!["query"].ShouldBe("volunt days");
		searcher.Call["indexAlias"].ShouldBe(SearchConstants.IndexAliases.PublishedContent);
	}

	[Theory]
	[InlineData(5, 1, 0, 5)]
	[InlineData(5, 3, 10, 5)]
	[InlineData(0, 2, 10, SiteSearch.DefaultPageSize)]
	[InlineData(5, 0, 0, 5)]
	public async Task SearchAsync_Page_IsTheSearchPagesPageSize(int pageSize, int page, int skip, int take)
	{
		var searcher = new Searcher();

		await Search(searcher).SearchAsync(SearchPage(pageSize), "query", page);

		searcher.Call!["skip"].ShouldBe(skip);
		searcher.Call["take"].ShouldBe(take);
	}

	[Fact]
	public async Task SearchAsync_FindsPagesInTheSite_OfTypesWithATemplate_ExceptHiddenOnes()
	{
		var searcher = new Searcher();
		var content = Type("contentPage");
		var article = Type("articlePage");
		IContentType[] types = [content, Type("folder", templateId: 0), Type("errorPage"), Type("searchPage"), article];

		await Search(searcher, types).SearchAsync(SearchPage(), "query");

		var filters = ((IEnumerable<Filter>)searcher.Call!["filters"]!).ToList();
		filters.ShouldBe(
		[
			new KeywordFilter(SearchConstants.FieldNames.PathIds, [Home.Key.ToString()], Negate: false),
			new KeywordFilter(SearchConstants.FieldNames.ContentTypeId, [content.Key.ToString(), article.Key.ToString()], Negate: false),
			new IntegerExactFilter("noIndex", [1], Negate: true),
		], new FilterComparer());
	}

	[Fact]
	public async Task SearchAsync_Results_AreThePagesFound_InOrder_WithTheTotalAndPageCount()
	{
		var (first, second, gone) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
		var pages = new Dictionary<Guid, IPublishedContent>
		{
			[first] = Stub.Of<IPublishedContent>(("Key", first)),
			[second] = Stub.Of<IPublishedContent>(("Key", second)),
		};

		var results = await Search(new Searcher([second, gone, first]), pages: pages).SearchAsync(SearchPage(pageSize: 5), "query");

		results.Pages.Select(page => page.Key).ShouldBe([second, first]);
		results.Total.ShouldBe(23);
		results.PageCount.ShouldBe(5);
	}

	[Fact]
	public async Task SearchAsync_Filter_FindsOnlyItsTypes_ThatCanBeFound()
	{
		var searcher = new Searcher();
		var content = Type("contentPage");
		IContentType[] types = [content, Type("articlePage"), Type("homePage", templateId: 0)];

		await Search(searcher, types).SearchAsync(SearchPage(), "query", filter: Pages);

		var contentTypes = ((IEnumerable<Filter>)searcher.Call!["filters"]!).OfType<KeywordFilter>()
			.Single(filter => filter.FieldName == SearchConstants.FieldNames.ContentTypeId);
		contentTypes.Values.ShouldBe([content.Key.ToString()]);
	}

	[Fact]
	public async Task SearchAsync_FilterWithoutTypesThatCanBeFound_FindsNothing_WithoutSearching()
	{
		var searcher = new Searcher([Guid.NewGuid()]);

		var results = await Search(searcher, [Type("contentPage")]).SearchAsync(SearchPage(), "query", filter: Articles);

		results.Pages.ShouldBeEmpty();
		results.Total.ShouldBe(0);
		searcher.Call.ShouldBeNull();
	}

	[Fact]
	public async Task SearchAsync_Filters_AreThoseWithResults_InOrder_FromTheSameSearch()
	{
		var (content, article, home) = (Type("contentPage"), Type("articlePage"), Type("homePage"));
		var searcher = new Searcher(typeCounts: new() { [article] = 3, [content] = 2, [home] = 0 });

		var results = await Search(searcher, [content, article, home]).SearchAsync(SearchPage(), "query");

		results.Filters.ShouldBe([Articles, Pages]);
		searcher.Calls.Count.ShouldBe(1);
	}

	[Fact]
	public async Task SearchAsync_Filters_LeaveOutThoseWithoutResults()
	{
		var (content, article) = (Type("contentPage"), Type("articlePage"));
		var searcher = new Searcher(typeCounts: new() { [article] = 3, [content] = 0 });

		var results = await Search(searcher, [content, article]).SearchAsync(SearchPage(), "query");

		results.Filters.ShouldBe([Articles]);
	}

	[Fact]
	public async Task SearchAsync_WithAFilter_FiltersComeFromASearchWithoutIt()
	{
		var (content, article) = (Type("contentPage"), Type("articlePage"));
		var searcher = new Searcher(typeCounts: new() { [article] = 3, [content] = 2 });

		var results = await Search(searcher, [content, article]).SearchAsync(SearchPage(), "query", filter: Articles);

		results.Filters.ShouldBe([Articles, Pages]);
		searcher.Calls.Count.ShouldBe(2);
		var unfiltered = searcher.Calls[1];
		unfiltered["take"].ShouldBe(0);
		((IEnumerable<Filter>)unfiltered["filters"]!).OfType<KeywordFilter>()
			.Single(indexFilter => indexFilter.FieldName == SearchConstants.FieldNames.ContentTypeId)
			.Values.ShouldBe([content.Key.ToString(), article.Key.ToString()]);
	}

	[Theory]
	[InlineData("articles", "articles")]
	[InlineData("pages", "pages")]
	[InlineData("Articles", null)]
	[InlineData("people", null)]
	[InlineData(null, null)]
	public void Filter_IsTheOneWithTheKey(string? key, string? expected) =>
		(Search(new Searcher()).Filter(key)?.Key).ShouldBe(expected);

	[Fact]
	public void Filters_AreTheOptionsFilters_InOrder() =>
		Search(new Searcher()).Filters.ShouldBe([Articles, Pages]);

	/// <summary>Compares filters by their type and values, since their arrays don't compare by value.</summary>
	private sealed class FilterComparer : IEqualityComparer<Filter>
	{
		public bool Equals(Filter? x, Filter? y) => x?.GetType() == y?.GetType() && Values(x!).SequenceEqual(Values(y!));

		public int GetHashCode(Filter filter) => filter.GetType().GetHashCode();

		private static IEnumerable<object?> Values(Filter filter) =>
			filter.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance).OrderBy(property => property.Name)
				.SelectMany(property => property.GetValue(filter) is System.Collections.IEnumerable values and not string
					? values.Cast<object?>()
					: [property.GetValue(filter)]);
	}
}
