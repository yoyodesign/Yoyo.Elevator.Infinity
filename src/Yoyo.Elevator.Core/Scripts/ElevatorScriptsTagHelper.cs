using Microsoft.AspNetCore.Razor.TagHelpers;
using Umbraco.Cms.Core.Web;
using Yoyo.Elevator.Extensions;

namespace Yoyo.Elevator.Scripts;

/// <summary>
/// Adds the current page's scripts for a <see cref="Position"/> (see <see cref="PageScripts"/>), exactly as they are,
/// each between comments with its name. Renders nothing when there are none.
/// </summary>
/// <example>
/// <code>&lt;elevator-scripts position="HeadStart" /&gt;</code>
/// </example>
[HtmlTargetElement("elevator-scripts", TagStructure = TagStructure.WithoutEndTag)]
public sealed class ElevatorScriptsTagHelper(PageScripts pageScripts, IUmbracoContextAccessor umbracoContextAccessor) : TagHelper
{
	public ScriptPosition Position { get; set; }

	public override void Process(TagHelperContext context, TagHelperOutput output)
	{
		output.TagName = null;

		var page = umbracoContextAccessor.TryGetUmbracoContext(out var umbracoContext) ? umbracoContext.PublishedRequest?.PublishedContent : null;
		if (page is null)
		{
			output.SuppressOutput();
			return;
		}

		foreach (var script in pageScripts.Get(page, Position))
		{
			// "--" would end the comment early.
			var name = script.ScriptName?.Replace("--", "");
			if (name.IsNotEmpty())
			{
				output.Content.AppendHtml($"<!-- {name} -->\n{script.ScriptCode}\n<!-- /{name} -->\n");
				continue;
			}

			output.Content.AppendHtml($"{script.ScriptCode}\n");
		}
	}
}
