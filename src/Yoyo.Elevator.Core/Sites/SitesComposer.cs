using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;

namespace Yoyo.Elevator.Sites;

/// <summary>
/// <see cref="SiteResolver"/>, which says which home page and settings a page belongs to. Umbraco runs it automatically. To
/// replace it, compose after this, with <c>[ComposeAfter(typeof(SitesComposer))]</c>, and register a subclass:
/// <c>builder.Services.AddSingleton&lt;SiteResolver, MySiteResolver&gt;()</c>.
/// </summary>
public sealed class SitesComposer : IComposer
{
	public void Compose(IUmbracoBuilder builder) => builder.Services.AddSingleton<SiteResolver>();
}
