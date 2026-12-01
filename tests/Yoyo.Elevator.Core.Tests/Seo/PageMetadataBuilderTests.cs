using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Umbraco.Cms.Core.Models.PublishedContent;
using Yoyo.Elevator.Errors;
using Yoyo.Elevator.Seo;
using static Yoyo.Elevator.Core.Tests.Seo.SeoStubs;

namespace Yoyo.Elevator.Core.Tests.Seo;

public class PageMetadataBuilderTests
{
	/// <summary>The builder, with the settings and site name given rather than looked up from the content tree.</summary>
	private sealed class TestBuilder(ISeoSettings? settings, bool allowIndexing)
		: PageMetadataBuilder(Options.Create(new SeoOptions { AllowIndexing = allowIndexing }))
	{
		protected override ISeoSettings? GetSettings(IPublishedContent page) => settings;

		protected override string GetSiteName(IPublishedContent page) => "Site";

		protected override string CanonicalUrl(IPublishedContent page, HttpRequest request) => "https://example.com/page/";
	}

	private static PageMetadata Build(IPublishedContent page, ISeoSettings? settings = null, bool allowIndexing = true) =>
		new TestBuilder(settings, allowIndexing).Build(page, new DefaultHttpContext().Request);

	private static ISeoSettings Settings(params (string Property, object? Value)[] values) => Stub.Of<ISeoSettings>(values);

	[Fact]
	public void Build_MetaTitle_IsTheTitleInTheDefaultFormat() =>
		Build(Page<ISeoListingArticle>(("MetaTitle", "Meta title"), ("Title", "Article title"))).Title.ShouldBe("Meta title | Site");

	[Fact]
	public void Build_ArticleWithoutMetaTitle_UsesTheArticleTitle() =>
		Build(Page<ISeoListingArticle>(("Title", "Article title"))).Title.ShouldBe("Article title | Site");

	[Fact]
	public void Build_PageWithoutSeoTab_UsesItsName() =>
		Build(Page<IPublishedContent>()).Title.ShouldBe("Page name | Site");

	[Fact]
	public void Build_TitleFormatInSettings_IsUsed() =>
		Build(Page<IPublishedContent>(), Settings(("TitleFormat", "{site_name}: {page_name}"))).Title.ShouldBe("Site: Page name");

	[Fact]
	public void Build_Description_FallsBackFromMetaDescriptionToListingSummaryToDefault()
	{
		var settings = Settings(("DefaultDescription", "Default"));

		Build(Page<ISeoListingArticle>(("MetaDescription", "Meta"), ("ListingSummary", "Summary")), settings).Description.ShouldBe("Meta");
		Build(Page<ISeoListingArticle>(("MetaDescription", " "), ("ListingSummary", "Summary")), settings).Description.ShouldBe("Summary");
		Build(Page<ISeoListingArticle>(), settings).Description.ShouldBe("Default");
		Build(Page<ISeoListingArticle>()).Description.ShouldBeNull();
	}

	[Fact]
	public void Build_Sharing_FallsBackToTheTitleAndDescription()
	{
		var metadata = Build(Page<ISeoListingArticle>(("Title", "Article title"), ("ListingSummary", "Summary")));

		metadata.SharingTitle.ShouldBe("Article title");
		metadata.SharingDescription.ShouldBe("Summary");
	}

	[Fact]
	public void Build_Sharing_UsesTheSharingFields()
	{
		var metadata = Build(Page<ISeoListingArticle>(("SharingTitle", "Shared title"), ("SharingDescription", "Shared description")));

		metadata.SharingTitle.ShouldBe("Shared title");
		metadata.SharingDescription.ShouldBe("Shared description");
	}

	[Fact]
	public void Build_SharingImage_FallsBackFromSharingImageToListingImageToDefault()
	{
		var (sharing, listing, fallback) = (Image(), Image(), Image());
		var settings = Settings(("DefaultSharingImage", fallback));

		Build(Page<ISeoListingArticle>(("SharingImage", sharing), ("ListingImage", listing)), settings).SharingImage.ShouldBeSameAs(sharing);
		Build(Page<ISeoListingArticle>(("ListingImage", listing)), settings).SharingImage.ShouldBeSameAs(listing);
		Build(Page<ISeoListingArticle>(), settings).SharingImage.ShouldBeSameAs(fallback);
	}

	[Fact]
	public void Build_Type_IsArticleOnlyForArticles()
	{
		Build(Page<ISeoListingArticle>(("Title", "Article title"))).Type.ShouldBe("article");
		Build(Page<ISeoPage>()).Type.ShouldBe("website");
	}

	[Fact]
	public void Build_Robots_IsNullWhenThePageMayBeIndexedAndFollowed() =>
		Build(Page<ISeoPage>()).Robots.ShouldBeNull();

	[Fact]
	public void Build_Robots_HiddenPageWithUnfollowedLinks_IsNoIndexNoFollow() =>
		Build(Page<ISeoPage>(("NoIndex", true), ("NoFollow", true))).Robots.ShouldBe("noindex, nofollow");

	[Fact]
	public void Build_Robots_ErrorPage_IsNoIndex() =>
		Build(Page<IErrorPage>()).Robots.ShouldBe("noindex");

	[Fact]
	public void Build_Robots_IndexingOff_IsNoIndexOnEveryPage() =>
		Build(Page<ISeoPage>(), allowIndexing: false).Robots.ShouldBe("noindex");
}
