using System.Text.Json.Nodes;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Routing;
using Umbraco.Extensions;
using Yoyo.Elevator.Seo;

namespace Yoyo.Elevator.Schema;

/// <summary>
/// Makes an <see cref="IArticlePage"/>'s <c>Article</c>: its title as the headline, its URL, its date and when it was
/// last updated, its Sharing image or else its Listing image (images only, not SVGs), and its authors. Makes nothing for
/// other pages.
/// </summary>
public sealed class ArticleSchemaProvider(IPublishedUrlProvider urlProvider) : ISchemaProvider
{
	public IEnumerable<SchemaItem> GetSchema(IPublishedContent content)
	{
		if (content is not IArticlePage article)
		{
			return [];
		}

		var image = (content as ISeoPage)?.SharingImage ?? (content as IListingPage)?.ListingImage;
		var imageUrl = image?.Content is { ContentType.Alias: Constants.Conventions.MediaTypes.Image } media
			? urlProvider.GetMediaUrl(media, UrlMode.Absolute)
			: null;

		return Create(
			article.Title,
			urlProvider.GetUrl(content, UrlMode.Absolute),
			article.Date,
			content.UpdateDate,
			imageUrl,
			article.Authors?.Select(author => author.Name)) is { } item ? [item] : [];
	}

	/// <summary>
	/// The article, with its dates as ISO 8601 in UTC (Umbraco keeps its own dates in UTC, and a date picker's has no time
	/// zone) and each author as a <c>Person</c>.
	/// </summary>
	internal static SchemaItem? Create(string headline, string url, DateTime published, DateTime modified, string? image, IEnumerable<string>? authors) =>
		SchemaItem.Create("Article", new JsonObject
		{
			["headline"] = headline,
			["url"] = url,
			["datePublished"] = Date(published),
			["dateModified"] = Date(modified),
			["image"] = image,
			["author"] = new JsonArray(
			[
				.. (authors ?? []).Select(name => new JsonObject { ["@type"] = "Person", ["name"] = name }),
			]),
		});

	/// <summary>An unset date (as an Article Page's Date is before it's chosen) is left out.</summary>
	private static string? Date(DateTime date) =>
		date == default ? null : (date.Kind == DateTimeKind.Local ? date.ToUniversalTime() : date).ToString("yyyy-MM-dd'T'HH:mm:ss'Z'");
}
