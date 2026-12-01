using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;

namespace Yoyo.Elevator.Seo;

/// <summary>A page's SEO tab: its search and sharing fields. Taken on by the site's SEO composition.</summary>
public interface ISeoPage : IPublishedContent
{
	string? MetaTitle { get; }

	string? MetaDescription { get; }

	/// <summary>Hides the page from search engines: <c>noindex</c>, and left out of the sitemap.</summary>
	bool NoIndex { get; }

	/// <summary>Asks search engines not to follow the page's links: <c>nofollow</c>.</summary>
	bool NoFollow { get; }

	string? SharingTitle { get; }

	string? SharingDescription { get; }

	MediaWithCrops? SharingImage { get; }
}
