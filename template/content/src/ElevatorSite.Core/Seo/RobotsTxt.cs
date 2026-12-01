using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace ElevatorSite.Core.Seo;

/// <summary>
/// Serves /robots.txt: everything may be crawled, and the sitemap is at /sitemap.xml on the same domain. When
/// <see cref="SeoOptions.AllowIndexing"/> is off, nothing may be crawled.
/// </summary>
public sealed class RobotsTxt(IOptions<SeoOptions> options)
{
	public IResult Get(HttpRequest request) => Results.Text(
		options.Value.AllowIndexing
			? $"User-agent: *\nDisallow:\n\nSitemap: {request.Scheme}://{request.Host}/sitemap.xml\n"
			: "User-agent: *\nDisallow: /\n",
		"text/plain");
}
