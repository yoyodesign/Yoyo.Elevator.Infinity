using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Core.Notifications;
using Umbraco.Cms.Core.Security;
using Umbraco.Extensions;

namespace Yoyo.Elevator.Security;

/// <summary>
/// Sets each site up for a Content Security Policy, which admins manage in the backoffice's CSP Management section
/// (Umbraco.Community.CSPManager). The front end's policy starts as <see cref="CspDefaultPolicy"/>, enforced; the
/// backoffice's is off. Umbraco's <see cref="ICspNonceService"/> returns CSP Manager's nonce, so Umbraco Forms' scripts
/// and editors' scripts (see <c>ElevatorScriptsTagHelper</c>) carry the nonce in the header.
/// </summary>
public sealed class CspComposer : IComposer
{
	public void Compose(IUmbracoBuilder builder)
	{
		builder.Services.AddUnique<ICspNonceService, CspManagerNonceService>();
		builder.AddNotificationAsyncHandler<UmbracoApplicationStartedNotification, CspDefaultPolicy>();
	}
}
