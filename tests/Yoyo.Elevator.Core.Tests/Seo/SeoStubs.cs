using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PropertyEditors.ValueConverters;
using Yoyo.Elevator.Seo;

namespace Yoyo.Elevator.Core.Tests.Seo;

/// <summary>A page with the SEO and Listing tabs, as a site's article is.</summary>
public interface ISeoListingArticle : ISeoPage, IListingPage, IArticlePage;

/// <summary>Stand-ins for the site's pages and settings.</summary>
internal static class SeoStubs
{
	/// <summary>
	/// A page called "Page name", which isn't hidden, whose links are followed, with no Date, and in no language (invariant)
	/// unless set.
	/// </summary>
	public static T Page<T>(params (string Property, object? Value)[] values) where T : class =>
		Stub.Of<T>([.. values, ("Name", "Page name"), ("NoIndex", false), ("NoFollow", false), ("Cultures", Cultures()), ("Date", default(DateTime))]);

	/// <summary>A page's cultures, as in its Cultures.</summary>
	public static IReadOnlyDictionary<string, PublishedCultureInfo> Cultures(params string[] cultures) =>
		cultures.ToDictionary(culture => culture, culture => new PublishedCultureInfo(culture, "Page name", "page-name", default));

	public static MediaWithCrops Image() =>
		new(Stub.Of<IPublishedContent>(), Stub.Of<IPublishedValueFallback>(), new ImageCropperValue());
}
