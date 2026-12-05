using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PropertyEditors;
using Yoyo.Elevator.Media;

namespace Yoyo.Elevator.PropertyEditors;

/// <summary>
/// Turns a stored Elevator Video URL into the <see cref="Video"/> it links to, or null when nothing is stored or no
/// provider knows it (e.g. one was removed). Umbraco finds converters automatically, so this needs no registering.
/// </summary>
public sealed class VideoUrlPropertyValueConverter(IVideoParser videoParser) : PropertyValueConverterBase
{
	public override bool IsConverter(IPublishedPropertyType propertyType) =>
		propertyType.EditorAlias == VideoUrlPropertyEditor.EditorAlias;

	public override Type GetPropertyValueType(IPublishedPropertyType propertyType) => typeof(Video);

	public override PropertyCacheLevel GetPropertyCacheLevel(IPublishedPropertyType propertyType) => PropertyCacheLevel.Element;

	public override object? ConvertSourceToIntermediate(IPublishedElement owner, IPublishedPropertyType propertyType, object? source, bool preview) =>
		videoParser.Parse(source as string);

	public override object? ConvertIntermediateToObject(IPublishedElement owner, IPublishedPropertyType propertyType, PropertyCacheLevel referenceCacheLevel, object? inter, bool preview) =>
		inter;

	/// <summary>A link only counts as a value when it's to a video.</summary>
	public override bool? IsValue(object? value, PropertyValueLevel level) =>
		level == PropertyValueLevel.Source ? videoParser.Parse(value as string) is not null : value is Video;
}
