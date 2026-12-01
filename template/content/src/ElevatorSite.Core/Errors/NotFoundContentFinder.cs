using Umbraco.Cms.Core.PublishedCache;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services.Navigation;

namespace ElevatorSite.Core.Errors;

/// <summary>
/// When nothing matches the requested URL, shows the Not found page from the Settings of the requested site, with a
/// 404 status. Without a Not found page, Umbraco shows its own.
/// </summary>
public sealed class NotFoundContentFinder(
	IPublishedContentCache contentCache,
	IDocumentNavigationQueryService navigation) : IContentLastChanceFinder
{
	public Task<bool> TryFindContent(IPublishedRequestBuilder request)
	{
		if (request.GetSettings(contentCache, navigation)?.NotFoundPage is not { } page)
		{
			return Task.FromResult(false);
		}

		request.SetPublishedContent(page);
		request.SetIs404();
		return Task.FromResult(true);
	}
}
