using ElevatorSite.Core.Articles;
using ElevatorSite.Core.Errors;
using ElevatorSite.Core.Seo;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Search.Core.DependencyInjection;
using Umbraco.Cms.Search.Provider.Examine.Configuration;
using Umbraco.Cms.Search.Provider.Examine.DependencyInjection;
using Umbraco.Cms.Web.Common.ApplicationBuilder;
using Umbraco.Extensions;

namespace ElevatorSite.Core.Composers;

/// <summary>
/// Registers this site's own services. Umbraco finds composers automatically.
/// </summary>
public sealed class SiteComposer : IComposer
{
	public void Compose(IUmbracoBuilder builder)
	{
		// Umbraco Search, with its Examine index, for the Article List component's articles.
		builder
			.AddSearchCore()
			.AddExamineSearchProvider();

		// The Examine index only sorts a property's field reliably once it's declared sortable: the Article Page's Date.
		// Existing documents keep the old field until they're indexed again, so after changing these, stop the site,
		// delete the Umb_* folders in umbraco/Data/TEMP/ExamineIndexes and start it, which rebuilds them.
		builder.Services.Configure<FieldOptions>(options => options.Fields =
		[
			.. options.Fields ?? [],
			new() { PropertyName = "date", FieldValues = FieldValues.DateTimeOffsets, Sortable = true },
		]);

		builder.Services.AddTransient<ArticleSearch>();

		// Page metadata (titles, descriptions, canonical URLs and sharing), with its settings from Elevator:Seo.
		builder.Services.Configure<SeoOptions>(builder.Config.GetSection(SeoOptions.Section));
		builder.Services.AddTransient<PageMetadataBuilder>();

		// The Not found page in Settings, for URLs nothing else matches, and the Error page, for requests that fail.
		builder.SetContentLastChanceFinder<NotFoundContentFinder>();
		builder.ContentFinders().Insert<ErrorContentFinder>();
		builder.Services.Configure<UmbracoPipelineOptions>(options => options.AddFilter(new UmbracoPipelineFilter("Errors")
		{
			PrePipeline = ErrorPages.Use,
		}));

		// /sitemap.xml and /robots.txt, as routes of their own.
		builder.Services.AddTransient<Sitemap>();
		builder.Services.AddTransient<RobotsTxt>();
		builder.Services.Configure<UmbracoPipelineOptions>(options => options.AddFilter(new UmbracoPipelineFilter("Seo")
		{
			Endpoints = app => app.UseEndpoints(endpoints =>
			{
				endpoints.MapGet("/sitemap.xml", (HttpRequest request, Sitemap sitemap) => sitemap.Get(request));
				endpoints.MapGet("/robots.txt", (HttpRequest request, RobotsTxt robots) => robots.Get(request));
			}),
		}));
	}
}
