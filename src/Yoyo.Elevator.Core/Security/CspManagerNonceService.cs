using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.Security;
using Umbraco.Community.CSPManager.Services;
using CspManager = Umbraco.Community.CSPManager.Constants;

namespace Yoyo.Elevator.Security;

/// <summary>
/// Gives Umbraco, Umbraco Forms and Elevator CSP Manager's nonce for the request, for script tags, and has CSP Manager
/// add it to <c>script-src</c> in its <c>Content-Security-Policy</c> header, as its own tag helper does.
/// </summary>
internal sealed class CspManagerNonceService(IHttpContextAccessor httpContextAccessor) : ICspNonceService
{
	public string? GetNonce()
	{
		if (httpContextAccessor.HttpContext is not { } context)
		{
			return null;
		}

		context.Items[CspManager.TagHelper.CspManagerScriptNonceSet] = true;
		return context.RequestServices.GetRequiredService<ICspService>().GetOrCreateCspNonce(context);
	}
}
