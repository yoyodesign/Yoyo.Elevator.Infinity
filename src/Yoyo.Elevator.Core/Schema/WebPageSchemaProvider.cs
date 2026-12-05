using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Http;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Routing;
using Umbraco.Extensions;
using Yoyo.Elevator.Extensions;
using Yoyo.Elevator.Search;
using Yoyo.Elevator.Seo;

namespace Yoyo.Elevator.Schema;

/// <summary>
/// Makes every page's <c>WebPage</c>: its title, description and sharing image (images only, not SVGs), with the same
/// fallbacks as its metadata (see <see cref="PageMetadataBuilder"/>), its URL, language and when it was last updated,
/// part of the site's <c>WebSite</c>, published by its <c>Organization</c> and, below the home page, with its
/// <c>BreadcrumbList</c>. A Search Page's is a <c>SearchResultsPage</c> and an <see cref="ICollectionPage"/>'s a
/// <c>CollectionPage</c>.
/// </summary>
public sealed class WebPageSchemaProvider(
	PageMetadataBuilder metadataBuilder,
	IHttpContextAccessor httpContextAccessor,
	IPublishedUrlProvider urlProvider) : ISchemaProvider
{
	public IEnumerable<SchemaItem> GetSchema(IPublishedContent content)
	{
		if (httpContextAccessor.HttpContext?.Request is not { } request)
		{
			return [];
		}

		var metadata = metadataBuilder.Build(content, request);
		var image = metadata.SharingImage?.Content is { ContentType.Alias: Constants.Conventions.MediaTypes.Image } media
			? urlProvider.GetMediaUrl(media, UrlMode.Absolute)
			: null;
		var root = content.Root();

		return Create(
			content switch
			{
				ISearchPage => "SearchResultsPage",
				ICollectionPage => "CollectionPage",
				_ => "WebPage",
			},
			urlProvider.GetUrl(content, UrlMode.Absolute),
			urlProvider.GetUrl(root, UrlMode.Absolute),
			metadata.Title,
			metadata.Description,
			CultureInfo.CurrentCulture.Name,
			image,
			content.UpdateDate,
			hasBreadcrumbs: content.Key != root.Key) is { } item ? [item] : [];
	}

	/// <summary>The page, with when it was updated as ISO 8601 in UTC.</summary>
	internal static SchemaItem? Create(
		string type,
		string url,
		string homeUrl,
		string name,
		string? description,
		string language,
		string? image,
		DateTime modified,
		bool hasBreadcrumbs) =>
		SchemaItem.Create(type, new JsonObject
		{
			["@id"] = SchemaIds.WebPage(url),
			["url"] = url,
			["name"] = name,
			["description"] = description,
			["inLanguage"] = language,
			["primaryImageOfPage"] = image is null ? null : new JsonObject { ["@type"] = "ImageObject", ["url"] = image },
			["dateModified"] = modified.ToIsoUtc(),
			["isPartOf"] = SchemaIds.Reference(SchemaIds.WebSite(homeUrl)),
			["publisher"] = SchemaIds.Reference(SchemaIds.Organization(homeUrl)),
			["breadcrumb"] = hasBreadcrumbs ? SchemaIds.Reference(SchemaIds.Breadcrumbs(url)) : null,
		});
}
