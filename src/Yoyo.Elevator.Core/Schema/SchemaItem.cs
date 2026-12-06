using System.Text.Json;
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
	/// True for a provider's item that's only rendered when an editor's item merges with it, such as the site's
	/// <c>Organization</c> on pages other than the home page. Make one with <see cref="AsFallback"/>.
	/// </summary>
	public bool IsFallback { get; private init; }

	/// <summary>This item, rendered only when an editor's item of its kind merges with it.</summary>
	public SchemaItem AsFallback() => this with { IsFallback = true };

	/// <summary>
	/// An item of the type with a copy of the properties, leaving out blank text and empty lists and objects (at any depth).
	/// Null when there's no type or no property is left, since an item without values says nothing.
	/// </summary>
	public static SchemaItem? Create(string? type, JsonNode? properties) => Create(type, properties, keepEmpty: false);

	/// <summary>
	/// As <see cref="Create(string?, JsonNode?)"/>, but with <paramref name="keepEmpty"/>, an item whose type says something
	/// itself is kept without properties, e.g. an editor's <c>AboutPage</c> for a provider's <c>WebPage</c>.
	/// </summary>
	internal static SchemaItem? Create(string? type, JsonNode? properties, bool keepEmpty) =>
		string.IsNullOrWhiteSpace(type) ? null
		: WithoutEmptyValues(properties) is JsonObject kept ? new SchemaItem(type.Trim(), kept)
		: keepEmpty ? new SchemaItem(type.Trim(), [])
		: null;

	/// <summary>
	/// Whether the items are of the same kind: the same type, or types with the same base, such as an <c>AboutPage</c> and a
	/// <c>WebPage</c>, or a <c>TechArticle</c> and an <c>Article</c>. An editor's item merges with a provider's of its kind.
	/// </summary>
	public bool IsKindOf(SchemaItem other) => BaseType(Type) == BaseType(other.Type);

	/// <summary>The schema.org types whose items merge with their base type's, by type.</summary>
	private static readonly Dictionary<string, string> BaseTypes = Subtypes(
			"WebPage",
			"AboutPage", "CheckoutPage", "CollectionPage", "ContactPage", "FAQPage", "ImageGallery", "ItemPage", "MediaGallery",
			"MedicalWebPage", "ProfilePage", "QAPage", "SearchResultsPage", "VideoGallery")
		.Concat(Subtypes(
			"Article",
			"AdvertiserContentArticle", "BlogPosting", "NewsArticle", "Report", "SatiricalArticle", "ScholarlyArticle",
			"SocialMediaPosting", "TechArticle"))
		.ToDictionary();

	private static IEnumerable<KeyValuePair<string, string>> Subtypes(string baseType, params string[] types) =>
		types.Select(type => KeyValuePair.Create(type, baseType));

	private static string BaseType(string type) => BaseTypes.GetValueOrDefault(type, type);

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

	/// <summary>
	/// The items as one JSON-LD graph, for a <c>&lt;script type="application/ld+json"&gt;</c>, so they can refer to each
	/// other by <c>@id</c>. It's safe to put in HTML as it is.
	/// </summary>
	public static string ToJsonLd(IEnumerable<SchemaItem> items)
	{
		var graph = new JsonArray([.. items.Select(item => item.ToNode())]);

		// Indented to be readable in the page's source. The default encoder escapes <, > and &, so a value can't close the
		// script element.
		return new JsonObject { ["@context"] = "https://schema.org", ["@graph"] = graph }.ToJsonString(Indented);
	}

	/// <summary>The item as a JSON object, its type then its properties, e.g. for another item's property.</summary>
	public JsonObject ToNode()
	{
		var node = new JsonObject { ["@type"] = Type };
		foreach (var (name, value) in Properties)
		{
			node[name] = value?.DeepClone();
		}

		return node;
	}

	private static readonly JsonSerializerOptions Indented = new() { WriteIndented = true, IndentCharacter = '\t', IndentSize = 1, NewLine = "\n" };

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
