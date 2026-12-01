using Umbraco.Cms.Core.Models.PublishedContent;
using Yoyo.Elevator.Extensions;

namespace ElevatorSite.Core.Models;

public static class SettingsExtensions
{
	/// <summary>
	/// The Settings of the content's site: the first Settings under its Home, or null when there are none. For the site's
	/// name, use Core's <c>GetSiteName()</c>.
	/// </summary>
	/// <example><code>var logo = Umbraco.AssignedContentItem.GetSettings()?.Logo;</code></example>
	public static Settings? GetSettings(this IPublishedContent content) => content.GetSettings<Settings>();
}
