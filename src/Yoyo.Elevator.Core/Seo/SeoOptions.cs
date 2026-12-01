namespace Yoyo.Elevator.Seo;

/// <summary>
/// The SEO settings: from appsettings.json, under Elevator:Seo, and from the site's code. Override the appsettings per
/// environment, e.g. in appsettings.Staging.json or with the environment variable Elevator__Seo__AllowIndexing.
/// </summary>
public sealed class SeoOptions
{
	public const string Section = "Elevator:Seo";

	/// <summary>
	/// Whether search engines may index the site. Turn it off on QA and UAT: every page then asks not to be indexed, the
	/// sitemap is empty and robots.txt disallows everything.
	/// </summary>
	public bool AllowIndexing { get; set; } = true;

	/// <summary>
	/// The query string parameters a canonical URL keeps, because they change what a page shows, such as a list's page
	/// number. Any other parameter, such as a filter or a utm_source, is dropped. A site adds its own in code, e.g.
	/// <c>builder.Services.Configure&lt;SeoOptions&gt;(options =&gt; options.CanonicalQueryParameters.Add("page"));</c>
	/// </summary>
	public List<string> CanonicalQueryParameters { get; } = [];
}
