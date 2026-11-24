using System.Text.Json;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PropertyEditors;
using Yoyo.Elevator.Extensions;

namespace Yoyo.Elevator.PropertyEditors;

/// <summary>
/// Turns a stored Elevator Heading value into a <see cref="Heading"/>, or null when nothing is stored.
/// Umbraco finds converters automatically, so this needs no registering.
/// </summary>
public sealed class HeadingPropertyValueConverter : PropertyValueConverterBase
{
	private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

	public override bool IsConverter(IPublishedPropertyType propertyType) =>
		propertyType.EditorAlias == HeadingPropertyEditor.EditorAlias;

	public override Type GetPropertyValueType(IPublishedPropertyType propertyType) => typeof(Heading);

	public override PropertyCacheLevel GetPropertyCacheLevel(IPublishedPropertyType propertyType) => PropertyCacheLevel.Element;

	public override object? ConvertSourceToIntermediate(IPublishedElement owner, IPublishedPropertyType propertyType, object? source, bool preview) =>
		Parse(source as string, propertyType.DataType.ConfigurationAs<HeadingConfiguration>());

	public override object? ConvertIntermediateToObject(IPublishedElement owner, IPublishedPropertyType propertyType, PropertyCacheLevel referenceCacheLevel, object? inter, bool preview) =>
		inter;

	/// <summary>A heading only counts as a value when it has text, even if an element was chosen.</summary>
	public override bool? IsValue(object? value, PropertyValueLevel level) =>
		level == PropertyValueLevel.Source ? Parse(value as string, null).IsNotEmpty() : (value as Heading).IsNotEmpty();

	/// <summary>
	/// Reads a stored value, or null when nothing is stored. The text is empty when only an element was chosen.
	/// Plain text (not JSON) is treated as the heading text, so a property can switch to this editor from a
	/// textbox. An element that isn't allowed (e.g. after the data type changed) becomes the default element.
	/// </summary>
	internal static Heading? Parse(string? source, HeadingConfiguration? configuration)
	{
		if (string.IsNullOrWhiteSpace(source))
		{
			return null;
		}

		var stored = source.TrimStart().StartsWith('{') ? Deserialize(source) : new StoredHeading { Text = source };
		if (stored is null || (string.IsNullOrWhiteSpace(stored.Text) && string.IsNullOrWhiteSpace(stored.Element)))
		{
			return null;
		}

		var allowed = AllowedElements(configuration);
		var element = Normalise(stored.Element);
		return new Heading(stored.Text ?? string.Empty, allowed.Contains(element) ? element : DefaultElement(configuration, allowed));
	}

	private static StoredHeading? Deserialize(string json)
	{
		try
		{
			return JsonSerializer.Deserialize<StoredHeading>(json, JsonOptions);
		}
		catch (JsonException)
		{
			return null;
		}
	}

	private static string[] AllowedElements(HeadingConfiguration? configuration)
	{
		var allowed = (configuration?.AllowedElements ?? []).Select(Normalise).Where(e => e.Length > 0).ToArray();
		return allowed.Length > 0 ? allowed : [HeadingConfiguration.FallbackElement];
	}

	private static string DefaultElement(HeadingConfiguration? configuration, string[] allowed)
	{
		var configured = Normalise(configuration?.DefaultElement);
		return allowed.Contains(configured) ? configured : allowed[0];
	}

	private static string Normalise(string? element) => element?.Trim().ToLowerInvariant() ?? string.Empty;

	private sealed class StoredHeading
	{
		public string? Text { get; init; }
		public string? Element { get; init; }
	}
}
