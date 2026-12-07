using Microsoft.AspNetCore.Razor.TagHelpers;
using Umbraco.Cms.Core.Models.PublishedContent;
using Yoyo.Elevator.PropertyEditors;
using Yoyo.Elevator.Schema;
using Yoyo.Elevator.Seo;

namespace Yoyo.Elevator.TagHelpers;

/// <summary>
/// Renders a page's schema.org items for search engines, as one JSON-LD graph in a
/// <c>&lt;script type="application/ld+json"&gt;</c>, so they can refer to each other by <c>@id</c> (see
/// <see cref="SchemaIds"/>). The items are those of every <see cref="ISchemaProvider"/>, such as its breadcrumbs, then
/// the items editors added in the page's Elevator Schema properties, then the items the page's views added to the
/// <see cref="SchemaCollector"/>. An editor's item is merged with the first provider item of its kind (see
/// <see cref="SchemaItem.IsKindOf"/>), so its type and values replace the provider's, e.g. an <c>AboutPage</c> for the
/// <c>WebPage</c>, and anything it leaves blank keeps the provider's (see <see cref="SchemaItem.Merge"/>). A view's item
/// merges the same way, under an editor's. A provider's fallback item is only rendered merged with another (see
/// <see cref="SchemaItem.AsFallback"/>). An editor can't remove a provider's value; remove the provider instead. Renders
/// nothing when there are no items, or when the page is hidden from search engines (see
/// <see cref="SeoExtensions.IsHiddenFromSearch"/>), which ignore it there.
/// </summary>
/// <example>
/// <code>&lt;elevator-schema value="@Model" /&gt;</code>
/// </example>
public sealed class ElevatorSchemaTagHelper(IEnumerable<ISchemaProvider> providers, SchemaCollector collector) : TagHelper
{
	/// <summary>The page to render the schema of, usually the layout's model.</summary>
	public IPublishedContent? Value { get; set; }

	public override void Process(TagHelperContext context, TagHelperOutput output)
	{
		output.TagName = null;

		var items = Value is null || Value.IsHiddenFromSearch() ? [] : ItemsOf(Value).ToList();
		if (items.Count == 0)
		{
			output.SuppressOutput();
			return;
		}

		output.Content.SetHtmlContent($"<script type=\"application/ld+json\">{SchemaItem.ToJsonLd(items)}</script>");
	}

	private IEnumerable<SchemaItem> ItemsOf(IPublishedContent content)
	{
		// Any property with the Elevator Schema editor, whatever its alias, so it can be on any type or composition.
		var added = content.Properties
			.Where(property => property.PropertyType.EditorAlias == SchemaPropertyEditor.EditorAlias)
			.SelectMany(property => property.GetValue() as IEnumerable<SchemaItem> ?? [])
			.ToList();
		var rendered = collector.Items.ToList();

		// Each provider's item takes the type and values of a view's item of its kind, then of an editor's.
		foreach (var provided in providers.SelectMany(provider => provider.GetSchema(content)))
		{
			var item = provided;
			if (Take(rendered, provided) is { } fromView)
			{
				item = fromView.Merge(item);
			}
			if (Take(added, provided) is { } fromEditor)
			{
				item = fromEditor.Merge(item);
			}

			if (!ReferenceEquals(item, provided) || !provided.IsFallback)
			{
				yield return item;
			}
		}

		// An item without values, such as a second page type, says nothing without a provider's item to merge with.
		foreach (var item in added.Concat(rendered).Where(item => item.Properties.Count > 0))
		{
			yield return item;
		}
	}

	/// <summary>Removes and returns the first of the items of the provider's item's kind, if there is one.</summary>
	private static SchemaItem? Take(List<SchemaItem> items, SchemaItem provided)
	{
		var match = items.Find(item => item.IsKindOf(provided));
		if (match is not null)
		{
			items.Remove(match);
		}

		return match;
	}
}
