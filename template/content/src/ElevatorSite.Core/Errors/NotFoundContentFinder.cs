using ElevatorSite.Core.Models;
using Umbraco.Cms.Core.PublishedCache;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services.Navigation;

namespace ElevatorSite.Core.Errors;

/// <summary>
/// When nothing matches the requested URL, shows the Not found page from the Settings of the requested site, with a
/// 404 status. The site is the one with the request's domain, or the first home page without one, such as on
/// localhost. Without a Not found page, Umbraco shows its own.
/// </summary>
public sealed class NotFoundContentFinder(
	IPublishedContentCache contentCache,
	IDocumentNavigationQueryService navigation) : IContentLastChanceFinder
{
	public Task<bool> TryFindContent(IPublishedRequestBuilder request)
	{
		var home = request.Domain is { } domain
			? contentCache.GetById(domain.ContentId)
			: navigation.TryGetRootKeys(out var keys)
				? keys.Select(key => contentCache.GetById(key)).OfType<HomePage>().FirstOrDefault()
				: null;

		if (home?.GetSettings()?.NotFoundPage is not { } page)
		{
			return Task.FromResult(false);
		}

		request.SetPublishedContent(page);
		request.SetIs404();
		return Task.FromResult(true);
	}
}
