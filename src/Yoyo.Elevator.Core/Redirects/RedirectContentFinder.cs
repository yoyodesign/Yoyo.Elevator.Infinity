using Microsoft.AspNetCore.Http;
using Umbraco.Cms.Core.Routing;

namespace Yoyo.Elevator.Redirects;

/// <summary>
/// Redirects a request for a page URL nothing else found (see <see cref="IRedirectService"/>). It runs after
/// Umbraco's content finders, so a page at the URL always wins.
/// </summary>
public sealed class RedirectContentFinder(IRedirectService redirects) : IContentFinder
{
	public Task<bool> TryFindContent(IPublishedRequestBuilder request)
	{
		if (redirects.Find(request.Uri.AbsolutePath, request.Uri.Query) is not var (url, permanent))
		{
			return Task.FromResult(false);
		}

		request.SetRedirect(url, permanent ? StatusCodes.Status301MovedPermanently : StatusCodes.Status302Found);
		return Task.FromResult(true);
	}
}
