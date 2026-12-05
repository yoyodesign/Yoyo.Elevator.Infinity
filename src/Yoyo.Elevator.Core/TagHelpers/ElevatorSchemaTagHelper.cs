using System.Text;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Umbraco.Cms.Core.Models.PublishedContent;
using Yoyo.Elevator.PropertyEditors;
using Yoyo.Elevator.Schema;
using Yoyo.Elevator.Seo;

namespace Yoyo.Elevator.TagHelpers;

/// <summary>
/// Renders a page's schema.org items as JSON-LD for search engines, one <c>&lt;script type="application/ld+json"&gt;</c>
/// per item: those of every <see cref="ISchemaProvider"/>, such as its breadcrumbs, then the items editors added in the
/// page's Elevator Schema properties. An editor's item is merged with the first provider item of its type, so its values
/// replace the provider's and anything it leaves blank keeps the provider's (see <see cref="SchemaItem.Merge"/>). An
/// editor can't remove a provider's value; remove the provider instead. Renders nothing when there are no items, or
/// when the page is hidden from search engines (see <see cref="SeoExtensions.IsHiddenFromSearch"/>), which ignore it there.
/// </summary>
/// <example>
/// <code>&lt;elevator-schema value="@Model" /&gt;</code>
/// </example>
public sealed class ElevatorSchemaTagHelper(IEnumerable<ISchemaProvider> providers) : TagHelper
{
	/// <summary>The page to render the schema of, usually the layout's model.</summary>
	public IPublishedContent? Value { get; set; }

	public override void Process(TagHelperContext context, TagHelperOutput output)
	{
		output.TagName = null;

		var scripts = new StringBuilder();
		foreach (var item in Value is null || Value.IsHiddenFromSearch() ? [] : ItemsOf(Value))
		{
			scripts.Append("<script type=\"application/ld+json\">").Append(item.ToJsonLd()).Append("</script>");
		}

		if (scripts.Length == 0)
		{
			output.SuppressOutput();
			return;
		}

		output.Content.SetHtmlContent(scripts.ToString());
	}

	private IEnumerable<SchemaItem> ItemsOf(IPublishedContent content)
	{
		// Any property with the Elevator Schema editor, whatever its alias, so it can be on any type or composition.
		var added = content.Properties
			.Where(property => property.PropertyType.EditorAlias == SchemaPropertyEditor.EditorAlias)
			.SelectMany(property => property.GetValue() as IEnumerable<SchemaItem> ?? [])
			.ToList();

		// Each provider's item takes the values an editor's item of its type sets, then the editor's other items follow.
		foreach (var provided in providers.SelectMany(provider => provider.GetSchema(content)))
		{
			var match = added.Find(item => item.Type == provided.Type);
			if (match is null)
			{
				yield return provided;
				continue;
			}

			added.Remove(match);
			yield return match.Merge(provided);
		}

		foreach (var item in added)
		{
			yield return item;
		}
	}
}
