using System.Text.Json.Nodes;

namespace Yoyo.Elevator.Schema;

/// <summary>
/// One schema.org item for a page, e.g. the site's <c>WebSite</c> or the page's <c>BreadcrumbList</c>, whether an editor
/// added it or an <see cref="ISchemaProvider"/> made it. Make one with <see cref="Create"/>.
/// </summary>
public sealed record SchemaItem
{
	private SchemaItem(string type, JsonObject properties)
	{
		Type = type;
		Properties = properties;
	}

	/// <summary>The schema.org type, e.g. <c>Organization</c>.</summary>
	public string Type { get; }

	/// <summary>The schema.org properties that have a value, by name, e.g. <c>name</c> and <c>sameAs</c>.</summary>
	public JsonObject Properties { get; }

	/// <summary>
	/// An item of the type with a copy of the properties, leaving out blank text and empty lists and objects (at any depth).
	/// Null when there's no type or no property is left, since an item without values says nothing.
	/// </summary>
	public static SchemaItem? Create(string? type, JsonNode? properties) =>
		!string.IsNullOrWhiteSpace(type) && WithoutEmptyValues(properties) is JsonObject kept ? new SchemaItem(type.Trim(), kept) : null;

	/// <summary>
	/// This item with the fallback's properties it doesn't have, e.g. an editor's <c>WebSite</c> with only an alternate
	/// name and the <see cref="WebSiteSchemaProvider"/>'s, with the site's name and URL. A property this item has is taken
	/// whole, so a list or an object isn't combined with the fallback's.
	/// </summary>
	public SchemaItem Merge(SchemaItem fallback)
	{
		var properties = (JsonObject)fallback.Properties.DeepClone();
		foreach (var (name, value) in Properties)
		{
			properties[name] = value?.DeepClone();
		}

		return new SchemaItem(Type, properties);
	}

	/// <summary>The item as JSON-LD, for a <c>&lt;script type="application/ld+json"&gt;</c>. It's safe to put in HTML as it is.</summary>
	public string ToJsonLd()
	{
		var item = new JsonObject
		{
			["@context"] = "https://schema.org",
			["@type"] = Type,
		};

		foreach (var (name, value) in Properties)
		{
			item[name] = value?.DeepClone();
		}

		// The default encoder escapes <, > and &, so a value can't close the script element.
		return item.ToJsonString();
	}

	/// <summary>A copy of the value without blank text and empty lists or objects, or null when nothing is left.</summary>
	private static JsonNode? WithoutEmptyValues(JsonNode? value)
	{
		switch (value)
		{
			case JsonObject obj:
				var copy = new JsonObject();
				foreach (var (name, property) in obj)
				{
					if (WithoutEmptyValues(property) is { } kept)
					{
						copy[name] = kept;
					}
				}
				return copy.Count > 0 ? copy : null;

			case JsonArray list:
				var items = new JsonArray();
				foreach (var item in list)
				{
					if (WithoutEmptyValues(item) is { } kept)
					{
						items.Add(kept);
					}
				}
				return items.Count > 0 ? items : null;

			case JsonValue text when text.TryGetValue(out string? s):
				return string.IsNullOrWhiteSpace(s) ? null : JsonValue.Create(s.Trim());

			default:
				return value?.DeepClone();
		}
	}
}
