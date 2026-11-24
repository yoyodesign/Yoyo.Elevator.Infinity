using Umbraco.Cms.Core.PropertyEditors;

namespace Yoyo.Elevator.PropertyEditors;

/// <summary>
/// Data type settings for the Elevator Heading property editor.
/// </summary>
public sealed class HeadingConfiguration
{
	public const string FallbackElement = "h1";

	/// <summary>The elements editors can choose from. Empty means only <see cref="FallbackElement"/>.</summary>
	[ConfigurationField("allowedElements")]
	public string[] AllowedElements { get; set; } = [];

	/// <summary>The element used until an editor picks one.</summary>
	[ConfigurationField("defaultElement")]
	public string? DefaultElement { get; set; }
}
