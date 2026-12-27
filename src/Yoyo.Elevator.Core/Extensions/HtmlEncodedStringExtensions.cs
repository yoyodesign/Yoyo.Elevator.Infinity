using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Text.RegularExpressions;
using Umbraco.Cms.Core.Strings;
using Umbraco.Extensions;

namespace Yoyo.Elevator.Extensions;

public static partial class HtmlEncodedStringExtensions
{
	/// <summary>
	/// True when there's no HTML, or it has no image, video, audio or iframe, and no text once the tags are stripped and
	/// entities like <c>&amp;nbsp;</c> decoded, so rich text of <c>&lt;p&gt;&lt;/p&gt;</c> or
	/// <c>&lt;p&gt;&amp;nbsp;&lt;/p&gt;</c> is empty.
	/// </summary>
	public static bool IsEmpty([NotNullWhen(false)] this IHtmlEncodedString? html)
	{
		var markup = html?.ToHtmlString() ?? string.Empty;
		return !MediaTag().IsMatch(markup) && WebUtility.HtmlDecode(markup.StripHtml()).IsEmpty();
	}

	/// <summary>True when there's HTML with some text in it, or an image, video, audio or iframe.</summary>
	public static bool IsNotEmpty([NotNullWhen(true)] this IHtmlEncodedString? html) => !html.IsEmpty();

	/// <summary>The start of a tag that shows something without any text.</summary>
	[GeneratedRegex(@"<(img|video|audio|iframe)[\s/>]", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
	private static partial Regex MediaTag();
}
