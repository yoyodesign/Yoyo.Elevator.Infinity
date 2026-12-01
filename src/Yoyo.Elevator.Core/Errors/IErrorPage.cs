using Umbraco.Cms.Core.Models.PublishedContent;

namespace Yoyo.Elevator.Errors;

/// <summary>
/// A page shown when something goes wrong. It's never shown to search engines: <c>noindex</c>, and left out of the
/// sitemap. Taken on by the site's Error Page model.
/// </summary>
public interface IErrorPage : IPublishedContent;
