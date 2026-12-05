using Umbraco.Cms.Core.Models.PublishedContent;

namespace Yoyo.Elevator.Schema;

/// <summary>
/// A page that lists other pages, such as a news listing, so its structured data is a <c>CollectionPage</c> rather than
/// a <c>WebPage</c>. Taken on by the site's listing page models.
/// </summary>
public interface ICollectionPage : IPublishedContent;
