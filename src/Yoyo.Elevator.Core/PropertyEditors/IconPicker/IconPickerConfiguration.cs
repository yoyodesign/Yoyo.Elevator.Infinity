using Umbraco.Cms.Core.PropertyEditors;

namespace Yoyo.Elevator.PropertyEditors;

/// <summary>
/// Data type settings for the Elevator Icon Picker property editor.
/// </summary>
public sealed class IconPickerConfiguration
{
	/// <summary>The sprite used when the data type doesn't set one: the site's own, built by its UI project.</summary>
	public const string DefaultSpritePath = "/assets/icons.svg";

	/// <summary>The URL of the SVG sprite whose symbols editors pick from.</summary>
	[ConfigurationField("spritePath")]
	public string? SpritePath { get; set; }
}
