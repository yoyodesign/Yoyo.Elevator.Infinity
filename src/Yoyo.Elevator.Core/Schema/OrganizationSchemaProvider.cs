using System.Text.Json.Nodes;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Routing;
using Umbraco.Extensions;
using Yoyo.Elevator.Extensions;

namespace Yoyo.Elevator.Schema;

/// <summary>
/// Makes the site's <c>Organization</c>: its name and home page URL, and from its <see cref="IOrganizationSettings"/>, its
/// logo and its social media profiles as <c>sameAs</c>. It's rendered on the home page, and on other pages, such as an
/// About page, only when an editor adds an Organization there to merge with it (see <see cref="SchemaItem.AsFallback"/>).
/// Elsewhere, pages refer to it by its <c>@id</c>.
/// </summary>
public sealed class OrganizationSchemaProvider(IPublishedUrlProvider urlProvider) : ISchemaProvider
{
	public IEnumerable<SchemaItem> GetSchema(IPublishedContent content)
	{
		var root = content.Root();
		var settings = content.GetSettings<IOrganizationSettings>();
		var logo = settings?.Logo?.Content is { } media ? urlProvider.GetMediaUrl(media, UrlMode.Absolute) : null;

		if (Create(content.GetSiteName(), urlProvider.GetUrl(root, UrlMode.Absolute), logo, settings?.SocialLinks) is not { } item)
		{
			return [];
		}

		return [content.Key == root.Key ? item : item.AsFallback()];
	}

	/// <summary>The organisation, with only the social links that are absolute URLs.</summary>
	internal static SchemaItem? Create(string name, string url, string? logo, IEnumerable<Link>? socialLinks) =>
		SchemaItem.Create("Organization", new JsonObject
		{
			["@id"] = SchemaIds.Organization(url),
			["name"] = name,
			["url"] = url,
			["logo"] = logo,
			["sameAs"] = new JsonArray(
			[
				.. (socialLinks ?? [])
					.Select(link => link.Url)
					.Where(url => Uri.IsWellFormedUriString(url, UriKind.Absolute))
					.Select(url => JsonValue.Create(url)),
			]),
		});
}
