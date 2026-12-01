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
	/// <summary>A page called "Page name", which isn't hidden and whose links are followed unless set.</summary>
	public static T Page<T>(params (string Property, object? Value)[] values) where T : class =>
		Stub.Of<T>([.. values, ("Name", "Page name"), ("NoIndex", false), ("NoFollow", false)]);

	public static MediaWithCrops Image() =>
		new(Stub.Of<IPublishedContent>(), Stub.Of<IPublishedValueFallback>(), new ImageCropperValue());
}
