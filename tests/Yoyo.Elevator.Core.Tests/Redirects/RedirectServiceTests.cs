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
}
