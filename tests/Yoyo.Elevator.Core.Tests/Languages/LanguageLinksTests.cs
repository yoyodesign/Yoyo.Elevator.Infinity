using System.Globalization;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Yoyo.Elevator.Errors;
using Yoyo.Elevator.Languages;
using static Yoyo.Elevator.Core.Tests.Seo.SeoStubs;

namespace Yoyo.Elevator.Core.Tests.Languages;

public class LanguageLinksTests
{
	/// <summary>The links, with the home page given, and a URL for each page and culture, but none in cy-GB.</summary>
	private sealed class TestLanguageLinks(IPublishedContent home) : LanguageLinks
	{
		protected override IPublishedContent Root(IPublishedContent page) => home;

		protected override string Url(IPublishedContent page, string culture) =>
			culture == "cy-GB" ? "#" : $"/{culture.ToLowerInvariant()}/{page.Name}/";
	}

	private static IPublishedContent Content(string name, ContentVariation variation, params string[] cultures) =>
		Content<IPublishedContent>(name, variation, cultures);

	private static T Content<T>(string name, ContentVariation variation, params string[] cultures) where T : class =>
		Stub.Of<T>(
			("Name", name),
			("Cultures", Cultures(cultures)),
			("ContentType", Stub.Of<IPublishedContentType>(("Variations", variation))));

	private static IReadOnlyList<LanguageLink> For(IPublishedContent page, IPublishedContent home)
	{
		var culture = CultureInfo.CurrentCulture;
		try
		{
			CultureInfo.CurrentCulture = new CultureInfo("en-GB");
			return new TestLanguageLinks(home).For(page);
		}
		finally
		{
			CultureInfo.CurrentCulture = culture;
		}
	}

	[Fact]
	public void For_SiteInSeveralLanguages_LinksToThePageInEachNamedInItself()
	{
		var home = Content("home", ContentVariation.Culture, "en-GB", "fr-FR", "de");
		var page = Content("page", ContentVariation.Culture, "en-GB", "fr-FR", "de");

		For(page, home).ShouldBe(
		[
			new LanguageLink("en-GB", "English", "/en-gb/page/", true),
			new LanguageLink("fr-FR", "Français", "/fr-fr/page/", false),
			new LanguageLink("de", "Deutsch", "/de/page/", false),
		]);
	}

	[Fact]
	public void For_PageNotInALanguage_LinksToThatLanguagesHome()
	{
		var home = Content("home", ContentVariation.Culture, "en-GB", "fr-FR");
		var page = Content("page", ContentVariation.Culture, "en-GB");

		For(page, home).Select(link => link.Url).ShouldBe(["/en-gb/page/", "/fr-fr/home/"]);
	}

	[Fact]
	public void For_ErrorPage_LinksToEachLanguagesHome()
	{
		var home = Content("home", ContentVariation.Culture, "en-GB", "fr-FR");
		var page = Content<IErrorPage>("page-not-found", ContentVariation.Culture, "en-GB");

		For(page, home).Select(link => link.Url).ShouldBe(["/en-gb/home/", "/fr-fr/home/"]);
	}

	[Fact]
	public void For_InvariantPage_LinksToItInEachLanguage()
	{
		var home = Content("home", ContentVariation.Culture, "en-GB", "fr-FR");
		var page = Content("page", ContentVariation.Nothing, "");

		For(page, home).Select(link => link.Url).ShouldBe(["/en-gb/page/", "/fr-fr/page/"]);
	}

	[Fact]
	public void For_SiteInOneLanguageOrNone_HasNoLinks()
	{
		var page = Content("page", ContentVariation.Culture, "en-GB");

		For(page, Content("home", ContentVariation.Culture, "en-GB")).ShouldBeEmpty();
		For(page, Content("home", ContentVariation.Culture, "en-GB", "cy-GB")).ShouldBeEmpty();
		For(page, Content("home", ContentVariation.Nothing, "")).ShouldBeEmpty();
	}
}
