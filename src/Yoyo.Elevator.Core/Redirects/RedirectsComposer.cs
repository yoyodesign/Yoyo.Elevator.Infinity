using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Web.Common.ApplicationBuilder;
using Umbraco.Extensions;

namespace Yoyo.Elevator.Redirects;

/// <summary>
/// The site's redirects (see <see cref="IRedirectService"/>), for URLs that aren't pages or files. Umbraco runs it
/// automatically. Page URLs (without a file extension) are redirected by <see cref="RedirectContentFinder"/>, after
/// Umbraco's content finders; other URLs, such as <c>/old-page.html</c>, which Umbraco doesn't route, are redirected
/// when nothing answered them but a 404. A path without a trailing slash is first redirected to the one with it (see
/// <see cref="Seo.TrailingSlashComposer"/>), so takes two redirects.
/// </summary>
public sealed class RedirectsComposer : IComposer
{
	public void Compose(IUmbracoBuilder builder)
	{
		builder.Services.AddSingleton<IRedirectService, RedirectService>();
		builder.Services.AddSingleton<RedirectCsv>();
		builder.Services.TryAddSingleton(TimeProvider.System);
		builder.ContentFinders().Append<RedirectContentFinder>();
		builder.Services.Configure<UmbracoPipelineOptions>(options => options.AddFilter(new UmbracoPipelineFilter("Elevator.Redirects")
		{
			PrePipeline = app => app.Use(RedirectNotFound),
		}));
	}

	/// <summary>Redirects a request that ended in a 404 with nothing written yet, e.g. for a file that doesn't exist.</summary>
	private static async Task RedirectNotFound(HttpContext context, RequestDelegate next)
	{
		await next(context);

		if (context.Response is { StatusCode: StatusCodes.Status404NotFound, HasStarted: false }
			&& context.RequestServices.GetRequiredService<IRedirectService>().Find(context.Request.Path, context.Request.QueryString.Value) is var (url, permanent))
		{
			context.Response.Redirect(url, permanent);
		}
	}
}
