using System.Text.Json.Nodes;

namespace Yoyo.Elevator.Schema;

/// <summary>
/// Schema.org items for what a request's views render, such as the articles a list shows, so the items match the page.
/// Inject it into a view and add items as they're rendered; <c>&lt;elevator-schema&gt;</c> renders them with the
/// providers' items, as the layout renders after the page's views. One per request.
/// </summary>
public sealed class SchemaCollector
{
	private readonly List<SchemaItem> items = [];

	/// <summary>The items added, in order.</summary>
	public IReadOnlyList<SchemaItem> Items => items;

	/// <summary>Adds the item, if there is one.</summary>
	public void Add(SchemaItem? item)
	{
		if (item is not null)
		{
			items.Add(item);
		}
	}

	/// <summary>
	/// Adds an <c>ItemList</c> of the pages at the absolute URLs, in order, e.g. the articles a list shows. With a page of
	/// results, <paramref name="firstPosition"/> is the first's position in all of them.
	/// </summary>
	public void AddItemList(IEnumerable<string> urls, int firstPosition = 1) =>
		Add(SchemaItem.Create("ItemList", new JsonObject
		{
			["itemListElement"] = new JsonArray([.. urls.Select((url, index) => new JsonObject
			{
				["@type"] = "ListItem",
				["position"] = firstPosition + index,
				["url"] = url,
			})]),
		}));
}
