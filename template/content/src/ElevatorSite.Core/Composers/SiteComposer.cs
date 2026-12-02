using ElevatorSite.Core.Articles;
using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Search.Core.DependencyInjection;
using Umbraco.Cms.Search.Provider.Examine.Configuration;
using Umbraco.Cms.Search.Provider.Examine.DependencyInjection;
using Yoyo.Elevator.Seo;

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

		// The Examine index only sorts a property's field reliably once it's declared sortable: the Article Page's Date. It
		// only filters a number once it's declared one: the SEO tab's "Hide from search engines", which Core's site search
		// leaves out. Existing documents keep the old field until they're indexed again, so after changing these, stop the
		// site, delete the Umb_* folders in umbraco/Data/TEMP/ExamineIndexes and start it, which rebuilds them.
		builder.Services.Configure<FieldOptions>(options => options.Fields =
		[
			.. options.Fields ?? [],
			new() { PropertyName = "date", FieldValues = FieldValues.DateTimeOffsets, Sortable = true },
			new() { PropertyName = "noIndex", FieldValues = FieldValues.Integers },
		]);

		builder.Services.AddTransient<ArticleSearch>();

		// Core's page metadata keeps the Article List's page in canonical URLs, so /news/?page=2 is a page of its own. Add a
		// component's or page type's query string parameter here when it should make a page of its own.
		builder.Services.Configure<SeoOptions>(options => options.CanonicalQueryParameters.Add(ArticleListQuery.Page));
	}
}
