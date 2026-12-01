using ElevatorSite.Core.Articles;
using ElevatorSite.Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;
using Yoyo.Elevator.Extensions;

namespace ElevatorSite.Core.Seo;

/// <summary>
/// Works out a page's <see cref="PageMetadata"/>: its SEO tab first, then fallbacks, ending with the page's name. To
/// change a fallback, such as a page type using its own heading as its title, add a case to that field's method below.
/// </summary>
public sealed class PageMetadataBuilder(IOptions<SeoOptions> options)
{
	private const string DefaultTitleFormat = "{page_name} | {site_name}";

	// The query string parameters a canonical URL keeps, because they change what a page shows: the Article List's page,
	// so /news/?page=2 is a page of its own. Any other parameter, such as its tag filter or a utm_source, is dropped. Add
	// a component's or page type's parameter here when it should make a page of its own.
	private static readonly string[] CanonicalQueryParameters = [ArticleListQuery.Page];

	public PageMetadata Build(IPublishedContent page, HttpRequest request)
	{
		var settings = page.GetSettings();
		var siteName = page.GetSiteName();
		var seo = page as ISeoComposition;

		var name = Title(page);
		var format = settings?.TitleFormat.IsNotEmpty() == true ? settings.TitleFormat : DefaultTitleFormat;
		var description = Description(page) ?? (settings?.DefaultDescription.IsNotEmpty() == true ? settings.DefaultDescription : null);

		return new PageMetadata(
			Title: format.Replace("{page_name}", name).Replace("{site_name}", siteName),
			Description: description,
			CanonicalUrl: CanonicalUrl(page, request),
			Robots: Robots(page),
			SharingTitle: seo?.SharingTitle.IsNotEmpty() == true ? seo.SharingTitle : name,
			SharingDescription: seo?.SharingDescription.IsNotEmpty() == true ? seo.SharingDescription : description,
			SharingImage: SharingImage(page) ?? settings?.DefaultSharingImage,
			Type: page is ArticlePage ? "article" : "website",
			SiteName: siteName);
	}

	// The fallbacks, one method per field: the SEO tab's value, then any page type's own, in order.

	/// <summary>
	/// The title, before the Title format: the Meta title, then an Article Page's title (its Article title or name), or
	/// the page's name.
	/// </summary>
	private static string Title(IPublishedContent page) => page switch
	{
		ISeoComposition { MetaTitle: var title } when title.IsNotEmpty() => title,
		ArticlePage article => article.Title,
		_ => page.Name,
	};

	/// <summary>
	/// The description: the Meta description, then the Listing summary, or none, so the Default description in Settings
	/// is used.
	/// </summary>
	private static string? Description(IPublishedContent page) => page switch
	{
		ISeoComposition { MetaDescription: var description } when description.IsNotEmpty() => description,
		IListingComposition { ListingSummary: var summary } when summary.IsNotEmpty() => summary,
		_ => null,
	};

	/// <summary>
	/// The sharing image: the Sharing image, then the Listing image, or none, so the Default sharing image in Settings is
	/// used.
	/// </summary>
	private static MediaWithCrops? SharingImage(IPublishedContent page) => page switch
	{
		ISeoComposition { SharingImage: { } image } => image,
		IListingComposition { ListingImage: { } image } => image,
		_ => null,
	};

	/// <summary>
	/// The page's own absolute URL, with only the query string parameters in <see cref="CanonicalQueryParameters"/>.
	/// Editors can't change it: a mistaken canonical URL can take a page out of search results.
	/// </summary>
	private static string CanonicalUrl(IPublishedContent page, HttpRequest request)
	{
		var kept = request.Query.Where(parameter => CanonicalQueryParameters.Contains(parameter.Key, StringComparer.OrdinalIgnoreCase));
		return page.Url(mode: UrlMode.Absolute) + QueryString.Create(kept);
	}

	/// <summary>
	/// noindex when indexing is off, the page is hidden or it's an Error Page, which is never indexed, and nofollow when
	/// its links aren't to be followed.
	/// </summary>
	private string? Robots(IPublishedContent page)
	{
		var seo = page as ISeoComposition;

		List<string> robots = [];
		if (!options.Value.AllowIndexing || seo?.NoIndex == true || page is ErrorPage)
		{
			robots.Add("noindex");
		}
		if (seo?.NoFollow == true)
		{
			robots.Add("nofollow");
		}

		return robots.Count > 0 ? string.Join(", ", robots) : null;
	}
}
