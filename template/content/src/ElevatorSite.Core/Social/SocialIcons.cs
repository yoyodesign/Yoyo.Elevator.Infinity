using Yoyo.Elevator.PropertyEditors;

namespace ElevatorSite.Core.Social;

/// <summary>
/// Finds a social media site's icon in the /assets/social.svg sprite from a link to it, by its domain, including any
/// subdomain, e.g. https://uk.linkedin.com/company/example.
/// </summary>
public static class SocialIcons
{
	private const string SpritePath = "/assets/social.svg";

	// The sites' domains, with their icon in the sprite and their name.
	private static readonly Dictionary<string, (string Icon, string Name)> Sites = new(StringComparer.OrdinalIgnoreCase)
	{
		["bsky.app"] = ("bluesky", "Bluesky"),
		["facebook.com"] = ("facebook", "Facebook"),
		["fb.com"] = ("facebook", "Facebook"),
		["instagram.com"] = ("instagram", "Instagram"),
		["linkedin.com"] = ("linkedin", "LinkedIn"),
		["pinterest.com"] = ("pinterest", "Pinterest"),
		["pinterest.co.uk"] = ("pinterest", "Pinterest"),
		["twitter.com"] = ("x", "X"),
		["x.com"] = ("x", "X"),
		["youtu.be"] = ("youtube", "YouTube"),
		["youtube.com"] = ("youtube", "YouTube"),
	};

	/// <summary>The icon and name of the site the URL is on, or null when it isn't one of them.</summary>
	public static (Icon Icon, string Name)? Find(string? url)
	{
		if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
		{
			return null;
		}

		foreach (var (domain, site) in Sites)
		{
			if (uri.Host.Equals(domain, StringComparison.OrdinalIgnoreCase) || uri.Host.EndsWith($".{domain}", StringComparison.OrdinalIgnoreCase))
			{
				return (new Icon(site.Icon, SpritePath), site.Name);
			}
		}

		return null;
	}
}
