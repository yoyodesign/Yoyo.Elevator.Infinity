using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace ElevatorSite.Core.Models;

public static class SettingsExtensions
{
	/// <summary>
	/// The Settings of the content's site: the first Settings under its Home, or null when there are none.
	/// </summary>
	/// <example><code>var siteName = Umbraco.AssignedContentItem.GetSettings()?.SiteName;</code></example>
	public static Settings? GetSettings(this IPublishedContent content) => content.Root().FirstChild<Settings>();
}
