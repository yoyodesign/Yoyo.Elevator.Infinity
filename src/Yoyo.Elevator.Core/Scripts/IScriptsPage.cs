using Umbraco.Cms.Core.Models.Blocks;
using Umbraco.Cms.Core.Models.PublishedContent;

namespace Yoyo.Elevator.Scripts;

/// <summary>A page's Scripts tab: a list of <see cref="IScript"/>s. Taken on by the site's Scripts composition.</summary>
public interface IScriptsPage : IPublishedContent
{
	BlockListModel? Scripts { get; }
}
