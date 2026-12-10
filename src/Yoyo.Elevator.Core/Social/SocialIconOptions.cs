using System.Reflection;

namespace Yoyo.Elevator.Social;

/// <summary>
/// The social media sites <see cref="SocialIcons"/> knows, and their icons' sprite. A site changes them in code, e.g.
/// <c>builder.Services.Configure&lt;SocialIconOptions&gt;(options =&gt; options.SpritePath = "/assets/social.svg");</c>
/// </summary>
public sealed class SocialIconOptions
{
	/// <summary>
	/// Core's sprite, with its package version, previews included, so browsers fetch it again after an upgrade that
	/// adds an icon. Browsers keep it for a year (see VersionedFilesComposer).
	/// </summary>
	public static readonly string DefaultSpritePath =
		$"/App_Plugins/Yoyo.Elevator/social.svg?v={typeof(SocialIconOptions).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split('+')[0]}";

	/// <summary>
	/// The sprite with the sites' icons. A site's own must have a symbol for each site's icon id, such as "linkedin".
	/// </summary>
	public string SpritePath { get; set; } = DefaultSpritePath;

	/// <summary>
	/// The sites, by domain, which also matches its subdomains, e.g. uk.linkedin.com. Add to or replace them, e.g.
	/// <c>options.Sites["mastodon.social"] = new("mastodon", "Mastodon", "/assets/more-social.svg");</c>
	/// </summary>
	public Dictionary<string, SocialSite> Sites { get; } = new(StringComparer.OrdinalIgnoreCase)
	{
		["bsky.app"] = new("bluesky", "Bluesky"),
		["facebook.com"] = new("facebook", "Facebook"),
		["fb.com"] = new("facebook", "Facebook"),
		["instagram.com"] = new("instagram", "Instagram"),
		["linkedin.com"] = new("linkedin", "LinkedIn"),
		["pinterest.com"] = new("pinterest", "Pinterest"),
		["pinterest.co.uk"] = new("pinterest", "Pinterest"),
		["twitter.com"] = new("x", "X"),
		["x.com"] = new("x", "X"),
		["youtu.be"] = new("youtube", "YouTube"),
		["youtube.com"] = new("youtube", "YouTube"),
	};
}
