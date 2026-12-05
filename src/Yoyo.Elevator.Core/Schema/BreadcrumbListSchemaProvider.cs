using System.Text.Json.Nodes;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services.Navigation;
using Umbraco.Extensions;

namespace Yoyo.Elevator.Schema;

/// <summary>
/// Makes a page's <c>BreadcrumbList</c>: each page from the root (usually Home) down to the page itself, with its name and
/// absolute URL, so search engines can show where it is in the site. Makes nothing for a root page, whose trail would be
/// itself alone.
/// </summary>
public sealed class BreadcrumbListSchemaProvider(
	IDocumentNavigationQueryService navigationQueryService,
	IPublishedContentStatusFilteringService publishedStatusFilteringService,
	IPublishedUrlProvider urlProvider,
	IVariationContextAccessor variationContextAccessor) : ISchemaProvider
{
	public IEnumerable<SchemaItem> GetSchema(IPublishedContent content)
	{
		// Nearest first, so reversed to start at the root.
		var trail = content
			.AncestorsOrSelf(navigationQueryService, publishedStatusFilteringService)
			.Reverse()
			.Select(page => (page.Name(variationContextAccessor), urlProvider.GetUrl(page, UrlMode.Absolute)));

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
