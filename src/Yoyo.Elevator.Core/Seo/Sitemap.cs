using System.Xml.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PublishedCache;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Web;
using Umbraco.Extensions;
using Yoyo.Elevator.Extensions;
using Yoyo.Elevator.Sites;

namespace Yoyo.Elevator.Seo;

/// <summary>
/// Serves /sitemap.xml: every published page of the requested host's <see cref="Homes"/> that's <see cref="Listed"/>, with
/// when it was last updated. It's empty when <see cref="SeoOptions.AllowIndexing"/> is off. Each method can be overridden
/// in a subclass (see <see cref="SeoComposer"/>), such as <see cref="Pages"/> to add pages outside the home pages.
/// </summary>
public class Sitemap(
	IUmbracoContextFactory umbracoContextFactory,
	SiteResolver sites,
	IPublishedUrlProvider urlProvider,
	IVariationContextAccessor variationContextAccessor,
	IDefaultCultureAccessor defaultCultureAccessor,
	IOptions<SeoOptions> options)
{
	private static readonly XNamespace Namespace = "http://www.sitemaps.org/schemas/sitemap/0.9";

	public virtual IResult Get(HttpRequest request)
	{
		var urlset = new XElement(Namespace + "urlset");
		if (options.Value.AllowIndexing)
		{
			// Umbraco doesn't set up its context for requests for files, such as this one.
			using var reference = umbracoContextFactory.EnsureUmbracoContext();

			// Nor the culture, which pages that vary by culture are only found in.
			variationContextAccessor.VariationContext = new VariationContext(defaultCultureAccessor.DefaultCulture);

			HashSet<string> listed = [];
			foreach (var (home, culture) in Homes(reference.UmbracoContext, request).ToList())
			{
				variationContextAccessor.VariationContext = new VariationContext(culture);
				foreach (var page in Pages(home).Where(Listed))
				{
					if (urlProvider.GetAbsoluteUrl(page, culture) is { } url && listed.Add(url))
					{
						urlset.Add(new XElement(Namespace + "url",
							new XElement(Namespace + "loc", url),
							new XElement(Namespace + "lastmod", page.UpdateDate.ToString("yyyy-MM-dd"))));
					}
				}
			}
		}

		return Results.Text($"<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n{urlset}", "application/xml");
	}

	/// <summary>
	/// The home pages on the request's host, each with a culture to list its pages in: every domain's on the host, including
	/// the domains that are only a path, such as <c>/fr</c>, which are on every host. When none is at the host's root, there's
	/// one more there, in the default language: the first home page without a domain, or else, on a host no domain names, such
	/// as localhost, the first home page, or on any other, the first that only has domains for other languages. It has to have
	/// <see cref="ISeoSettings"/>.
	/// </summary>
	protected virtual IEnumerable<(IPublishedContent Home, string Culture)> Homes(IUmbracoContext context, HttpRequest request)
	{
		var defaultCulture = defaultCultureAccessor.DefaultCulture;
		var current = new Uri($"{request.Scheme}://{request.Host}/");
		var domains = context.Domains?.GetAll(false).ToList() ?? [];
		var onHost = domains
			.Select(domain => new DomainAndUri(domain, current))
			.Where(domain => domain.Uri.IdnHost.Equals(current.IdnHost, StringComparison.OrdinalIgnoreCase))
			.ToList();

		foreach (var domain in onHost)
		{
			if (sites.Home(domain) is { } home)
			{
				yield return (home, domain.Culture ?? defaultCulture);
			}
		}

		if (onHost.Exists(domain => domain.Uri.AbsolutePath == "/"))
		{
			yield break;
		}

		var homes = sites.Homes()
			.Where(home => sites.Settings<ISeoSettings>(home) is not null && urlProvider.GetAbsoluteUrl(home, defaultCulture) is not null)
			.ToList();
		var atRoot = onHost.Count == 0
			? homes.FirstOrDefault()
			: homes.Find(home => !domains.Exists(domain => domain.ContentId == home.Id))
				?? (onHost.TrueForAll(domain => domain.Name.StartsWith('/')) ? homes.FirstOrDefault() : homes.Find(OnlyInOtherLanguages));
		if (atRoot is not null)
		{
			yield return (atRoot, defaultCulture);
		}

		// On the host, but without a domain anywhere for the default language, so that's at the host's root.
		bool OnlyInOtherLanguages(IPublishedContent home) =>
			onHost.Exists(domain => domain.ContentId == home.Id)
			&& !domains.Exists(domain => domain.ContentId == home.Id && (domain.Culture ?? defaultCulture).InvariantEquals(defaultCulture));
	}

	/// <summary>The published pages of the home page, in the current culture: itself and every page below it.</summary>
	protected virtual IEnumerable<IPublishedContent> Pages(IPublishedContent home) => home.DescendantsOrSelf();

	/// <summary>
	/// A page is listed when it has a template, so it can be visited, and isn't hidden from search engines (see
	/// <see cref="SeoExtensions.IsHiddenFromSearch"/>).
	/// </summary>
	protected virtual bool Listed(IPublishedContent page) => page.TemplateId > 0 && !page.IsHiddenFromSearch();
}
