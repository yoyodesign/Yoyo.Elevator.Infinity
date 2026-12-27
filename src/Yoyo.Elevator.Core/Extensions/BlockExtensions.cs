using Umbraco.Cms.Core.Models.Blocks;
using Umbraco.Cms.Core.Models.PublishedContent;

namespace Yoyo.Elevator.Extensions;

/// <summary>The content of a Block List's or Block Grid's blocks, by its model, for views.</summary>
public static class BlockExtensions
{
	/// <summary>
	/// The content of the blocks that are of the type, in order, or none when there are no blocks. For a Block List, a Block
	/// Grid (only its top level, not its blocks' areas) or a Block Grid area.
	/// </summary>
	/// <example><code>var items = Model.Content.Items.GetContent&lt;AccordionItem&gt;();</code></example>
	public static IEnumerable<T> GetContent<T>(this IEnumerable<IBlockReference<IPublishedElement, IPublishedElement>>? blocks) where T : class, IPublishedElement =>
		blocks?.Select(block => block.Content).OfType<T>() ?? [];

	/// <summary>The Block Grid block's area with the alias, or null when it has none.</summary>
	public static BlockGridArea? GetArea(this BlockGridItem? block, string alias) =>
		block?.Areas.FirstOrDefault(area => area.Alias == alias);

	/// <summary>The content of the type in the Block Grid block's area with the alias, in order, or none without the area.</summary>
	/// <example><code>var links = Model.GetAreaContent&lt;NavigationLink&gt;("links");</code></example>
	public static IEnumerable<T> GetAreaContent<T>(this BlockGridItem? block, string alias) where T : class, IPublishedElement =>
		block.GetArea(alias).GetContent<T>();

	/// <summary>The first content of the type in the Block Grid block's area with the alias, or null.</summary>
	public static T? GetAreaContentSingle<T>(this BlockGridItem? block, string alias) where T : class, IPublishedElement =>
		block.GetAreaContent<T>(alias).FirstOrDefault();
}
