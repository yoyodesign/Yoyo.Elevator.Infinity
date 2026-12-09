namespace Yoyo.Elevator.Media;

/// <summary>An online video, found by an <see cref="IVideoProvider"/> from a link to it.</summary>
/// <param name="Provider">Who hosts it, e.g. "YouTube".</param>
/// <param name="Id">Its ID on the provider.</param>
/// <param name="EmbedUrl">
/// The player, which should play straight away (autoplay), as it's only loaded when a visitor plays the video, and
/// set no cookies until then.
/// </param>
/// <param name="WatchUrl">The video's page, for a visitor without the player.</param>
/// <param name="ThumbnailUrl">A still of the video, shown when it has no poster, or nothing.</param>
/// <param name="SchemaEmbedUrl">
/// The player without the settings in <paramref name="EmbedUrl"/>, such as autoplay, for structured data, or nothing to
/// use <paramref name="EmbedUrl"/>.
/// </param>
/// <param name="LargeThumbnailUrl">
/// A sharper still than <paramref name="ThumbnailUrl"/>, which the provider may not have, or nothing. YouTube only has
/// one for a video uploaded in HD, and answers for one it hasn't with a 120x90 placeholder.
/// </param>
public sealed record Video(
	string Provider,
	string Id,
	string EmbedUrl,
	string WatchUrl,
	string? ThumbnailUrl = null,
	string? SchemaEmbedUrl = null,
	string? LargeThumbnailUrl = null);
