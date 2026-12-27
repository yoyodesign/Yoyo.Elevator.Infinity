using Microsoft.AspNetCore.Http;
using Yoyo.Elevator.Redirects;

namespace Yoyo.Elevator.Core.Tests.Redirects;

public class RedirectTableTests
{
	private static Redirect To(string originalUrl, string target, bool isRegex = false, bool matchQueryString = false) =>
		new() { OriginalUrl = originalUrl, TargetUrl = target, IsRegex = isRegex, MatchQueryString = matchQueryString };

	private static string? Find(RedirectTable table, string path, string? query = null) => table.Find(path, query)?.TargetUrl;

	[Theory]
	[InlineData("/old-page")]
	[InlineData("/old-page/")]
	[InlineData("/OLD-Page")]
	[InlineData("old-page")]
	public void Find_Path_MatchesWithoutCaseOrTrailingSlash(string path)
	{
		var table = new RedirectTable([To("/Old-Page/", "/new/")]);

		Find(table, path).ShouldBe("/new/");
		Find(table, path, "?utm_source=x").ShouldBe("/new/");
	}

	[Theory]
	[InlineData("https://old.example.com/old-page.html?a=1")]
	[InlineData("/old%20page")]
	public void Find_OriginalUrlsHostAndEncoding_AreIgnored(string originalUrl)
	{
		var table = new RedirectTable([To(originalUrl, "/new/")]);

		Find(table, originalUrl.Contains("%20") ? "/old page" : "/old-page.html").ShouldBe("/new/");
	}

	[Fact]
	public void Find_MatchingQueryStrings_TellsThemApart()
	{
		var table = new RedirectTable([
			To("/page?id=1", "/one/", matchQueryString: true),
			To("/page?id=2", "/two/", matchQueryString: true),
			To("/page", "/other/"),
		]);

		Find(table, "/page", "?id=1").ShouldBe("/one/");
		Find(table, "/page/", "id=2").ShouldBe("/two/");
		Find(table, "/page", "?id=3").ShouldBe("/other/");
		Find(table, "/page").ShouldBe("/other/");
	}

	[Fact]
	public void Find_Regex_FillsInItsGroupsAndIsTriedInOrderAfterPaths()
	{
		var table = new RedirectTable([
			To("^/old-news/(.*)$", "/news/$1/", isRegex: true),
			To("^/old-news/.*$", "/news/", isRegex: true),
			To("/old-news/kept", "/kept/"),
		]);

		Find(table, "/Old-News/Launch-Day/").ShouldBe("/news/Launch-Day/");
		Find(table, "/old-news/kept").ShouldBe("/kept/");
		Find(table, "/news/launch").ShouldBeNull();
	}

	[Fact]
	public void Find_RegexMatchingQueryStrings_SeesTheQueryString()
	{
		var table = new RedirectTable([To(@"^/article\.php\?id=(\d+)$", "/articles/$1/", isRegex: true, matchQueryString: true)]);

		Find(table, "/article.php", "?id=42").ShouldBe("/articles/42/");
	}

	[Fact]
	public void Find_InvalidRegex_MatchesNothing() =>
		Find(new RedirectTable([To("^/old(", "/new/", isRegex: true), To("/old", "/new/")]), "/old").ShouldBe("/new/");

	[Theory]
	[InlineData("/café/crème brûlée.html")]
	[InlineData("/caf%c3%a9/cr%c3%a8me%20br%c3%bbl%c3%a9e.html")]
	[InlineData("https://old.example.com/CAFÉ/Crème%20brûlée.html")]
	public void Find_RequestsEncodedPath_MatchesTheOriginalUrlHoweverItsWritten(string originalUrl)
	{
		var table = new RedirectTable([To(originalUrl, "/new/")]);

		// As RedirectContentFinder passes a page's path, and as RedirectsComposer passes a file's.
		Find(table, new Uri("https://example.com/café/crème brûlée.html").AbsolutePath).ShouldBe("/new/");
		Find(table, new PathString("/café/crème brûlée.html")).ShouldBe("/new/");
	}

	[Fact]
	public void Find_EncodedPercentSign_IsDecodedOnce()
	{
		var table = new RedirectTable([To("/100%25", "/all/"), To("/100%2520", "/encoded/")]);

		Find(table, "/100%25").ShouldBe("/all/");
		Find(table, "/100%2520").ShouldBe("/encoded/");
	}

	[Theory]
	[InlineData("^/café/(.*)$")]
	[InlineData("^/caf%C3%A9/(.*)$")]
	public void Find_Regex_MatchesTheDecodedOrEncodedPath(string pattern) =>
		Find(new RedirectTable([To(pattern, "/new/$1/", isRegex: true)]), "/caf%C3%A9/menu/").ShouldBe("/new/menu/");

	[Theory]
	[InlineData("^/old/(.*)$", "/old/50%25%3F%23/")]
	[InlineData("^/café/(.*)$", "/caf%C3%A9/50%25%3F%23/")]
	public void Find_RegexGroupWithReservedCharacters_KeepsThemEncoded(string pattern, string path) =>
		Find(new RedirectTable([To(pattern, "/new/$1/", isRegex: true)]), path).ShouldBe("/new/50%25%3F%23/");
}
