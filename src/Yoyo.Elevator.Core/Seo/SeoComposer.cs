using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Web.Common.ApplicationBuilder;

namespace Yoyo.Elevator.Seo;

/// <summary>
/// Page metadata (the _Metadata partial), /sitemap.xml and /robots.txt, with their settings from Elevator:Seo. Umbraco
/// runs it automatically; a site only needs its models to take on the SEO interfaces. To replace a part, compose after
/// this, e.g. <c>[ComposeAfter(typeof(SeoComposer))]</c>, and register a subclass of it, such as
/// <c>builder.Services.AddTransient&lt;Sitemap, SiteSitemap&gt;()</c>.
/// </summary>
public sealed class SeoComposer : IComposer
{
	public void Compose(IUmbracoBuilder builder)
	{
		builder.Services.Configure<SeoOptions>(builder.Config.GetSection(SeoOptions.Section));
		builder.Services.AddTransient<PageMetadataBuilder>();
		builder.Services.AddTransient<Sitemap>();
		builder.Services.AddTransient<RobotsTxt>();

		builder.Services.Configure<UmbracoPipelineOptions>(options => options.AddFilter(new UmbracoPipelineFilter("Elevator.Seo")
		{
			Endpoints = app => app.UseEndpoints(endpoints =>
			{
				endpoints.MapGet("/sitemap.xml", (HttpRequest request, Sitemap sitemap) => sitemap.Get(request));
				endpoints.MapGet("/robots.txt", (HttpRequest request, RobotsTxt robots) => robots.Get(request));
			}),
		}));
	}
}
