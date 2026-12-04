using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Rewrite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.Configuration.Models;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Web.Common.ApplicationBuilder;
using Yoyo.Elevator.Security;

namespace Yoyo.Elevator.Seo;

/// <summary>
/// Redirects (301) a page's URL without its trailing slash to the one with it, e.g. /news to /news/, keeping the query
/// string, so each page has one URL. Only while Umbraco adds trailing slashes to the URLs it makes
/// (<c>Umbraco:CMS:RequestHandler:AddTrailingSlash</c>, on by default). Files (a last segment with a dot, e.g.
/// /sitemap.xml), /umbraco, /App_Plugins and /.well-known are left alone. To turn it off, put
/// <c>[Disable(typeof(TrailingSlashComposer))]</c> on one of the site's composers.
/// </summary>
// After the security headers, so a redirect has them too.
[ComposeAfter(typeof(SecurityHeadersComposer))]
public sealed class TrailingSlashComposer : IComposer
{
	/// <summary>The paths to redirect, without their leading slash, and where to: the same path with a slash.</summary>
	internal const string Pattern = @"(?i)^(?!(?:umbraco|app_plugins|\.well-known)(?:/|$))((?:[^/]+/)*[^/.]+)$";

	internal const string Replacement = "$1/";

	internal static RewriteOptions Rules() => new RewriteOptions().AddRedirect(Pattern, Replacement, statusCode: 301);

	public void Compose(IUmbracoBuilder builder) =>
		builder.Services.Configure<UmbracoPipelineOptions>(options => options.AddFilter(new UmbracoPipelineFilter("Elevator.TrailingSlash")
		{
			PrePipeline = app =>
			{
				if (app.ApplicationServices.GetRequiredService<IOptions<RequestHandlerSettings>>().Value.AddTrailingSlash)
				{
					app.UseRewriter(Rules());
				}
			},
		}));
}
