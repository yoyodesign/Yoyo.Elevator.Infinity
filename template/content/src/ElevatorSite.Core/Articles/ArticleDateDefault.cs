using ElevatorSite.Core.Models;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Notifications;

namespace ElevatorSite.Core.Articles;

/// <summary>
/// Gives an Article Page saved without a Date today's date (UTC), so every article has one: for its page, its card, its
/// structured data and the order of the Article List. Editors can still change it.
/// </summary>
public sealed class ArticleDateDefault : INotificationHandler<ContentSavingNotification>
{
	// The Article Page's Date property.
	private const string DateAlias = "date";

	public void Handle(ContentSavingNotification notification)
	{
		foreach (var article in notification.SavedEntities.Where(content => content.ContentType.Alias == ArticlePage.ModelTypeAlias))
		{
			if (article.GetValue(DateAlias) is null)
			{
				article.SetValue(DateAlias, DateTime.UtcNow.Date);
			}
		}
	}
}
