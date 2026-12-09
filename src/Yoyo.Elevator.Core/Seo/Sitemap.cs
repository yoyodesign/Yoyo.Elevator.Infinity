using System.Xml.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PublishedCache;
using Umbraco.Cms.Core.Services.Navigation;
using Umbraco.Cms.Core.Web;
using Umbraco.Extensions;

namespace Yoyo.Elevator.Seo;

/// <summary>
/// Serves /sitemap.xml: every published page of the requested site that's <see cref="Listed"/>, with when it was last
/// updated. The site is the one with a domain for the request's host, or the first root page with
/// <see cref="ISeoSettings"/> without one, such as on localhost, in the domain's culture, or else the default language's.
/// It's empty when <see cref="SeoOptions.AllowIndexing"/> is off.
/// </summary>
public class Sitemap(
	IUmbracoContextFactory umbracoContextFactory,
	IDocumentNavigationQueryService navigation,
	IVariationContextAccessor variationContextAccessor,
	IDefaultCultureAccessor defaultCultureAccessor,
	IOptions<SeoOptions> options)
{
	private static readonly XNamespace Namespace = "http://www.sitemaps.org/schemas/sitemap/0.9";

	public IResult Get(HttpRequest request)
	{
		// Umbraco doesn't set up its context for requests for files, such as this one.
		using var reference = umbracoContextFactory.EnsureUmbracoContext();

		var home = options.Value.AllowIndexing ? Home(reference.UmbracoContext, request) : null;
		var pages = home?.DescendantsOrSelf().Where(Listed) ?? [];

		var urlset = new XElement(Namespace + "urlset", pages.Select(page => new XElement(Namespace + "url",
			new XElement(Namespace + "loc", page.Url(mode: UrlMode.Absolute)),
			new XElement(Namespace + "lastmod", page.UpdateDate.ToString("yyyy-MM-dd")))));

		return Results.Text($"<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n{urlset}", "application/xml");
	}

	/// <summary>
	/// A page is listed when it has a template, so it can be visited, and isn't hidden from search engines (see
	/// <see cref="SeoExtensions.IsHiddenFromSearch"/>).
	/// </summary>
	protected virtual bool Listed(IPublishedContent page) => page.TemplateId > 0 && !page.IsHiddenFromSearch();

	/// <summary>The home page with a domain for the request's host, or the first root page with SEO settings.</summary>
	private IPublishedContent? Home(IUmbracoContext context, HttpRequest request)
	{
		var domain = context.Domains?.GetAll(false).FirstOrDefault(domain => Host(domain.Name).Equals(request.Host.Host, StringComparison.OrdinalIgnoreCase));

		// Pages that vary by culture are only found in a culture, which Umbraco sets when it routes a request, but not for
		// this one.
		variationContextAccessor.VariationContext = new VariationContext(domain?.Culture ?? defaultCultureAccessor.DefaultCulture);
		if (domain is not null)
		{
			return context.Content?.GetById(domain.ContentId);
		}

		return navigation.TryGetRootKeys(out var keys)
			? keys.Select(key => context.Content?.GetById(key)).FirstOrDefault(root => root?.FirstChild<ISeoSettings>() is not null)
			: null;
	}

	/// <summary>A domain's host: domains are saved with or without their scheme, e.g. "www.example.com" or "https://example.com/en".</summary>
	private static string Host(string domain) =>
		Uri.TryCreate(domain.Contains("://") ? domain : $"https://{domain}", UriKind.Absolute, out var uri) ? uri.Host : domain;
}
