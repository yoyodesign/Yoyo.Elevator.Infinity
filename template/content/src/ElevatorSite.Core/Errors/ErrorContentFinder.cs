using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Umbraco.Cms.Core.PublishedCache;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services.Navigation;

namespace ElevatorSite.Core.Errors;

/// <summary>
/// While a request that failed is handled again (see <see cref="ErrorPages"/>), shows the Error page from the Settings
/// of the requested site, with a 500 status. Without an Error page, it fails again, so the static one is shown instead.
/// </summary>
public sealed class ErrorContentFinder(
	IHttpContextAccessor httpContextAccessor,
	IPublishedContentCache contentCache,
	IDocumentNavigationQueryService navigation) : IContentFinder
{
	public Task<bool> TryFindContent(IPublishedRequestBuilder request)
	{
		if (httpContextAccessor.HttpContext?.Features.Get<IExceptionHandlerFeature>() is null)
		{
			return Task.FromResult(false);
		}

		var page = request.GetSettings(contentCache, navigation)?.ErrorPage
			?? throw new InvalidOperationException("The site has no Error page in its Settings, so the static one is shown.");

		request.SetPublishedContent(page);
		request.SetResponseStatus(StatusCodes.Status500InternalServerError);
		return Task.FromResult(true);
	}
}
