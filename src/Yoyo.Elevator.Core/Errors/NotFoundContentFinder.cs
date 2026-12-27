using Umbraco.Cms.Core.Routing;
using Yoyo.Elevator.Sites;

namespace Yoyo.Elevator.Errors;

/// <summary>
/// When nothing matches the requested URL, shows the requested site's Not found page (see <see cref="IErrorSettings"/>),
/// with a 404 status. Without one, Umbraco shows its own.
/// </summary>
public sealed class NotFoundContentFinder(SiteResolver sites) : IContentLastChanceFinder
{
	public Task<bool> TryFindContent(IPublishedRequestBuilder request)
	{
		if (request.GetErrorSettings(sites)?.NotFoundPage is not { } page)
		{
			return Task.FromResult(false);
		}

		request.SetPublishedContent(page);
		request.SetIs404();
		return Task.FromResult(true);
	}
}
