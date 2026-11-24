using Microsoft.AspNetCore.Razor.TagHelpers;
using Yoyo.Elevator.Extensions;
using Yoyo.Elevator.PropertyEditors;

namespace Yoyo.Elevator.TagHelpers;

/// <summary>
/// Renders an <see cref="Icon"/> as an inline SVG that uses its sprite symbol, e.g.
/// <c>&lt;svg class="size-5" aria-hidden="true"&gt;&lt;use href="/assets/icons.svg#arrow-right"&gt;&lt;/use&gt;&lt;/svg&gt;</c>.
/// Icons are decorative (hidden from screen readers) unless a <see cref="Label"/> is given. Any other attributes
/// (class, id, data-*) are passed through. Renders nothing when there's no icon.
/// </summary>
/// <example>
/// <code>&lt;elevator-icon value="@Model.Icon" class="size-5" /&gt;</code>
/// </example>
public sealed class ElevatorIconTagHelper : TagHelper
{
	/// <summary>The icon to render, usually an Elevator Icon Picker property.</summary>
	public Icon? Value { get; set; }

	/// <summary>What the icon means, for screen readers. Leave out when the icon is decorative, e.g. next to text.</summary>
	public string? Label { get; set; }

	public override void Process(TagHelperContext context, TagHelperOutput output)
	{
		if (Value.IsEmpty())
		{
			output.SuppressOutput();
			return;
		}

		output.TagName = "svg";
		output.TagMode = TagMode.StartTagAndEndTag;

		if (Label.IsEmpty())
		{
			output.Attributes.SetAttribute("aria-hidden", "true");
		}
		else
		{
			output.Attributes.SetAttribute("role", "img");
			output.Attributes.SetAttribute("aria-label", Label);
		}

		output.Content.SetHtmlContent($"<use href=\"{System.Net.WebUtility.HtmlEncode(Value.Href)}\"></use>");
	}
}
