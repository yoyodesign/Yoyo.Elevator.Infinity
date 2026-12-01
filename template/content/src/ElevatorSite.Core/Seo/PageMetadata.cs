using Umbraco.Cms.Core.Models;

namespace ElevatorSite.Core.Seo;

/// <summary>
/// What the _Metadata partial puts in a page's head, with every fallback already applied by
/// <see cref="PageMetadataBuilder"/>. Robots is null when the page may be indexed and its links followed.
/// </summary>
public sealed record PageMetadata(
	string Title,
	string? Description,
	string CanonicalUrl,
	string? Robots,
	string SharingTitle,
	string? SharingDescription,
	MediaWithCrops? SharingImage,
	string Type,
	string SiteName);
