using System.Text.RegularExpressions;
using Microsoft.AspNetCore.WebUtilities;

namespace Yoyo.Elevator.Media;

/// <summary>
/// Vimeo videos, from a page or player link, an unlisted video's too, or an ID (digits). The player doesn't track
/// (dnt). Vimeo has no thumbnail URL without an API call, so its videos have none.
/// </summary>
public sealed partial class VimeoVideoProvider : IVideoProvider
{
	public string Name => "Vimeo";

	public Video? Parse(string value, Uri? uri)
	{
		if (Id().IsMatch(value))
		{
			return Video(value, null);
		}

		if (uri?.Host.ToLowerInvariant() is not ("vimeo.com" or "www.vimeo.com" or "player.vimeo.com"))
		{
			return null;
		}

		// The ID is the first number in the path, e.g. vimeo.com/channels/staffpicks/123, and an unlisted video's hash
		// follows it, or is in ?h=.
		var segments = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
		var index = Array.FindIndex(segments, Id().IsMatch);
		if (index < 0)
		{
			return null;
		}

		var hash = index + 1 < segments.Length ? segments[index + 1] : QueryHelpers.ParseQuery(uri.Query).GetValueOrDefault("h").FirstOrDefault();
		return Video(segments[index], string.IsNullOrEmpty(hash) ? null : hash);
	}

	private static Video Video(string id, string? hash) =>
		new("Vimeo", id, $"https://player.vimeo.com/video/{id}?autoplay=1&dnt=1" + (hash is null ? "" : $"&h={hash}"), $"https://vimeo.com/{id}" + (hash is null ? "" : $"/{hash}"));

	[GeneratedRegex("^[0-9]+$")]
	private static partial Regex Id();
}
