using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Umbraco.Cms.Core.PublishedCache;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services.Navigation;

namespace Yoyo.Elevator.Errors;

/// <summary>
/// While a request that failed is handled again (see <see cref="ErrorPages"/>), shows the requested site's Error page
/// (see <see cref="IErrorSettings"/>), with a 500 status. Without one, it fails again, so the static page is shown
/// instead.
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

		var page = request.GetErrorSettings(contentCache, navigation)?.ErrorPage
			?? throw new InvalidOperationException("The site has no Error page in its settings, so the static one is shown.");

		request.SetPublishedContent(page);
		request.SetResponseStatus(StatusCodes.Status500InternalServerError);
		return Task.FromResult(true);
	}
}
