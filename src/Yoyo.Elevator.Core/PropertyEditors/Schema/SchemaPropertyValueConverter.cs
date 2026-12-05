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

		return [.. array.OfType<JsonObject>().Select(Item).OfType<SchemaItem>()];
	}

	/// <summary>
	/// An item, of its type or, when it has one, the subtype in its <c>@type</c> value, e.g. an <c>AboutPage</c> picked for
	/// a <c>WebPage</c>. An item with a subtype is kept without other values, since it changes a provider's item's type.
	/// </summary>
	private static SchemaItem? Item(JsonObject item)
	{
		var values = item["values"]?.DeepClone() as JsonObject;
		var subtype = Text(values?["@type"]);
		values?.Remove("@type");

		return string.IsNullOrWhiteSpace(subtype)
			? SchemaItem.Create(Text(item["type"]), values)
			: SchemaItem.Create(subtype, values, keepEmpty: true);
	}

	private static string? Text(JsonNode? node) => node is JsonValue value && value.TryGetValue(out string? text) ? text : null;
}
