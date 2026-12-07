using Yoyo.Elevator.Schema;

namespace Yoyo.Elevator.Core.Tests.Schema;

public class SchemaCollectorTests
{
	[Fact]
	public void AddItemList_ListsTheUrlsInOrderFromTheFirstPosition()
	{
		var collector = new SchemaCollector();

		collector.AddItemList(["https://yoyo.test/a/", "https://yoyo.test/b/"], firstPosition: 11);

		var list = collector.Items.ShouldHaveSingleItem();
		list.Type.ShouldBe("ItemList");
		list.Properties.ToJsonString().ShouldBe(
			"""{"itemListElement":[{"@type":"ListItem","position":11,"url":"https://yoyo.test/a/"},{"@type":"ListItem","position":12,"url":"https://yoyo.test/b/"}]}""");
	}

	[Fact]
	public void Add_NoItem_AddsNothing()
	{
		var collector = new SchemaCollector();

		collector.Add(null);
		collector.AddItemList([]);

		collector.Items.ShouldBeEmpty();
	}
}
