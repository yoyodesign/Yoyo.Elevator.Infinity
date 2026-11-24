using Microsoft.AspNetCore.Razor.TagHelpers;
using Yoyo.Elevator.Extensions;
using Yoyo.Elevator.PropertyEditors;

namespace Yoyo.Elevator.TagHelpers;

/// <summary>
/// Renders a <see cref="Heading"/> as its element, e.g. <c>&lt;h2 class="text-h2"&gt;Welcome&lt;/h2&gt;</c>.
/// Any other attributes (class, id, data-*) are passed through to the rendered element. The content of the tag is the
/// fallback: it's shown when the heading has no text, in the heading's element, or in <c>h1</c> when there's no
/// heading at all. Renders nothing when there's no text to show.
/// </summary>
/// <example>
/// <code>&lt;elevator-heading value="@Model.Heading" class="text-h2"&gt;@pageName&lt;/elevator-heading&gt;</code>
/// </example>
public sealed class ElevatorHeadingTagHelper : TagHelper
{
	/// <summary>The heading to render, usually an Elevator Heading property.</summary>
	public Heading? Value { get; set; }

	public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
	{
		var fallback = await output.GetChildContentAsync();
		if (Value.IsEmpty() && fallback.GetContent().IsEmpty())
		{
			output.SuppressOutput();
			return;
		}

		output.TagName = Value?.Element ?? HeadingConfiguration.FallbackElement;
		output.TagMode = TagMode.StartTagAndEndTag;

		if (Value.IsNotEmpty())
		{
			output.Content.SetContent(Value.Text);
		}
		else
		{
			output.Content.SetHtmlContent(fallback);
		}
	}
}
