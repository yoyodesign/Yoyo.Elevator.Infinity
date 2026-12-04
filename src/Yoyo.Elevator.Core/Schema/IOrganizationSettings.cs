using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;

namespace Yoyo.Elevator.Schema;

/// <summary>
/// The organisation behind a site, in its settings: a child of its home page. Taken on by the site's settings model, for
/// the home page's <c>Organization</c> structured data.
/// </summary>
public interface IOrganizationSettings : IPublishedContent
{
	/// <summary>The organisation's logo, e.g. the header's.</summary>
	MediaWithCrops? Logo { get; }

	/// <summary>Links to the organisation's social media profiles, as its <c>sameAs</c>.</summary>
	IEnumerable<Link>? SocialLinks { get; }
}
