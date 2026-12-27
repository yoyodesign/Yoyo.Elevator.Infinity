using System.Text.Json.Nodes;

namespace Yoyo.Elevator.Schema;

/// <summary>
/// The <c>@id</c>s of the providers' items, so items can refer to each other rather than repeat themselves, e.g. an
/// <c>Article</c>'s <c>publisher</c> is <c>{"@id":"https://example.com/#organization"}</c>. Each is a URL with a fragment
/// naming the item: the home page's for the site's items, the page's own for its items.
/// </summary>
public static class SchemaIds
{
	/// <summary>The site's <c>Organization</c>, from the home page's absolute URL.</summary>
	public static string Organization(string homeUrl) => $"{homeUrl}#organization";

	/// <summary>The site's <c>WebSite</c>, from the home page's absolute URL.</summary>
	public static string WebSite(string homeUrl) => $"{homeUrl}#website";

	/// <summary>A page's <c>WebPage</c>, from its absolute URL.</summary>
	public static string WebPage(string url) => $"{url}#webpage";

	/// <summary>A page's <c>Article</c>, from its absolute URL.</summary>
	public static string Article(string url) => $"{url}#article";

	/// <summary>A page's <c>BreadcrumbList</c>, from its absolute URL.</summary>
	public static string Breadcrumbs(string url) => $"{url}#breadcrumbs";

	/// <summary>A reference to the item with the <c>@id</c>, as a property's value.</summary>
	public static JsonObject Reference(string id) => new() { ["@id"] = id };

	/// <summary>A reference to the site's <c>Organization</c>, or null when the page has no home page with a URL.</summary>
	internal static JsonObject? OrganizationReference(string? homeUrl) => homeUrl is null ? null : Reference(Organization(homeUrl));
}
