using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;
using Yoyo.Elevator.Extensions;

namespace Yoyo.Elevator.Seo;

/// <summary>
/// Works out a page's <see cref="PageMetadata"/>: its SEO tab first, then fallbacks, ending with the page's name. Each
/// field's fallbacks are a method of their own, so a site can change one by overriding it in a subclass, registered in a
/// composer that composes after <see cref="SeoComposer"/>:
/// <c>builder.Services.AddTransient&lt;PageMetadataBuilder, SitePageMetadataBuilder&gt;();</c>
/// </summary>
public class PageMetadataBuilder(IOptions<SeoOptions> options)
{
	/// <summary>The title format when the site's settings have none.</summary>
	public const string DefaultTitleFormat = "{page_name} | {site_name}";

	public PageMetadata Build(IPublishedContent page, HttpRequest request)
	{
		var settings = GetSettings(page);
		var siteName = GetSiteName(page);
		var seo = page as ISeoPage;

		var name = Title(page);
		var format = (settings?.TitleFormat).Or(DefaultTitleFormat);
		var description = Description(page).Or(settings?.DefaultDescription);

		return new PageMetadata(
			Title: format.Replace("{page_name}", name).Replace("{site_name}", siteName),
			Description: description,
			CanonicalUrl: CanonicalUrl(page, request),
			Robots: Robots(page),
			SharingTitle: (seo?.SharingTitle).Or(name),
			SharingDescription: (seo?.SharingDescription).Or(description),
			SharingImage: SharingImage(page) ?? settings?.DefaultSharingImage,
			Type: Type(page),
			SiteName: siteName,
			PublishedTime: PublishedTime(page),
			Locale: Locale(page),
			Alternates: Alternates(page));
	}

	/// <summary>The page's site settings.</summary>
	protected virtual ISeoSettings? GetSettings(IPublishedContent page) => page.GetSettings<ISeoSettings>();

	/// <summary>The page's site name.</summary>
	protected virtual string GetSiteName(IPublishedContent page) => page.GetSiteName();

	// The fallbacks, one method per field: the SEO tab's value, then any page type's own, in order.

	/// <summary>
	/// The title, before the Title format: the Meta title, then an article's title, or the page's name.
	/// </summary>
	protected virtual string Title(IPublishedContent page) => page switch
	{
		ISeoPage { MetaTitle: var title } when title.IsNotEmpty() => title,
		IArticlePage article => article.Title,
		_ => page.Name,
	};

	/// <summary>
	/// The description: the Meta description, then the Listing summary, or none, so the site's Default description is
	/// used.
	/// </summary>
	protected virtual string? Description(IPublishedContent page) => page switch
	{
		ISeoPage { MetaDescription: var description } when description.IsNotEmpty() => description,
		IListingPage { ListingSummary: var summary } when summary.IsNotEmpty() => summary,
		_ => null,
	};

	/// <summary>
	/// The sharing image: the Sharing image, then the Listing image, or none, so the site's Default sharing image is used.
	/// </summary>
	protected virtual MediaWithCrops? SharingImage(IPublishedContent page) => page switch
	{
		ISeoPage { SharingImage: { } image } => image,
		IListingPage { ListingImage: { } image } => image,
		_ => null,
	};

	/// <summary>The Open Graph type: "article" for an article, otherwise "website".</summary>
	protected virtual string Type(IPublishedContent page) => page is IArticlePage ? "article" : "website";

	/// <summary>An article's Date, as <c>article:published_time</c>, or null for other pages and an article without one.</summary>
	protected virtual string? PublishedTime(IPublishedContent page) => (page as IArticlePage)?.Date.ToIsoUtc();

	/// <summary>
	/// The page's locale for <c>og:locale</c>, e.g. en_GB: the request's culture, which Umbraco sets to the page's.
	/// </summary>
	protected virtual string Locale(IPublishedContent page) => CultureInfo.CurrentCulture.Name.Replace('-', '_');

	/// <summary>
	/// The page in each language it's published in, itself included, for <c>hreflang</c>. Empty for a page in one
	/// language (or none: invariant content), where alternates say nothing.
	/// </summary>
	protected virtual IReadOnlyList<PageAlternate> Alternates(IPublishedContent page)
	{
		List<PageAlternate> alternates =
		[
			.. page.Cultures.Keys
				.Where(culture => culture.IsNotEmpty())
				.Select(culture => new PageAlternate(culture, CultureUrl(page, culture)))
				.Where(alternate => Uri.IsWellFormedUriString(alternate.Url, UriKind.Absolute)),
		];

		return alternates.Count > 1 ? alternates : [];
	}

	/// <summary>The page's absolute URL in the culture, or "#" when it has none there.</summary>
	protected virtual string CultureUrl(IPublishedContent page, string culture) => page.Url(culture, UrlMode.Absolute);

	/// <summary>
	/// The page's own absolute URL, with only the query string parameters in
	/// <see cref="SeoOptions.CanonicalQueryParameters"/>. Editors can't change it: a mistaken canonical URL can take a page
	/// out of search results.
	/// </summary>
	protected virtual string CanonicalUrl(IPublishedContent page, HttpRequest request)
	{
		var kept = request.Query.Where(parameter => options.Value.CanonicalQueryParameters.Contains(parameter.Key, StringComparer.OrdinalIgnoreCase));
		return page.Url(mode: UrlMode.Absolute) + QueryString.Create(kept);
	}

	/// <summary>
	/// noindex when indexing is off or the page is hidden from search engines (see
	/// <see cref="SeoExtensions.IsHiddenFromSearch"/>), and nofollow when its links aren't to be followed.
	/// </summary>
	protected virtual string? Robots(IPublishedContent page)
	{
		List<string> robots = [];
		if (!options.Value.AllowIndexing || page.IsHiddenFromSearch())
		{
			robots.Add("noindex");
		}
		if (page is ISeoPage { NoFollow: true })
		{
			robots.Add("nofollow");
		}

		return robots.Count > 0 ? string.Join(", ", robots) : null;
	}
}
