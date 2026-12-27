using Umbraco.Cms.Core.Models.Blocks;
using Umbraco.Cms.Core.Models.PublishedContent;
using Yoyo.Elevator.Extensions;

namespace Yoyo.Elevator.Core.Tests.Extensions;

public class BlockExtensionsTests
{
	/// <summary>Two element types a site could have.</summary>
	public interface ICardItem : IPublishedElement;

	public interface IQuoteItem : IPublishedElement;

	private static readonly ICardItem First = Stub.Of<ICardItem>();
	private static readonly ICardItem Second = Stub.Of<ICardItem>();
	private static readonly IQuoteItem Quote = Stub.Of<IQuoteItem>();

	private static BlockListItem ListItem(IPublishedElement content) => new(Guid.NewGuid(), content, null, null);

	private static BlockGridItem GridItem(IPublishedElement content, params BlockGridArea[] areas) => new(Guid.NewGuid(), content, null, null) { Areas = areas };

	private static BlockGridArea Area(string alias, params IPublishedElement[] content) => new([.. content.Select(item => GridItem(item))], alias, 1, 12);

	[Fact]
	public void GetContent_BlockList_IsTheContentOfTheTypeInOrder()
	{
		var list = new BlockListModel([ListItem(First), ListItem(Quote), ListItem(Second)]);

		list.GetContent<ICardItem>().ShouldBe([First, Second]);
		list.GetContent<IPublishedElement>().ShouldBe([First, Quote, Second]);
	}

	[Fact]
	public void GetContent_BlockGrid_IsTheTopLevelContentOfTheType()
	{
		var grid = new BlockGridModel([GridItem(First, Area("links", Second)), GridItem(Quote)], 12);

		grid.GetContent<ICardItem>().ShouldBe([First]);
	}

	[Fact]
	public void GetContent_NoBlocks_IsEmpty()
	{
		((BlockListModel?)null).GetContent<ICardItem>().ShouldBeEmpty();
		((BlockGridModel?)null).GetContent<ICardItem>().ShouldBeEmpty();
		BlockListModel.Empty.GetContent<ICardItem>().ShouldBeEmpty();
	}

	[Fact]
	public void GetArea_Alias_IsTheAreaWithIt()
	{
		var links = Area("links", First);
		var item = GridItem(Quote, Area("media"), links);

		item.GetArea("links").ShouldBe(links);
		item.GetArea("other").ShouldBeNull();
		((BlockGridItem?)null).GetArea("links").ShouldBeNull();
	}

	[Fact]
	public void GetAreaContent_Alias_IsTheAreasContentOfTheType()
	{
		var item = GridItem(Quote, Area("media", Quote), Area("links", Quote, First, Second));

		item.GetAreaContent<ICardItem>("links").ShouldBe([First, Second]);
		item.GetAreaContent<ICardItem>("media").ShouldBeEmpty();
		item.GetAreaContent<ICardItem>("other").ShouldBeEmpty();
	}

	[Fact]
	public void GetAreaContentSingle_Alias_IsTheFirstOfTheAreasContentOfTheType()
	{
		var item = GridItem(Quote, Area("media", Quote), Area("links", Quote, First, Second));

		item.GetAreaContentSingle<ICardItem>("links").ShouldBe(First);
		item.GetAreaContentSingle<ICardItem>("media").ShouldBeNull();
	}
}
