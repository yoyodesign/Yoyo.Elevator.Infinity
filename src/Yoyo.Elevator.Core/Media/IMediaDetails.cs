using Umbraco.Cms.Core.Models.PublishedContent;

namespace Yoyo.Elevator.Media;

/// <summary>An image's details. Taken on by the site's Media Details composition.</summary>
public interface IMediaDetails : IPublishedContent
{
	/// <summary>Describes the image for people who can't see it; empty when it's only decorative.</summary>
	string? AlternativeText { get; }
}
