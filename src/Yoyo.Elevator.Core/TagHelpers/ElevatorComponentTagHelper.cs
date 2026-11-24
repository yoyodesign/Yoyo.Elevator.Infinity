using System.Text.Encodings.Web;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Umbraco.Cms.Core.Models.Blocks;
using Umbraco.Cms.Core.Models.PublishedContent;
using Yoyo.Elevator.Extensions;

namespace Yoyo.Elevator.TagHelpers;

/// <summary>
/// Wraps a component's markup in a <c>&lt;section&gt;</c> that every component has: an id from its key, and classes
/// from its element type alias, e.g. <c>component component-page-heading</c> for <c>pageHeadingComponent</c>. A
/// component's anchor, from its settings, comes first as <c>&lt;a class="anchor" id="contact"&gt;&lt;/a&gt;</c>.
/// Any other attributes (class, data-*) are passed through, and a class is added after Elevator's.
/// </summary>
/// <remarks>
/// The anchor is read from the settings property with the alias <see cref="AnchorAlias"/>, so the settings element
/// type needs a property with that alias. Settings are optional on a block, and so is the anchor.
/// </remarks>
/// <example>
/// <code>&lt;elevator-component value="@Model"&gt;…&lt;/elevator-component&gt;</code>
/// </example>
public sealed partial class ElevatorComponentTagHelper : TagHelper
{
	/// <summary>The alias of the settings property that holds a component's anchor.</summary>
	public const string AnchorAlias = "anchor";

	/// <summary>The block to render, from a block list or block grid: the model of a component's view.</summary>
	public IBlockReference<IPublishedElement, IPublishedElement>? Value { get; set; }

	public override void Process(TagHelperContext context, TagHelperOutput output)
	{
		if (Value is null)
		{
			output.SuppressOutput();
			return;
		}

		output.TagName = "section";
		output.TagMode = TagMode.StartTagAndEndTag;

		if (!output.Attributes.ContainsName("id"))
		{
			output.Attributes.SetAttribute("id", $"component-{Value.Content.Key:N}");
		}

		var classes = $"component component-{KebabCase(Value.Content.ContentType.Alias)}";
		var existing = output.Attributes["class"]?.Value?.ToString();
		output.Attributes.SetAttribute("class", existing.IsEmpty() ? classes : $"{classes} {existing}");

		if (Value.Settings?.GetProperty(AnchorAlias)?.GetValue() is string anchor && anchor.IsNotEmpty())
		{
			output.PreContent.SetHtmlContent($"<a class=\"anchor\" id=\"{HtmlEncoder.Default.Encode(anchor.Trim())}\"></a>");
		}
	}

	/// <summary>"pageHeadingComponent" becomes "page-heading": the Component suffix goes, and the words are split.</summary>
	private static string KebabCase(string alias) =>
		WordStart().Replace(alias.EndsWith("Component", StringComparison.Ordinal) ? alias[..^"Component".Length] : alias, "-$1").ToLowerInvariant();

	[GeneratedRegex("(?<!^)([A-Z])")]
	private static partial Regex WordStart();
}
