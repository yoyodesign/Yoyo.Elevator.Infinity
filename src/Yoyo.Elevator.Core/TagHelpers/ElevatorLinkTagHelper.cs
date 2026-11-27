using Microsoft.AspNetCore.Razor.TagHelpers;
using Umbraco.Cms.Core.Models;
using Yoyo.Elevator.Extensions;

namespace Yoyo.Elevator.TagHelpers;

/// <summary>
/// Renders an Umbraco <see cref="Link"/>, from a Multi URL Picker, as an <c>&lt;a&gt;</c> with its URL and target,
/// e.g. <c>&lt;a href="/contact" target="_blank" rel="noopener noreferrer"&gt;Contact&lt;/a&gt;</c>. Its name is the
/// text unless the tag has content of its own. A link that opens in a new tab gets <c>rel="noopener noreferrer"</c>.
/// Any other attributes (class, id, data-*, a <c>rel</c> of your own) are passed through. Renders nothing when there's
/// no link, or it has no URL, such as a page that has since been unpublished.
/// </summary>
/// <example>
/// <code>&lt;elevator-link value="@link" class="button" /&gt;</code>
/// </example>
public sealed class ElevatorLinkTagHelper : TagHelper
{
	/// <summary>The link to render, usually one of a Multi URL Picker's links.</summary>
	public Link? Value { get; set; }

	public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
	{
		if (Value is null || Value.Url.IsEmpty())
		{
			output.SuppressOutput();
			return;
		}

		output.TagName = "a";
		output.TagMode = TagMode.StartTagAndEndTag;
		output.Attributes.SetAttribute("href", Value.Url);

		if (Value.Target.IsNotEmpty())
		{
			output.Attributes.SetAttribute("target", Value.Target);

			if (Value.Target == "_blank" && !output.Attributes.ContainsName("rel"))
			{
				output.Attributes.SetAttribute("rel", "noopener noreferrer");
			}
		}

		if ((await output.GetChildContentAsync()).IsEmptyOrWhiteSpace)
		{
			output.Content.SetContent(Value.Name);
		}
	}
}
