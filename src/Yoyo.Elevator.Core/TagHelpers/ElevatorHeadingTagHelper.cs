using Microsoft.AspNetCore.Razor.TagHelpers;
using Yoyo.Elevator.PropertyEditors;

namespace Yoyo.Elevator.TagHelpers;

/// <summary>
/// Renders a <see cref="Heading"/> as its element, e.g. <c>&lt;h2 class="text-h2"&gt;Welcome&lt;/h2&gt;</c>.
/// Any other attributes (class, id, data-*) are passed through to the rendered element. Renders nothing
/// when there's no heading or it has no text.
/// </summary>
/// <example>
/// <code>&lt;elevator-heading value="@Model.Heading" class="text-h2" /&gt;</code>
/// </example>
[HtmlTargetElement("elevator-heading", TagStructure = TagStructure.NormalOrSelfClosing)]
public sealed class ElevatorHeadingTagHelper : TagHelper
{
	/// <summary>The heading to render, usually a Yoyo Heading property.</summary>
	public Heading? Value { get; set; }

	public override void Process(TagHelperContext context, TagHelperOutput output)
	{
		if (Value is null || string.IsNullOrWhiteSpace(Value.Text))
		{
			output.SuppressOutput();
			return;
		}

		output.TagName = Value.Element;
		output.TagMode = TagMode.StartTagAndEndTag;
		output.Content.SetContent(Value.Text);
	}
}
