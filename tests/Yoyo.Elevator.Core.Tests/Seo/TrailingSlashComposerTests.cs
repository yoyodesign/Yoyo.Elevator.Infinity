using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Rewrite;
using Microsoft.Extensions.Logging.Abstractions;
using Yoyo.Elevator.Seo;

namespace Yoyo.Elevator.Core.Tests.Seo;

public class TrailingSlashComposerTests
{
	/// <summary>Where the rules send a request for the path and query string: its Location, or null when it isn't redirected.</summary>
	private static (int Status, string? Location) Redirect(string path, string query = "")
	{
		var http = new DefaultHttpContext();
		http.Request.Path = path;
		http.Request.QueryString = new QueryString(query);
		var context = new RewriteContext { HttpContext = http, Logger = NullLogger.Instance, StaticFileProvider = null! };

		foreach (var rule in TrailingSlashComposer.Rules().Rules)
		{
			rule.ApplyRule(context);
		}

		return (http.Response.StatusCode, http.Response.Headers.Location.FirstOrDefault());
	}

	[Theory]
	[InlineData("/news", "/news/")]
	[InlineData("/news/caching-for-content-managed-sites", "/news/caching-for-content-managed-sites/")]
	[InlineData("/umbracos-history", "/umbracos-history/")]
	[InlineData("/café/crème brûlée", "/caf%C3%A9/cr%C3%A8me%20br%C3%BBl%C3%A9e/")]
	public void Page_WithoutTrailingSlash_IsRedirectedToIt(string path, string location)
	{
		var (status, actual) = Redirect(path);

		status.ShouldBe(301);
		actual.ShouldBe(location);
	}

	[Fact]
	public void Page_WithQueryString_KeepsIt()
	{
		Redirect("/news", "?page=2").Location.ShouldBe("/news/?page=2");
	}

	[Theory]
	[InlineData("/")]
	[InlineData("/news/")]
	[InlineData("/sitemap.xml")]
	[InlineData("/robots.txt")]
	[InlineData("/media/abc123/photo.jpg")]
	[InlineData("/assets/main.js")]
	[InlineData("/umbraco")]
	[InlineData("/umbraco/management/api/v1/document")]
	[InlineData("/UMBRACO/section/content")]
	[InlineData("/App_Plugins/ElevatorSite/component-labels")]
	[InlineData("/.well-known/acme-challenge/token")]
	public void OtherPaths_AreLeftAlone(string path)
	{
		Redirect(path).Location.ShouldBeNull();
	}
}
