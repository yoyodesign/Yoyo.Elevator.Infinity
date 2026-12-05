using System.Text.Json;
using System.Text.Json.Nodes;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PropertyEditors;
using Yoyo.Elevator.Schema;

namespace Yoyo.Elevator.PropertyEditors;

/// <summary>
/// Turns a stored Elevator Schema value into its <see cref="SchemaItem"/>s, leaving out empty values and items with none.
/// Umbraco finds converters automatically, so this needs no registering.
/// </summary>
public sealed class SchemaPropertyValueConverter : PropertyValueConverterBase
{
	public override bool IsConverter(IPublishedPropertyType propertyType) =>
		propertyType.EditorAlias == SchemaPropertyEditor.EditorAlias;

	public override Type GetPropertyValueType(IPublishedPropertyType propertyType) => typeof(IReadOnlyList<SchemaItem>);

	public override PropertyCacheLevel GetPropertyCacheLevel(IPublishedPropertyType propertyType) => PropertyCacheLevel.Element;

	public override object? ConvertSourceToIntermediate(IPublishedElement owner, IPublishedPropertyType propertyType, object? source, bool preview) =>
		Parse(source as string);

	public override object? ConvertIntermediateToObject(IPublishedElement owner, IPublishedPropertyType propertyType, PropertyCacheLevel referenceCacheLevel, object? inter, bool preview) =>
		inter;

	public override bool? IsValue(object? value, PropertyValueLevel level) =>
		level == PropertyValueLevel.Source ? !string.IsNullOrWhiteSpace(value as string) : value is IReadOnlyList<SchemaItem> { Count: > 0 };

	/// <summary>Reads a stored value. Anything that isn't a list of items with a type is ignored.</summary>
	internal static IReadOnlyList<SchemaItem> Parse(string? source)
	{
		if (string.IsNullOrWhiteSpace(source))
		{
			return [];
		}

		JsonNode? node;
		try
		{
			node = JsonNode.Parse(source);
		}
		catch (JsonException)
		{
			return [];
		}

		if (node is not JsonArray array)
		{
			return [];
		}

		return
		[
			.. array
				.OfType<JsonObject>()
				.Select(item => SchemaItem.Create(item["type"] is JsonValue type && type.TryGetValue(out string? name) ? name : null, item["values"]))
				.OfType<SchemaItem>(),
		];
	}
}
