using System.Globalization;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;
using Yoyo.Elevator.Errors;
using Yoyo.Elevator.Extensions;

namespace Yoyo.Elevator.Languages;

/// <summary>
/// A language picker's links: the page in each of its site's languages (the languages its home page is published in),
/// or that language's home page where the page isn't published in it. An error page links to each language's home page
/// instead: it's shown at the URL that failed. Empty when the site has only one language.
/// Each method can be overridden in a subclass, registered in a composer that composes after
/// <see cref="LanguagesComposer"/>: <c>builder.Services.AddSingleton&lt;LanguageLinks, SiteLanguageLinks&gt;();</c>
/// </summary>
public class LanguageLinks
{
	public IReadOnlyList<LanguageLink> For(IPublishedContent page)
	{
		var home = Root(page);
		var linked = page is IErrorPage ? home : page;
		var current = CultureInfo.CurrentCulture.Name;

		List<LanguageLink> links =
		[
			.. home.Cultures.Keys
				.Where(culture => culture.IsNotEmpty())
				.Select(culture => new LanguageLink(
					culture,
					Name(culture),
					Url(IsPublished(linked, culture) ? linked : home, culture),
					culture.InvariantEquals(current)))
				.Where(link => link.Url != "#"),
		];

		return links.Count > 1 ? links : [];
	}

	/// <summary>
	/// The language's name in itself, without its region, e.g. "Français" for fr-FR. Override it for a site with two
	/// regions of one language, such as en-GB and en-US.
	/// </summary>
	protected virtual string Name(string culture)
	{
		var info = CultureInfo.GetCultureInfo(culture);
		var name = (info.IsNeutralCulture || info.Parent.Equals(CultureInfo.InvariantCulture) ? info : info.Parent).NativeName;
		return info.TextInfo.ToUpper(name[0]) + name[1..];
	}

	/// <summary>The page's home page.</summary>
	protected virtual IPublishedContent Root(IPublishedContent page) => page.GetHomePage() ?? page.Root();

	/// <summary>Whether the page is in the language: published in it, or the same in every language.</summary>
	protected virtual bool IsPublished(IPublishedContent page, string culture) =>
		!page.ContentType.VariesByCulture() || page.Cultures.ContainsKey(culture);

	/// <summary>The page's URL in the language, or "#" when it has none there.</summary>
	protected virtual string Url(IPublishedContent page, string culture) => page.Url(culture);
}

/// <summary>
/// A page in one language: its culture, e.g. fr-FR, the language's name in itself, e.g. "Français", the URL, and whether
/// it's the request's language.
/// </summary>
public sealed record LanguageLink(string Culture, string Name, string Url, bool IsCurrent);
