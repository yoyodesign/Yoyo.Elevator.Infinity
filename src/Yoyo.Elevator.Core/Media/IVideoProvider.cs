namespace Yoyo.Elevator.Media;

/// <summary>
/// Finds the videos on one platform from links to them, for <see cref="IVideoParser"/>. Core has YouTube's and
/// Vimeo's. To support another platform, implement this and register it in a composer:
/// <c>builder.Services.AddSingleton&lt;IVideoProvider, WistiaVideoProvider&gt;()</c>.
/// </summary>
public interface IVideoProvider
{
	/// <summary>The platform's name, e.g. "YouTube", shown to editors as one of the sites they can link to.</summary>
	string Name { get; }

	/// <summary>The video a link goes to, or nothing when it isn't one of this platform's.</summary>
	/// <param name="value">The link or ID as the editor entered it, trimmed.</param>
	/// <param name="uri">The value as a URL, with https:// added when it has no scheme, or nothing when it can't be one.</param>
	Video? Parse(string value, Uri? uri);
}
