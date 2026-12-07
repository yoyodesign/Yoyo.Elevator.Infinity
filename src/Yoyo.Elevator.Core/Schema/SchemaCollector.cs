using System.Text.Json.Nodes;
using Yoyo.Elevator.Extensions;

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

	/// <summary>Adds the item, if there is one and it isn't the same as one already added, e.g. a video shown twice.</summary>
	public void Add(SchemaItem? item)
	{
		if (item is not null && !items.Any(added => added.Type == item.Type && JsonNode.DeepEquals(added.Properties, item.Properties)))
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

	/// <summary>
	/// Adds a <c>VideoObject</c> for a video the page plays: its file's absolute URL (<paramref name="contentUrl"/>) for an
	/// uploaded video, or its player's (<paramref name="embedUrl"/>) for an online one, with the date as ISO 8601 in UTC.
	/// Search engines need its name, a thumbnail and the date, so it's left out without a thumbnail.
	/// </summary>
	public void AddVideo(string name, string? thumbnailUrl, DateTime uploadDate, string? contentUrl = null, string? embedUrl = null, string? description = null)
	{
		if (string.IsNullOrWhiteSpace(thumbnailUrl))
		{
			return;
		}

		Add(SchemaItem.Create("VideoObject", new JsonObject
		{
			["name"] = name,
			["description"] = description,
			["thumbnailUrl"] = thumbnailUrl,
			["uploadDate"] = uploadDate.ToIsoUtc(),
			["contentUrl"] = contentUrl,
			["embedUrl"] = embedUrl,
		}));
	}

	/// <summary>
	/// Adds an <c>ImageObject</c> for an image the page shows with a credit, its file's absolute URL with the credit as its
	/// <c>creditText</c>, so search engines can show who it's by. Nothing is added without a credit.
	/// </summary>
	public void AddImage(string? contentUrl, string? credit)
	{
		if (string.IsNullOrWhiteSpace(contentUrl) || string.IsNullOrWhiteSpace(credit))
		{
			return;
		}

		Add(SchemaItem.Create("ImageObject", new JsonObject { ["contentUrl"] = contentUrl, ["creditText"] = credit }));
	}

	/// <summary>
	/// Adds the questions and their answers (which can be HTML) to the page's <c>FAQPage</c>, as its <c>mainEntity</c>,
	/// e.g. an accordion's items. It merges with the page's <c>WebPage</c>, so the page becomes an <c>FAQPage</c>, and a
	/// page's later questions, such as a second accordion's, join its first. Those without both are left out.
	/// </summary>
	public void AddQuestions(IEnumerable<(string? Question, string? Answer)> questions)
	{
		var faqs = items.Find(item => item.Type == "FAQPage");
		var mainEntity = new JsonArray([.. faqs?.Properties["mainEntity"]?.AsArray().Select(question => question?.DeepClone()) ?? []]);
		foreach (var (question, answer) in questions)
		{
			if (!string.IsNullOrWhiteSpace(question) && !string.IsNullOrWhiteSpace(answer))
			{
				mainEntity.Add(new JsonObject
				{
					["@type"] = "Question",
					["name"] = question,
					["acceptedAnswer"] = new JsonObject { ["@type"] = "Answer", ["text"] = answer },
				});
			}
		}

		if (SchemaItem.Create("FAQPage", new JsonObject { ["mainEntity"] = mainEntity }) is not { } page)
		{
			return;
		}

		if (faqs is null)
		{
			items.Add(page);
		}
		else
		{
			items[items.IndexOf(faqs)] = page;
		}
	}
}
