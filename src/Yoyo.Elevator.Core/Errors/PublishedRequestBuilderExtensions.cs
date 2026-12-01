using Umbraco.Cms.Core.PublishedCache;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services.Navigation;
using Umbraco.Extensions;

namespace Yoyo.Elevator.Errors;

internal static class PublishedRequestBuilderExtensions
{
	/// <summary>
	/// The error settings of the requested site: under the home page with the request's domain, or under the first root
	/// page that has them, such as on localhost.
	/// </summary>
	public static IErrorSettings? GetErrorSettings(this IPublishedRequestBuilder request, IPublishedContentCache contentCache, IDocumentNavigationQueryService navigation)
	{
		if (request.Domain is { } domain)
		{
			return contentCache.GetById(domain.ContentId)?.FirstChild<IErrorSettings>();
		}

		return navigation.TryGetRootKeys(out var keys)
			? keys.Select(key => contentCache.GetById(key)?.FirstChild<IErrorSettings>()).FirstOrDefault(settings => settings is not null)
			: null;
	}
}
