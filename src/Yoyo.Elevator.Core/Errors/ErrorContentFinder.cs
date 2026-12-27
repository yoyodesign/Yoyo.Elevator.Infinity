using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Umbraco.Cms.Core.Routing;
using Yoyo.Elevator.Sites;

namespace Yoyo.Elevator.Errors;

/// <summary>
/// While a request that failed is handled again (see <see cref="ErrorPages"/>), shows the requested site's Error page
/// (see <see cref="IErrorSettings"/>), with a 500 status. Without one, it fails again, so the static page is shown
/// instead.
/// </summary>
public sealed class ErrorContentFinder(IHttpContextAccessor httpContextAccessor, SiteResolver sites) : IContentFinder
{
	public Task<bool> TryFindContent(IPublishedRequestBuilder request)
	{
		if (httpContextAccessor.HttpContext?.Features.Get<IExceptionHandlerFeature>() is null)
		{
			return Task.FromResult(false);
		}

		var page = request.GetErrorSettings(sites)?.ErrorPage
			?? throw new InvalidOperationException("The site has no Error page in its settings, so the static one is shown.");

		request.SetPublishedContent(page);
		request.SetResponseStatus(StatusCodes.Status500InternalServerError);
		return Task.FromResult(true);
	}
}
