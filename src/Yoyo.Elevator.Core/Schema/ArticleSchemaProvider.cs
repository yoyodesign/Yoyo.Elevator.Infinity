using System.Text.Json.Nodes;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Routing;
using Umbraco.Extensions;
using Yoyo.Elevator.Extensions;
using Yoyo.Elevator.Seo;
using Yoyo.Elevator.Sites;

namespace Yoyo.Elevator.Schema;

/// <summary>
/// Makes an <see cref="IArticlePage"/>'s <c>Article</c>: its title as the headline, its URL, its date and when it was
/// last updated, its Sharing image or else its Listing image (images only, not SVGs), and its authors, published by the
/// site's <c>Organization</c> (when its home page has a URL), as its page's main entity (see
/// <see cref="WebPageSchemaProvider"/>). Makes nothing for other pages, or for an article without a URL.
/// </summary>
public sealed class ArticleSchemaProvider(IPublishedUrlProvider urlProvider, SiteResolver sites) : ISchemaProvider
{
	public IEnumerable<SchemaItem> GetSchema(IPublishedContent content)
	{
		if (content is not IArticlePage article || urlProvider.GetAbsoluteUrl(content) is not { } url)
		{
			return [];
		}

		var image = (content as ISeoPage)?.SharingImage ?? (content as IListingPage)?.ListingImage;
		var imageUrl = image?.Content is { ContentType.Alias: Constants.Conventions.MediaTypes.Image } media
			? urlProvider.GetMediaUrl(media, UrlMode.Absolute)
			: null;

		return Create(
			article.Title,
			url,
			urlProvider.GetHomeUrl(sites, content),
			article.Date,
			content.UpdateDate,
			imageUrl,
			article.Authors?.Select(author => author.Name)) is { } item ? [item] : [];
	}

	/// <summary>The article, with its dates as ISO 8601 in UTC and each author as a <c>Person</c>.</summary>
	internal static SchemaItem? Create(string headline, string url, string? homeUrl, DateTime published, DateTime modified, string? image, IEnumerable<string>? authors) =>
		SchemaItem.Create("Article", new JsonObject
		{
			["@id"] = SchemaIds.Article(url),
			["headline"] = headline,
			["url"] = url,
			["datePublished"] = published.ToIsoUtc(),
			["dateModified"] = modified.ToIsoUtc(),
			["image"] = image,
			["publisher"] = SchemaIds.OrganizationReference(homeUrl),
			["mainEntityOfPage"] = SchemaIds.Reference(SchemaIds.WebPage(url)),
			["author"] = new JsonArray(
			[
				.. (authors ?? []).Select(name => new JsonObject { ["@type"] = "Person", ["name"] = name }),
			]),
		});
}
