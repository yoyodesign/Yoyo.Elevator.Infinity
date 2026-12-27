using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Infrastructure.Persistence;
using Umbraco.Cms.Infrastructure.Scoping;
using Yoyo.Elevator.Redirects;

namespace Yoyo.Elevator.Core.Tests.Redirects;

public class RedirectServiceTests
{
	private static readonly Redirect Valid = new() { OriginalUrl = "/old-page", TargetUrl = "/new/" };

	[Theory]
	[InlineData("/new/")]
	[InlineData("https://example.com/new/")]
	public void Problem_ValidRedirect_IsNone(string target) =>
		RedirectService.Problem(Valid with { TargetUrl = target }, []).ShouldBeNull();

	[Fact]
	public void Problem_PageOrMediaTarget_NeedsItsKey()
	{
		RedirectService.Problem(Valid with { TargetType = RedirectTargetType.Content, TargetUrl = null }, []).ShouldBe("Pick the page to redirect to.");
		RedirectService.Problem(Valid with { TargetType = RedirectTargetType.Media, TargetKey = Guid.NewGuid() }, []).ShouldBeNull();
	}

	[Theory]
	[InlineData(" ", "/new/", false, "Enter the original URL.")]
	[InlineData("^/old(", "/new/", true, "The original URL ^/old( isn't a valid regular expression.")]
	[InlineData("/old", " ", false, "Enter the URL to redirect to.")]
	[InlineData("/old", "new", false, "The URL to redirect to, new, should start with / or https://.")]
	[InlineData("/old", "javascript:alert(1)", false, "The URL to redirect to, javascript:alert(1), should start with / or https://.")]
	public void Problem_MissingOrInvalidValue_SaysWhatToFix(string originalUrl, string target, bool isRegex, string problem) =>
		RedirectService.Problem(new Redirect { OriginalUrl = originalUrl, TargetUrl = target, IsRegex = isRegex }, []).ShouldBe(problem);

	[Fact]
	public void Problem_AnotherRedirectsOriginalUrl_IsADuplicate()
	{
		Redirect[] others = [Valid, new() { OriginalUrl = "/page?id=1", TargetUrl = "/one/", MatchQueryString = true }];

		RedirectService.Problem(new Redirect { OriginalUrl = "/OLD-page/", TargetUrl = "/x/" }, others).ShouldBe("There's already a redirect from /old-page.");
		RedirectService.Problem(Valid with { TargetUrl = "/changed/" }, others).ShouldBeNull();
		RedirectService.Problem(new Redirect { OriginalUrl = "/page?id=2", TargetUrl = "/two/", MatchQueryString = true }, others).ShouldBeNull();
		RedirectService.Problem(new Redirect { OriginalUrl = "/page", TargetUrl = "/any/" }, others).ShouldBeNull();
	}

	/// <summary>The service, with the redirects in its database.</summary>
	private static RedirectService Service(params Redirect[] redirects)
	{
		var database = Stub.Of<IUmbracoDatabase>((method, _) => method.Name == "Fetch" ? redirects.Select(RedirectDto.From).ToList() : null);
		var scope = Stub.Of<IScope>(("Database", database));
		return new(
			Stub.Of<IScopeProvider>((method, _) => method.Name == "CreateScope" ? scope : null),
			Stub.Of<IUmbracoContextFactory>(),
			Stub.Of<IPublishedUrlProvider>(),
			TimeProvider.System);
	}

	// A Location header can only be ASCII: the web server fails the request otherwise.
	[Theory]
	[InlineData("/new/?a=1&b=%20#c", "/new/?a=1&b=%20#c")]
	[InlineData("/crème brûlée/", "/cr%C3%A8me%20br%C3%BBl%C3%A9e/")]
	[InlineData("https://example.com/🎉/", "https://example.com/%F0%9F%8E%89/")]
	public void Find_TargetUrl_IsEncodedForALocationHeader(string target, string location) =>
		Service(Valid with { TargetUrl = target }).Find("/old-page/", "").ShouldBe((location, true));

	[Fact]
	public void Find_RegexGroupFromTheDecodedPath_IsEncodedForALocationHeader() =>
		Service(new Redirect { OriginalUrl = "^/café/(.*)$", TargetUrl = "/new/$1/", IsRegex = true })
			.Find("/caf%C3%A9/th%C3%A9/", "?utm_source=x").ShouldBe(("/new/th%C3%A9/?utm_source=x", true));
}
