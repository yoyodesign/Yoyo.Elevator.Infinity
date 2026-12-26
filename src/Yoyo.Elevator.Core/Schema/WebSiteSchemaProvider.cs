using System.Text.Json.Nodes;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Routing;
using Umbraco.Extensions;
using Yoyo.Elevator.Extensions;
using Yoyo.Elevator.Sites;

namespace Yoyo.Elevator.Schema;

/// <summary>
/// Makes the home page's <c>WebSite</c>: the site's name and home page URL, so search engines can show the name in
/// results, published by the site's <c>Organization</c>. Makes nothing for other pages.
/// </summary>
public sealed class WebSiteSchemaProvider(IPublishedUrlProvider urlProvider, SiteResolver sites) : ISchemaProvider
{
	public IEnumerable<SchemaItem> GetSchema(IPublishedContent content)
	{
		if (content.Key != sites.Home(content)?.Key || urlProvider.GetAbsoluteUrl(content) is not { } homeUrl)
		{
			return [];
		}

		return Create(sites.SiteName(content), homeUrl) is { } item ? [item] : [];
	}

	/// <summary>The site, from its name and its home page's absolute URL.</summary>
	internal static SchemaItem? Create(string name, string homeUrl) =>
		SchemaItem.Create("WebSite", new JsonObject
		{
			["@id"] = SchemaIds.WebSite(homeUrl),
			["name"] = name,
			["url"] = homeUrl,
			["publisher"] = SchemaIds.Reference(SchemaIds.Organization(homeUrl)),
		});
}
