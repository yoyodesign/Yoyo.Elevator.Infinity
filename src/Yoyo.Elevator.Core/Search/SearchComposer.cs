using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;

namespace Yoyo.Elevator.Search;

/// <summary>
/// Site search (<see cref="SiteSearch"/>), with the filters a site adds to <see cref="SearchOptions"/>. Umbraco runs it
/// automatically; a site needs Umbraco Search with a provider, and its Search Page model to take on
/// <see cref="ISearchPage"/>. To replace <see cref="SiteSearch"/>, compose after this and register a subclass:
/// <c>builder.Services.AddTransient&lt;SiteSearch, SiteSiteSearch&gt;()</c>.
/// </summary>
public sealed class SearchComposer : IComposer
{
	public void Compose(IUmbracoBuilder builder) => builder.Services.AddTransient<SiteSearch>();
}
