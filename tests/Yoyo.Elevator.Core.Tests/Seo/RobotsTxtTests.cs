using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Yoyo.Elevator.Seo;

namespace Yoyo.Elevator.Core.Tests.Seo;

public class RobotsTxtTests
{
	private static async Task<string> Get(bool allowIndexing)
	{
		var context = new DefaultHttpContext
		{
			RequestServices = new ServiceCollection().AddLogging().BuildServiceProvider(),
			Response = { Body = new MemoryStream() },
		};
		context.Request.Scheme = "https";
		context.Request.Host = new HostString("example.com");

		await new RobotsTxt(Options.Create(new SeoOptions { AllowIndexing = allowIndexing })).Get(context.Request).ExecuteAsync(context);

		context.Response.Body.Position = 0;
		return await new StreamReader(context.Response.Body).ReadToEndAsync();
	}

	[Fact]
	public async Task Get_IndexingAllowed_AllowsEverythingAndPointsToTheSitemap() =>
		(await Get(allowIndexing: true)).ShouldBe("User-agent: *\nDisallow:\n\nSitemap: https://example.com/sitemap.xml\n");

	[Fact]
	public async Task Get_IndexingOff_DisallowsEverything() =>
		(await Get(allowIndexing: false)).ShouldBe("User-agent: *\nDisallow: /\n");
}
