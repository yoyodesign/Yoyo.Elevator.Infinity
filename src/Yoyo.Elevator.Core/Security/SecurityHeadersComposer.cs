using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Web.Common.ApplicationBuilder;

namespace Yoyo.Elevator.Security;

/// <summary>
/// Adds security headers to every response: <c>X-Frame-Options: SAMEORIGIN</c> (the backoffice preview frames the
/// site), <c>X-Content-Type-Options: nosniff</c>, <c>Referrer-Policy: strict-origin-when-cross-origin</c>, and
/// <c>Strict-Transport-Security</c> for a year outside Development, and leaves out Kestrel's <c>Server</c> header. No Content Security Policy: that's managed
/// separately. To change the headers, compose after this, e.g. <c>[ComposeAfter(typeof(SecurityHeadersComposer))]</c>,
/// and call <c>builder.Services.AddSecurityHeaderPolicies(...)</c> with a default policy of your own; the last one wins.
/// </summary>
public sealed class SecurityHeadersComposer : IComposer
{
	public void Compose(IUmbracoBuilder builder)
	{
		builder.Services.AddSecurityHeaderPolicies((policies, services) => policies.SetDefaultPolicy(headers =>
		{
			headers
				.AddFrameOptionsSameOrigin()
				.AddContentTypeOptionsNoSniff()
				.AddReferrerPolicyStrictOriginWhenCrossOrigin();

			if (!services.GetRequiredService<IHostEnvironment>().IsDevelopment())
			{
				headers.AddStrictTransportSecurityMaxAge(60 * 60 * 24 * 365);
			}
		}));
		// Don't say what the site runs on. IIS and Azure add their own Server header; remove it in web.config there.
		builder.Services.Configure<KestrelServerOptions>(options => options.AddServerHeader = false);
		builder.Services.Configure<UmbracoPipelineOptions>(options => options.AddFilter(new UmbracoPipelineFilter("Elevator.SecurityHeaders")
		{
			PrePipeline = app => app.UseSecurityHeaders(),
		}));
	}
}
