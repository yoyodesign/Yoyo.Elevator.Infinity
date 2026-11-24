using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PropertyEditors;

namespace Yoyo.Elevator.PropertyEditors;

/// <summary>
/// Turns a stored Elevator Icon Picker value (the symbol's name) into an <see cref="Icon"/> with the data type's sprite, or
/// null when no icon is picked. Umbraco finds converters automatically, so this needs no registering.
/// </summary>
public sealed class IconPickerPropertyValueConverter : PropertyValueConverterBase
{
	public override bool IsConverter(IPublishedPropertyType propertyType) =>
		propertyType.EditorAlias == IconPickerPropertyEditor.EditorAlias;

	public override Type GetPropertyValueType(IPublishedPropertyType propertyType) => typeof(Icon);

	public override PropertyCacheLevel GetPropertyCacheLevel(IPublishedPropertyType propertyType) => PropertyCacheLevel.Element;

	public override object? ConvertSourceToIntermediate(IPublishedElement owner, IPublishedPropertyType propertyType, object? source, bool preview) =>
		Parse(source as string, propertyType.DataType.ConfigurationAs<IconPickerConfiguration>());

	public override object? ConvertIntermediateToObject(IPublishedElement owner, IPublishedPropertyType propertyType, PropertyCacheLevel referenceCacheLevel, object? inter, bool preview) =>
		inter;

	public override bool? IsValue(object? value, PropertyValueLevel level) =>
		level == PropertyValueLevel.Source ? !string.IsNullOrWhiteSpace(value as string) : value is Icon;

	/// <summary>Reads a stored value. The sprite is the data type's, or <see cref="IconPickerConfiguration.DefaultSpritePath"/>.</summary>
	internal static Icon? Parse(string? source, IconPickerConfiguration? configuration)
	{
		if (string.IsNullOrWhiteSpace(source))
		{
			return null;
		}

		var spritePath = configuration?.SpritePath?.Trim();
		return new Icon(source.Trim(), string.IsNullOrEmpty(spritePath) ? IconPickerConfiguration.DefaultSpritePath : spritePath);
	}
}
