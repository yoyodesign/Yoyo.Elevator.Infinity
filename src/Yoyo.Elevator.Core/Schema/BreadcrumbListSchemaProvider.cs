using System.Text.Json.Nodes;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services.Navigation;
using Umbraco.Extensions;
using Yoyo.Elevator.Extensions;
using Yoyo.Elevator.Sites;

namespace Yoyo.Elevator.Schema;

/// <summary>
/// Makes a page's <c>BreadcrumbList</c>: its home page, then each page down to the page itself, with its name and absolute
/// URL, so search engines can show where it is in the site. Pages without a URL are left out. Makes nothing for a home page,
/// whose trail would be itself alone, or for a page whose home page has no URL.
/// </summary>
public sealed class BreadcrumbListSchemaProvider(
	IDocumentNavigationQueryService navigationQueryService,
	IPublishedContentStatusFilteringService publishedStatusFilteringService,
	IPublishedUrlProvider urlProvider,
	IVariationContextAccessor variationContextAccessor,
	SiteResolver sites) : ISchemaProvider
{
	public IEnumerable<SchemaItem> GetSchema(IPublishedContent content)
	{
		if (sites.Home(content) is not { } home || urlProvider.GetAbsoluteUrl(home) is null || urlProvider.GetAbsoluteUrl(content) is null)
		{
			return [];
		}

		// Nearest first, up to the home page, which isn't always above the page, so reversed to start there.
		var trail = content
			.AncestorsOrSelf(navigationQueryService, publishedStatusFilteringService)
			.TakeWhile(page => page.Key != home.Key)
			.Append(home)
			.Reverse()
			.Select(page => (Name: page.Name(variationContextAccessor), Url: urlProvider.GetAbsoluteUrl(page)))
			.Where(page => page.Url is not null)
			.Select(page => (page.Name, page.Url!));

		return Create(trail) is { } item ? [item] : [];
	}

	/// <summary>The trail of (name, URL) pages, root first, as a <c>BreadcrumbList</c>, or null for fewer than two pages.</summary>
	internal static SchemaItem? Create(IEnumerable<(string Name, string Url)> trail)
	{
		var items = new JsonArray();
		var pageUrl = "";
		foreach (var (name, url) in trail)
		{
			items.Add(new JsonObject
			{
				["@type"] = "ListItem",
				["position"] = items.Count + 1,
				["name"] = name,
				["item"] = url,
			});
			pageUrl = url;
		}

		return items.Count < 2
			? null
			: SchemaItem.Create("BreadcrumbList", new JsonObject { ["@id"] = SchemaIds.Breadcrumbs(pageUrl), ["itemListElement"] = items });
	}
}
