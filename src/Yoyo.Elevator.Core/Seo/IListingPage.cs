using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;

namespace Yoyo.Elevator.Seo;

/// <summary>
/// How a page appears in lists, from its Listing tab, used as a fallback for its description and sharing image. Taken
/// on by the site's Listing composition.
/// </summary>
public interface IListingPage : IPublishedContent
{
	string? ListingSummary { get; }

	MediaWithCrops? ListingImage { get; }
}
