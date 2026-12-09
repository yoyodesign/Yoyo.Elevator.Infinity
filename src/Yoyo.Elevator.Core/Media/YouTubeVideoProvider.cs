using System.Text.RegularExpressions;
using Microsoft.AspNetCore.WebUtilities;

namespace Yoyo.Elevator.Media;

/// <summary>
/// YouTube videos, from a watch, share (youtu.be), Shorts, live or embed link, or an ID (11 characters). The player
/// is YouTube's privacy-enhanced one (youtube-nocookie.com), which takes messages from the page (enablejsapi), so it
/// can be paused.
/// </summary>
public sealed partial class YouTubeVideoProvider : IVideoProvider
{
	public string Name => "YouTube";

	public Video? Parse(string value, Uri? uri)
	{
		if (Id().IsMatch(value))
		{
			return Video(value);
		}

		var host = uri?.Host.ToLowerInvariant();
		var segments = uri?.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries) ?? [];

		if (host is "youtu.be" or "www.youtu.be")
		{
			return Video(segments.FirstOrDefault());
		}

		if (host is "youtube.com" or "youtube-nocookie.com" || host?.EndsWith(".youtube.com") == true || host?.EndsWith(".youtube-nocookie.com") == true)
		{
			return segments switch
			{
				["watch"] => Video(QueryHelpers.ParseQuery(uri!.Query).GetValueOrDefault("v")),
				["embed" or "shorts" or "live" or "v", var id, ..] => Video(id),
				_ => null,
			};
		}

		return null;
	}

	private static Video? Video(string? id) =>
		id is not null && Id().IsMatch(id)
			? new("YouTube", id, $"https://www.youtube-nocookie.com/embed/{id}?autoplay=1&enablejsapi=1", $"https://www.youtube.com/watch?v={id}", $"https://i.ytimg.com/vi/{id}/hqdefault.jpg", $"https://www.youtube.com/embed/{id}", $"https://i.ytimg.com/vi/{id}/maxresdefault.jpg")
			: null;

	[GeneratedRegex("^[A-Za-z0-9_-]{11}$")]
	private static partial Regex Id();
}
