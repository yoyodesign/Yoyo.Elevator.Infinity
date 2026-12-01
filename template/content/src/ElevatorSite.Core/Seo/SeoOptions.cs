namespace ElevatorSite.Core.Seo;

/// <summary>
/// The SEO settings in appsettings.json, under Elevator:Seo. Override them per environment, e.g. in
/// appsettings.Staging.json or with the environment variable Elevator__Seo__AllowIndexing.
/// </summary>
public sealed class SeoOptions
{
	public const string Section = "Elevator:Seo";

	/// <summary>
	/// Whether search engines may index the site. Turn it off on QA and UAT: every page then asks not to be indexed.
	/// </summary>
	public bool AllowIndexing { get; set; } = true;
}
