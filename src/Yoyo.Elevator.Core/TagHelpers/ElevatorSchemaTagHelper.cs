using System.Text;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Umbraco.Cms.Core.Models.PublishedContent;
using Yoyo.Elevator.Schema;
using Yoyo.Elevator.Seo;

namespace Yoyo.Elevator.TagHelpers;

/// <summary>
/// Renders a page's schema.org items as JSON-LD for search engines, one <c>&lt;script type="application/ld+json"&gt;</c>
/// per item of every <see cref="ISchemaProvider"/>, such as its breadcrumbs. Renders nothing when there are no items, or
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
		foreach (var item in Value is null || Value.IsHiddenFromSearch() ? [] : providers.SelectMany(provider => provider.GetSchema(Value)))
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
}
