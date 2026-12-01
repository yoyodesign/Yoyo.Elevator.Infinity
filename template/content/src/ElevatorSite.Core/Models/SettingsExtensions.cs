using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;
using Yoyo.Elevator.Extensions;

namespace ElevatorSite.Core.Models;

public static class SettingsExtensions
{
	/// <summary>
	/// The Settings of the content's site: the first Settings under its Home, or null when there are none.
	/// </summary>
	/// <example><code>var logo = Umbraco.AssignedContentItem.GetSettings()?.Logo;</code></example>
	public static Settings? GetSettings(this IPublishedContent content) => content.Root().FirstChild<Settings>();

	/// <summary>
	/// The name of the content's site: the Site name in its Settings, or its Home's name without one.
	/// </summary>
	public static string GetSiteName(this IPublishedContent content)
	{
		var siteName = content.GetSettings()?.SiteName;
		return siteName.IsNotEmpty() ? siteName : content.Root().Name;
	}
}
