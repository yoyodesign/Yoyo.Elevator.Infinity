using System.Xml.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PublishedCache;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services.Navigation;
using Umbraco.Cms.Core.Web;
using Yoyo.Elevator.Seo;
using Yoyo.Elevator.Sites;

namespace Yoyo.Elevator.Core.Tests.Seo;

public class SitemapTests
{
	private static readonly DateTime Updated = new(2026, 11, 3);

	/// <summary>A home page and the page below it, whose URLs are its culture's at the base URL.</summary>
	private sealed record Site(int Id, bool HasSettings, params (string Culture, string BaseUrl)[] Urls)
	{
		public IPublishedContent Home { get; } = Stub.Of<IPublishedContent>(("Id", Id), ("TemplateId", 1), ("UpdateDate", Updated));
		public IPublishedContent About { get; } = Stub.Of<IPublishedContent>(("TemplateId", 1), ("UpdateDate", Updated));

		public string? Url(IPublishedContent page, string? culture)
		{
			var url = Urls.FirstOrDefault(url => url.Culture == culture).BaseUrl;
			return page == Home ? url ?? "#" : page == About ? url is null ? "#" : $"{url}about/" : null;
		}
	}

	private static Domain Domain(string name, int contentId, string culture) => new(0, name, contentId, culture, false, 0);

	private sealed class Resolver(Site[] sites) : SiteResolver(Stub.Of<IPublishedContentCache>(), Stub.Of<IDocumentNavigationQueryService>())
	{
		public override IPublishedContent? Home(Domain domain) => sites.FirstOrDefault(site => site.Id == domain.ContentId)?.Home;

		public override IEnumerable<IPublishedContent> Homes() => sites.Select(site => site.Home);

		public override T? Settings<T>(IPublishedContent home) where T : class =>
			sites.Any(site => site.Home == home && site.HasSettings) ? Stub.Of<ISeoSettings>() as T : null;
	}

	private sealed class TestSitemap(Site[] sites, IUmbracoContextFactory contexts, IPublishedUrlProvider urls, SeoOptions options)
		: Sitemap(contexts, new Resolver(sites), urls, Stub.Of<IVariationContextAccessor>(), Stub.Of<IDefaultCultureAccessor>(("DefaultCulture", "en-GB")), Options.Create(options))
	{
		protected override IEnumerable<IPublishedContent> Pages(IPublishedContent home) =>
			sites.First(site => site.Home == home) is var site ? [site.Home, site.About] : [];
	}

	/// <summary>The URLs in the sitemap at the host.</summary>
	private static async Task<IEnumerable<string>> Get(string host, Site[] sites, Domain[] domains, bool allowIndexing = true)
	{
		var umbraco = Stub.Of<IUmbracoContext>(("Domains", Stub.Of<IDomainCache>((method, _) => method.Name == "GetAll" ? domains : null)));
		var contexts = Stub.Of<IUmbracoContextFactory>((_, _) => new UmbracoContextReference(umbraco, false, Stub.Of<IUmbracoContextAccessor>()));
		var urls = Stub.Of<IPublishedUrlProvider>((method, args) => method.Name == "GetUrl"
			? sites.Select(site => site.Url((IPublishedContent)args![0]!, (string?)args[2])).FirstOrDefault(url => url is not null)
			: null);
		var http = new DefaultHttpContext
		{
			RequestServices = new ServiceCollection().AddLogging().BuildServiceProvider(),
			Request = { Scheme = "https", Host = new HostString(host) },
			Response = { Body = new MemoryStream() },
		};

		await new TestSitemap(sites, contexts, urls, new SeoOptions { AllowIndexing = allowIndexing }).Get(http.Request).ExecuteAsync(http);

		http.Response.Body.Position = 0;
		return [.. XDocument.Load(http.Response.Body).Descendants().Where(element => element.Name.LocalName == "loc").Select(element => element.Value)];
	}

	[Fact]
	public async Task Get_HomePagesOnPathsOfOneHost_ListsThemAll()
	{
		Site[] sites = [new(1, true, ("en-GB", "https://example.com/")), new(2, true, ("en-US", "https://example.com/en-us/")), new(3, true, ("de-DE", "https://example.de/"))];

		(await Get("example.com", sites, [Domain("example.com", 1, "en-GB"), Domain("https://example.com/en-us", 2, "en-US"), Domain("example.de", 3, "de-DE")]))
			.ShouldBe(["https://example.com/", "https://example.com/about/", "https://example.com/en-us/", "https://example.com/en-us/about/"]);
	}

	[Fact]
	public async Task Get_DomainsThatAreOnlyPaths_AreOnEveryHostWithTheHomePageWithoutADomain()
	{
		Site[] sites = [new(1, true, ("en-GB", "https://example.com/")), new(2, true, ("en-US", "https://example.com/en-us/"))];

		(await Get("example.com", sites, [Domain("/en-us", 2, "en-US")]))
			.ShouldBe(["https://example.com/en-us/", "https://example.com/en-us/about/", "https://example.com/", "https://example.com/about/"]);
	}

	[Fact]
	public async Task Get_HomePageInLanguagesOnOneHost_ListsEachLanguage()
	{
		Site[] sites = [new(1, true, ("en-GB", "https://example.com/"), ("fr-FR", "https://example.com/fr/"))];

		(await Get("example.com", sites, [Domain("example.com", 1, "en-GB"), Domain("example.com/fr", 1, "fr-FR")]))
			.ShouldBe(["https://example.com/", "https://example.com/about/", "https://example.com/fr/", "https://example.com/fr/about/"]);
	}

	[Fact]
	public async Task Get_OnlyAnotherLanguageHasADomain_ListsTheDefaultLanguageToo()
	{
		Site[] sites = [new(1, true, ("en-GB", "https://example.com/"), ("fr-FR", "https://example.com/fr/"))];

		(await Get("example.com", sites, [Domain("/fr", 1, "fr-FR")]))
			.ShouldBe(["https://example.com/fr/", "https://example.com/fr/about/", "https://example.com/", "https://example.com/about/"]);
	}

	[Fact]
	public async Task Get_HomePageOnAnotherHost_IsNotTheOneAtThisHostsRoot()
	{
		Site[] sites = [new(1, true, ("en-GB", "https://example.org/")), new(2, true, ("en-US", "https://example.com/en-us/"))];

		(await Get("example.com", sites, [Domain("example.org", 1, "en-gb"), Domain("example.com/en-us", 2, "en-US")]))
			.ShouldBe(["https://example.com/en-us/", "https://example.com/en-us/about/"]);
	}

	[Fact]
	public async Task Get_HostNoDomainNames_ListsTheFirstHomePageWithTheDomainsThatAreOnlyPaths()
	{
		Site[] sites = [new(1, true, ("en-GB", "https://example.com/")), new(2, true, ("en-US", "https://localhost/en-us/"))];

		(await Get("localhost", sites, [Domain("example.com", 1, "en-GB"), Domain("/en-us", 2, "en-US")]))
			.ShouldBe(["https://localhost/en-us/", "https://localhost/en-us/about/", "https://example.com/", "https://example.com/about/"]);
	}

	[Fact]
	public async Task Get_HomePageOnAPathComesFirst_StillListsTheOneWithoutADomain()
	{
		Site[] sites = [new(1, true, ("en-US", "https://example.com/en-us/"), ("en-GB", "https://example.com/en-us/")), new(2, true, ("en-GB", "https://example.com/"))];
		string[] both = ["https://example.com/en-us/", "https://example.com/en-us/about/", "https://example.com/", "https://example.com/about/"];

		(await Get("example.com", sites, [Domain("/en-us", 1, "en-US")])).ShouldBe(both);
		(await Get("example.com", sites, [Domain("example.com/en-us", 1, "en-US")])).ShouldBe(both);
	}

	[Fact]
	public async Task Get_HostNoDomainNames_PrefersTheHomePageWithoutADomain()
	{
		Site[] sites = [new(1, true, ("en-GB", "https://example.org/")), new(2, true, ("en-US", "https://example.com/en-us/")), new(3, true, ("en-GB", "https://example.com/"))];

		(await Get("example.com", sites, [Domain("example.org", 1, "en-GB"), Domain("/en-us", 2, "en-US")]))
			.ShouldBe(["https://example.com/en-us/", "https://example.com/en-us/about/", "https://example.com/", "https://example.com/about/"]);
	}

	[Fact]
	public async Task Get_DomainAtTheHostsRoot_LeavesOutAHomePageWithoutADomain()
	{
		Site[] sites = [new(1, true, ("en-GB", "https://example.com/other/")), new(2, true, ("en-GB", "https://example.com/"))];

		(await Get("example.com", sites, [Domain("example.com", 2, "en-GB")])).ShouldBe(["https://example.com/", "https://example.com/about/"]);
	}

	[Fact]
	public async Task Get_NoDomainForTheHost_ListsTheFirstHomePageWithSettings()
	{
		Site[] sites = [new(1, false, ("en-GB", "https://localhost/shared/")), new(2, true, ("en-GB", "https://example.com/")), new(3, true, ("en-GB", "https://example.de/"))];

		(await Get("localhost", sites, [Domain("example.com", 2, "en-GB")])).ShouldBe(["https://example.com/", "https://example.com/about/"]);
	}

	[Fact]
	public async Task Get_PagesWithoutAUrlOrWithOneListedAlready_AreLeftOut()
	{
		Site[] sites = [new(1, true, ("en-GB", "https://example.com/"))];

		(await Get("example.com", sites, [Domain("example.com", 1, "en-GB"), Domain("example.com/uk", 1, "en-GB"), Domain("example.com/fr", 1, "fr-FR")]))
			.ShouldBe(["https://example.com/", "https://example.com/about/"]);
	}

	[Fact]
	public async Task Get_IndexingOff_IsEmpty() =>
		(await Get("example.com", [new(1, true, ("en-GB", "https://example.com/"))], [Domain("example.com", 1, "en-GB")], allowIndexing: false)).ShouldBeEmpty();
}
