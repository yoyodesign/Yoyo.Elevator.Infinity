using Umbraco.Cms.Core.Models.PublishedContent;

namespace Yoyo.Elevator.Seo;

/// <summary>An article: its title is the fallback for its page title, and it's shared as an article.</summary>
public interface IArticlePage : IPublishedContent
{
	string Title { get; }

	DateTime Date { get; }

	/// <summary>Who wrote it, by name, for its <c>Article</c> structured data.</summary>
	IEnumerable<IPublishedContent>? Authors { get; }
}
