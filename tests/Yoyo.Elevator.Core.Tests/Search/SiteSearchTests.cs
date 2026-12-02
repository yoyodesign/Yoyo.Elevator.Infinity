using System.Reflection;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PublishedCache;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Search.Core.Models.Searching;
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
	private sealed class TestSiteSearch(ISearcher searcher, IPublishedContentCache cache, IContentTypeService types, IPublishedModelFactory models)
		: SiteSearch(searcher, cache, types, models)
	{
		protected override IPublishedContent Root(IPublishedContent page) => Home;
	}

	/// <summary>What the search asked Umbraco Search for, by parameter name.</summary>
	private sealed class Searcher(params Guid[] found)
	{
		public Dictionary<string, object?>? Call { get; private set; }

		public ISearcher Stub => Tests.Stub.Of<ISearcher>((method, args) =>
		{
			Call = method.GetParameters().Zip(args!).ToDictionary(pair => pair.First.Name!, pair => pair.Second);
			return Task.FromResult(new SearchResult(found.Length + 20, [.. found.Select(key => new Document(key, UmbracoObjectTypes.Document))], [], []));
		});
	}

	private static IContentType Type(string alias, int templateId = 1) =>
		Stub.Of<IContentType>(("Alias", alias), ("Key", Guid.NewGuid()), ("DefaultTemplateId", templateId));

	private static ISearchPage SearchPage(int pageSize = 0) => Stub.Of<ISearchPage>(("PageSize", pageSize));

	private interface IContentPage : IPublishedContent;

	private static SiteSearch Search(Searcher searcher, IContentType[]? types = null, Dictionary<Guid, IPublishedContent>? pages = null)
	{
		types ??= [];
		var models = new Dictionary<string, Type> { ["errorPage"] = typeof(IErrorPage), ["searchPage"] = typeof(ISearchPage) };

		return new TestSiteSearch(
			searcher.Stub,
			Stub.Of<IPublishedContentCache>((method, args) =>
				method.Name == "GetById" && args![^1] is Guid key ? pages?.GetValueOrDefault(key) : null),
			Stub.Of<IContentTypeService>((method, _) => method.Name == "GetAll" ? types : null),
			Stub.Of<IPublishedModelFactory>((method, args) =>
				method.Name == "GetModelType" ? models.GetValueOrDefault((string)args![0]!, typeof(IContentPage)) : null));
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

		var results = await Search(new Searcher(second, gone, first), pages: pages).SearchAsync(SearchPage(pageSize: 5), "query");

		results.Pages.Select(page => page.Key).ShouldBe([second, first]);
		results.Total.ShouldBe(23);
		results.PageCount.ShouldBe(5);
	}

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
