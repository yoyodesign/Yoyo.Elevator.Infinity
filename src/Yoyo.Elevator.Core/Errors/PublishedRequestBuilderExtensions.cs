using Umbraco.Cms.Core.Routing;
using Yoyo.Elevator.Sites;

namespace Yoyo.Elevator.Errors;

internal static class PublishedRequestBuilderExtensions
{
	/// <summary>
	/// The error settings of the requested site: its home page's, which has the request's domain, or without a domain, such as
	/// on localhost, the first home page's that has them.
	/// </summary>
	public static IErrorSettings? GetErrorSettings(this IPublishedRequestBuilder request, SiteResolver sites)
	{
		if (request.Domain is { } domain)
		{
			return sites.Home(domain) is { } home ? sites.Settings<IErrorSettings>(home) : null;
		}

		return sites.Homes().Select(sites.Settings<IErrorSettings>).FirstOrDefault(settings => settings is not null);
	}
}
