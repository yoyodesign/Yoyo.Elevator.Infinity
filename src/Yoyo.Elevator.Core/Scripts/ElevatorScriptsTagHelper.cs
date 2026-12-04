using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Umbraco.Cms.Core.Security;
using Umbraco.Cms.Core.Web;
using Yoyo.Elevator.Extensions;

namespace Yoyo.Elevator.Scripts;

/// <summary>
/// Adds the current page's scripts for a <see cref="Position"/> (see <see cref="PageScripts"/>), exactly as they are,
/// each between comments with its name. Their <c>&lt;script&gt;</c> tags get the request's Content Security Policy nonce
/// (see <see cref="ICspNonceService"/>), unless they have one. Renders nothing when there are none.
/// </summary>
/// <example>
/// <code>&lt;elevator-scripts position="HeadStart" /&gt;</code>
/// </example>
[HtmlTargetElement("elevator-scripts", TagStructure = TagStructure.WithoutEndTag)]
public sealed partial class ElevatorScriptsTagHelper(
	PageScripts pageScripts,
	IUmbracoContextAccessor umbracoContextAccessor,
	ICspNonceService cspNonceService) : TagHelper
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

		var scripts = pageScripts.Get(page, Position).ToList();
		var nonce = scripts.Count > 0 ? cspNonceService.GetNonce() : null;
		foreach (var script in scripts)
		{
			var code = nonce.IsNotEmpty() ? ScriptTagWithoutNonce().Replace(script.ScriptCode!, $"$0 nonce=\"{nonce}\"") : script.ScriptCode;

			// "--" would end the comment early.
			var name = script.ScriptName?.Replace("--", "");
			if (name.IsNotEmpty())
			{
				output.Content.AppendHtml($"<!-- {name} -->\n{code}\n<!-- /{name} -->\n");
				continue;
			}

			output.Content.AppendHtml($"{code}\n");
		}
	}

	/// <summary>The start of a <c>&lt;script&gt;</c> tag that has no nonce attribute.</summary>
	[GeneratedRegex(@"<script\b(?![^>]*\snonce\s*=)", RegexOptions.IgnoreCase)]
	private static partial Regex ScriptTagWithoutNonce();
}
