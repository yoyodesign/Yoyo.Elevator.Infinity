using System.Diagnostics.CodeAnalysis;
using System.Net;
using Umbraco.Cms.Core.Strings;
using Umbraco.Extensions;

namespace Yoyo.Elevator.Extensions;

public static class HtmlEncodedStringExtensions
{
	/// <summary>
	/// True when there's no HTML, or it has no text once the tags are stripped and entities like <c>&amp;nbsp;</c>
	/// decoded, so rich text of <c>&lt;p&gt;&lt;/p&gt;</c> or <c>&lt;p&gt;&amp;nbsp;&lt;/p&gt;</c> is empty.
	/// </summary>
	public static bool IsEmpty([NotNullWhen(false)] this IHtmlEncodedString? html) =>
		html is null || WebUtility.HtmlDecode((html.ToHtmlString() ?? string.Empty).StripHtml()).IsEmpty();

	/// <summary>True when there's HTML with some text in it.</summary>
	public static bool IsNotEmpty([NotNullWhen(true)] this IHtmlEncodedString? html) => !html.IsEmpty();
}
