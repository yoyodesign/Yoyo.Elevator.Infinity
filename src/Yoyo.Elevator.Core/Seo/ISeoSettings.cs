using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;

namespace Yoyo.Elevator.Seo;

/// <summary>A site's SEO settings, in its settings: a child of its home page. Taken on by the site's settings model.</summary>
public interface ISeoSettings : IPublishedContent
{
	/// <summary>The site's name; its home page's name without one.</summary>
	string? SiteName { get; }

	/// <summary>The page title's format, with <c>{page_name}</c> and <c>{site_name}</c>.</summary>
	string? TitleFormat { get; }

	string? DefaultDescription { get; }

	MediaWithCrops? DefaultSharingImage { get; }
}
