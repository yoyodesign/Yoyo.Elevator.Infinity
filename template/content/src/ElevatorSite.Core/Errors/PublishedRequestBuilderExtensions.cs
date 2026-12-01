using ElevatorSite.Core.Models;
using Umbraco.Cms.Core.PublishedCache;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services.Navigation;

namespace ElevatorSite.Core.Errors;

internal static class PublishedRequestBuilderExtensions
{
	/// <summary>
	/// The Settings of the requested site: the one with the request's domain, or the first home page without one, such as
	/// on localhost.
	/// </summary>
	public static Settings? GetSettings(this IPublishedRequestBuilder request, IPublishedContentCache contentCache, IDocumentNavigationQueryService navigation)
	{
		var home = request.Domain is { } domain
			? contentCache.GetById(domain.ContentId)
			: navigation.TryGetRootKeys(out var keys)
				? keys.Select(key => contentCache.GetById(key)).OfType<HomePage>().FirstOrDefault()
				: null;

		return home?.GetSettings();
	}
}
