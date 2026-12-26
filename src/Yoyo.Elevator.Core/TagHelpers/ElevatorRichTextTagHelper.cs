using Microsoft.AspNetCore.Razor.TagHelpers;
using Umbraco.Cms.Core.Strings;
using Yoyo.Elevator.Extensions;

namespace Yoyo.Elevator.TagHelpers;

/// <summary>
/// Renders rich text as the editor wrote it, in a <c>&lt;div class="rich-text"&gt;</c> to style it by. Any other
/// attributes (id, data-*) are passed through, and a class is added after <c>rich-text</c>. Renders nothing when the
/// text is empty, including when it has tags but no text, image, video, audio or iframe.
/// </summary>
/// <example>
/// <code>&lt;elevator-rich-text value="@Model.Text" class="max-w-prose" /&gt;</code>
/// </example>
public sealed class ElevatorRichTextTagHelper : TagHelper
{
	/// <summary>The rich text to render, usually a Rich Text Editor property.</summary>
	public IHtmlEncodedString? Value { get; set; }

	public override void Process(TagHelperContext context, TagHelperOutput output)
	{
		if (Value.IsEmpty())
		{
			output.SuppressOutput();
			return;
		}

		output.TagName = "div";
		output.TagMode = TagMode.StartTagAndEndTag;

		var existing = output.Attributes["class"]?.Value?.ToString();
		output.Attributes.SetAttribute("class", existing.IsEmpty() ? "rich-text" : $"rich-text {existing}");

		output.Content.SetHtmlContent(Value.ToHtmlString());
	}
}
