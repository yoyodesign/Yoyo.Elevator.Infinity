using ElevatorSite.Core.Articles;
using ElevatorSite.Core.Forms;
using ElevatorSite.Core.Models;
using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Core.Notifications;
using Umbraco.Cms.Search.Core.DependencyInjection;
using Umbraco.Cms.Search.Provider.Examine.Configuration;
using Umbraco.Cms.Search.Provider.Examine.DependencyInjection;
using Umbraco.Forms.Core.Providers.Extensions;
using Yoyo.Elevator.Search;
using Yoyo.Elevator.Seo;
using SearchConstants = Umbraco.Cms.Search.Core.Constants;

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
		// leaves out. And it only counts a field's values once it's declared facetable: the document type, which Core's site
		// search counts to show only the filters with results. Existing documents keep the old fields until they're indexed
		// again, so after changing these, stop the site, delete the Umb_* folders in umbraco/Data/TEMP/ExamineIndexes and
		// start it, which rebuilds them.
		builder.Services.Configure<FieldOptions>(options => options.Fields =
		[
			.. options.Fields ?? [],
			new() { PropertyName = "date", FieldValues = FieldValues.DateTimeOffsets, Sortable = true },
			new() { PropertyName = "noIndex", FieldValues = FieldValues.Integers },
			new() { PropertyName = SearchConstants.FieldNames.ContentTypeId, FieldValues = FieldValues.Keywords, Facetable = true },
		]);

		builder.Services.AddTransient<ArticleSearch>();

		// An Article Page saved without a Date gets today's.
		builder.AddNotificationHandler<ContentSavingNotification, ArticleDateDefault>();

		// Core's page metadata keeps the Article List's page in canonical URLs, so /news/?page=2 is a page of its own. Add a
		// component's or page type's query string parameter here when it should make a page of its own.
		builder.Services.Configure<SeoOptions>(options => options.CanonicalQueryParameters.Add(ArticleListQuery.Page));

		// The Search page's filters, one at a time, by document type: each one's key, its label's dictionary key, the label
		// when there's no such dictionary item, and its document types.
		builder.Services.Configure<SearchOptions>(options => options.Filters.AddRange(
		[
			new("pages", "Search_Filters_Pages", "Pages", [HomePage.ModelTypeAlias, ContentPage.ModelTypeAlias, ArticleListingPage.ModelTypeAlias]),
			new("articles", "Search_Filters_Articles", "Articles", [ArticlePage.ModelTypeAlias]),
		]));

		// Umbraco Forms' "List of values" prevalue source: a list's values typed in, one per line.
		builder.FormsFieldPreValueSources().Add<ListOfValuesPrevalueSource>();
	}
}
