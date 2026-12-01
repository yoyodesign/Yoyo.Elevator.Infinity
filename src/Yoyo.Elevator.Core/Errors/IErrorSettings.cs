using Umbraco.Cms.Core.Models.PublishedContent;

namespace Yoyo.Elevator.Errors;

/// <summary>
/// A site's error pages, picked in its settings: a child of its home page. A site's settings model takes this on with
/// <c>public partial class Settings : IErrorSettings;</c>, so its properties must have these names.
/// </summary>
public interface IErrorSettings : IPublishedContent
{
	/// <summary>The page shown, with a 404 status, when nothing matches the requested URL.</summary>
	IPublishedContent? NotFoundPage { get; }

	/// <summary>The page shown, with a 500 status, when a request fails.</summary>
	IPublishedContent? ErrorPage { get; }
}
