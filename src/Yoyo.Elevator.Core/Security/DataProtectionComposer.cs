using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Community.DataProtection.Composing;

namespace Yoyo.Elevator.Security;

/// <summary>
/// Keeps ASP.NET Core's data protection keys in Umbraco's database, with Umbraco.Community.DataProtection, so sign-ins,
/// anti-forgery tokens and Umbraco Forms' tokens survive restarts and work across deployment slots and servers.
/// </summary>
public sealed class DataProtectionComposer : IComposer
{
	public void Compose(IUmbracoBuilder builder) => builder.AddUmbracoDataProtection();
}
