using System.Text.Json.Nodes;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Routing;
using Umbraco.Extensions;
using Yoyo.Elevator.Extensions;

namespace Yoyo.Elevator.Schema;

/// <summary>
/// Makes the home page's <c>Organization</c>: the site's name and home page URL, and from its
/// <see cref="IOrganizationSettings"/>, its logo and its social media profiles as <c>sameAs</c>. Makes nothing for other
/// pages.
/// </summary>
public sealed class OrganizationSchemaProvider(IPublishedUrlProvider urlProvider) : ISchemaProvider
{
	public IEnumerable<SchemaItem> GetSchema(IPublishedContent content)
	{
		if (content.Key != content.Root().Key)
		{
			return [];
		}

		var settings = content.GetSettings<IOrganizationSettings>();
		var logo = settings?.Logo?.Content is { } media ? urlProvider.GetMediaUrl(media, UrlMode.Absolute) : null;

		return Create(content.GetSiteName(), urlProvider.GetUrl(content, UrlMode.Absolute), logo, settings?.SocialLinks) is { } item ? [item] : [];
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
