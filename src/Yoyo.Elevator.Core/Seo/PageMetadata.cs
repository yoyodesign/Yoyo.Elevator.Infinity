using Umbraco.Cms.Core.Models;

namespace Yoyo.Elevator.Seo;

/// <summary>
/// What the _Metadata partial puts in a page's head, with every fallback already applied by
/// <see cref="PageMetadataBuilder"/>. Robots is null when the page may be indexed and its links followed.
/// PublishedTime is an article's date (ISO 8601, UTC), and Alternates are the page in each of its languages, for
/// <c>hreflang</c>, empty unless it has more than one.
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
	string SiteName,
	string? PublishedTime,
	string Locale,
	IReadOnlyList<PageAlternate> Alternates);

/// <summary>The page in one of its languages: its culture, e.g. en-GB, and its absolute URL in it.</summary>
public sealed record PageAlternate(string Culture, string Url);
