using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services.Navigation;
using Yoyo.Elevator.Core.Tests.Seo;
using Yoyo.Elevator.Core.Tests.Sites;
using Yoyo.Elevator.Schema;
using Yoyo.Elevator.Seo;
using Yoyo.Elevator.Sites;

namespace Yoyo.Elevator.Core.Tests.Schema;

/// <summary>What the providers make for an article in a folder without a URL, outside the home page, and for the home page.</summary>
public class HomePageSchemaTests
{
	private const string HomeUrl = "https://example.com/";
	private const string ArticleUrl = "https://example.com/resources/guide/";

	private static readonly IPublishedContent Home = Page("Home");
	private static readonly IPublishedContent Folder = Page("Folder");
	private static readonly ISeoListingArticle Article = SeoStubs.Page<ISeoListingArticle>([("Title", "Guide"), .. Invariant("Guide")]);

	private static readonly SiteResolver WithHome = new StubSiteResolver(Home);
	private static readonly SiteResolver WithoutHome = new StubSiteResolver();
	private static readonly SiteResolver WithHomeWithoutUrl = new StubSiteResolver(Folder);

	private static readonly IPublishedUrlProvider Urls = Stub.Of<IPublishedUrlProvider>((method, args) =>
		method.Name != "GetUrl" ? null : args![0] == Home ? HomeUrl : args[0] == Article ? ArticleUrl : "#");

	private static IPublishedContent Page(string name) => Stub.Of<IPublishedContent>(Invariant(name));

	/// <summary>The values of a page with the name, in no language.</summary>
	private static (string Property, object? Value)[] Invariant(string name) =>
	[
		("Key", Guid.NewGuid()),
		("Name", name),
		("ContentType", Stub.Of<IPublishedContentType>(("Alias", "page"), ("Variations", ContentVariation.Nothing))),
		("Cultures", new Dictionary<string, PublishedCultureInfo> { [""] = new("", name, "page", default) }),
		("UpdateDate", new DateTime(2026, 11, 3)),
	];

	/// <summary>The metadata of a page with no settings.</summary>
	private sealed class Metadata() : PageMetadataBuilder(Options.Create(new SeoOptions()))
	{
		protected override ISeoSettings? GetSettings(IPublishedContent page) => null;
		protected override string GetSiteName(IPublishedContent page) => "Acme";
		protected override string CanonicalUrl(IPublishedContent page, HttpRequest request) => "";
	}

	private static JsonObject? WebPage(SiteResolver sites, IPublishedContent page) =>
		new WebPageSchemaProvider(new Metadata(), new HttpContextAccessor { HttpContext = new DefaultHttpContext() }, Urls, sites).GetSchema(page).SingleOrDefault()?.Properties;

	private static JsonObject? ArticleItem(SiteResolver sites) => new ArticleSchemaProvider(Urls, sites).GetSchema(Article).SingleOrDefault()?.Properties;

	private static string[] Breadcrumbs(SiteResolver sites, params IPublishedContent[] ancestors)
	{
		var pages = ancestors.Append(Article).ToDictionary(page => page.Key);
		var navigation = Stub.Of<IDocumentNavigationQueryService>((method, args) =>
		{
			if (method.Name != "TryGetAncestorsKeys")
			{
				return null;
			}

			args![1] = ancestors.Select(page => page.Key);
			return true;
		});
		var published = Stub.Of<IPublishedContentStatusFilteringService>((method, args) =>
			method.Name is "FilterAvailable" or "Unfiltered" ? ((IEnumerable<Guid>)args![0]!).Select(key => pages[key]).ToList() : null);

		return new BreadcrumbListSchemaProvider(navigation, published, Urls, Stub.Of<IVariationContextAccessor>(), sites).GetSchema(Article).SingleOrDefault()
			?.Properties["itemListElement"]!.AsArray().Select(item => item!["item"]!.GetValue<string>()).ToArray() ?? [];
	}

	private static string? Id(JsonNode? reference) => reference?["@id"]?.GetValue<string>();

	[Fact]
	public void PageOutsideItsHomePage_RefersToTheHomePageTheResolverGives()
	{
		var page = WebPage(WithHome, Article)!;
		Id(page["isPartOf"]).ShouldBe("https://example.com/#website");
		Id(page["publisher"]).ShouldBe("https://example.com/#organization");
		Id(page["breadcrumb"]).ShouldBe("https://example.com/resources/guide/#breadcrumbs");

		Id(ArticleItem(WithHome)!["publisher"]).ShouldBe("https://example.com/#organization");
	}

	[Fact]
	public void HomePageWithoutAUrlOrNone_IsNotReferredTo()
	{
		foreach (var sites in (SiteResolver[])[WithoutHome, WithHomeWithoutUrl])
		{
			var page = WebPage(sites, Article)!;
			page.ContainsKey("isPartOf").ShouldBeFalse();
			page.ContainsKey("publisher").ShouldBeFalse();
			page.ContainsKey("breadcrumb").ShouldBeFalse();

			ArticleItem(sites)!.ContainsKey("publisher").ShouldBeFalse();
			Breadcrumbs(sites, Folder).ShouldBeEmpty();
			new OrganizationSchemaProvider(Urls, sites).GetSchema(Article).ShouldBeEmpty();
			new WebSiteSchemaProvider(Urls, sites).GetSchema(Article).ShouldBeEmpty();
		}

		new WebSiteSchemaProvider(Urls, WithHomeWithoutUrl).GetSchema(Folder).ShouldBeEmpty();
	}

	[Fact]
	public void PageWithoutAUrl_HasNoItemsOfItsOwn()
	{
		WebPage(WithHome, Folder).ShouldBeNull();

		var article = SeoStubs.Page<ISeoListingArticle>([("Title", "Unlisted"), .. Invariant("Unlisted")]);
		new ArticleSchemaProvider(Urls, WithHome).GetSchema(article).ShouldBeEmpty();
	}

	[Fact]
	public void Breadcrumbs_StartAtTheHomePageAndLeaveOutPagesWithoutAUrl()
	{
		Breadcrumbs(WithHome, Folder).ShouldBe([HomeUrl, ArticleUrl]);
		Breadcrumbs(WithHome, Folder, Home).ShouldBe([HomeUrl, ArticleUrl]);
		Breadcrumbs(WithHome, Home).ShouldBe([HomeUrl, ArticleUrl]);
	}

	[Fact]
	public void HomePage_IsTheWebSiteAndOrganization()
	{
		new WebSiteSchemaProvider(Urls, WithHome).GetSchema(Home).Single().Properties["name"]!.GetValue<string>().ShouldBe("Home");
		new OrganizationSchemaProvider(Urls, WithHome).GetSchema(Home).Single().IsFallback.ShouldBeFalse();
		new OrganizationSchemaProvider(Urls, WithHome).GetSchema(Article).Single().IsFallback.ShouldBeTrue();
		WebPage(WithHome, Home)!.ContainsKey("breadcrumb").ShouldBeFalse();
	}
}
