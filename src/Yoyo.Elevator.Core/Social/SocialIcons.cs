using Microsoft.Extensions.Options;
using Yoyo.Elevator.PropertyEditors;

namespace Yoyo.Elevator.Social;

/// <summary>
/// Finds a social media site's icon and name from a link to it, by its domain, including any subdomain, e.g.
/// https://uk.linkedin.com/company/example. The sites and their sprite are in <see cref="SocialIconOptions"/>.
/// </summary>
/// <example><code>@inject SocialIcons SocialIcons … var site = SocialIcons.Find(link.Url);</code></example>
public class SocialIcons(IOptions<SocialIconOptions> options)
{
	/// <summary>The icon and name of the site the URL is on, or null when it isn't one of them.</summary>
	public virtual (Icon Icon, string Name)? Find(string? url)
	{
		if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
		{
			return null;
		}

		foreach (var (domain, site) in options.Value.Sites)
		{
			if (uri.Host.Equals(domain, StringComparison.OrdinalIgnoreCase) || uri.Host.EndsWith($".{domain}", StringComparison.OrdinalIgnoreCase))
			{
				return (new Icon(site.Icon, site.SpritePath ?? options.Value.SpritePath), site.Name);
			}
		}

		return null;
	}
}
