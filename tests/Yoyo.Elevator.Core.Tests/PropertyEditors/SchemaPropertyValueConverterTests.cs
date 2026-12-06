using Yoyo.Elevator.PropertyEditors;

namespace Yoyo.Elevator.Core.Tests.PropertyEditors;

public class SchemaPropertyValueConverterTests
{
	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("not json")]
	[InlineData("{}")]
	[InlineData("[]")]
	public void Parse_NoItems_IsEmpty(string? source) =>
		SchemaPropertyValueConverter.Parse(source).ShouldBeEmpty();

	[Fact]
	public void Parse_Items_KeepsTheirTypesAndValuesInOrder()
	{
		var items = SchemaPropertyValueConverter.Parse(
			"""[{"type":"WebSite","values":{"name":"Yoyo"}},{"type":"Organization","values":{"name":"Yoyo Design","sameAs":["https://x.com/yoyo"]}}]""");

		items.Select(item => item.Type).ShouldBe(["WebSite", "Organization"]);
		items[1].Properties.ToJsonString().ShouldBe("""{"name":"Yoyo Design","sameAs":["https://x.com/yoyo"]}""");
	}

	[Fact]
	public void Parse_EmptyValues_AreLeftOut()
	{
		var items = SchemaPropertyValueConverter.Parse(
			"""[{"type":"Organization","values":{"name":" Yoyo ","url":"  ","logo":null,"sameAs":["", " "]}}]""");

		items.ShouldHaveSingleItem().Properties.ToJsonString().ShouldBe("""{"name":"Yoyo"}""");
	}

	[Fact]
	public void Parse_SubtypePicked_IsTheItemsTypeEvenWithoutOtherValues()
	{
		var items = SchemaPropertyValueConverter.Parse(
			"""[{"type":"WebPage","values":{"@type":"AboutPage"}},{"type":"WebPage","values":{"@type":" ","name":"Yoyo"}}]""");

		items.Select(item => item.Type).ShouldBe(["AboutPage", "WebPage"]);
		items[0].Properties.ShouldBeEmpty();
		items[1].Properties.ToJsonString().ShouldBe("""{"name":"Yoyo"}""");
	}

	[Fact]
	public void Parse_NestedItems_AreObjectsWithTheirTypes()
	{
		var items = SchemaPropertyValueConverter.Parse(
			"""
			[{"type":"Organization","values":{
				"name":"Yoyo",
				"address":[{"type":"PostalAddress","values":{"postalCode":"AB1 2CD","addressCountry":""}}],
				"contactPoint":[
					{"type":"ContactPoint","values":{"contactType":"Sales","telephone":"01234"}},
					{"type":"ContactPoint","values":{"contactType":" "}},
					{"type":"ContactPoint","values":{"contactType":"Support","availableLanguage":["English"]}}
				]
			}}]
			""");

		items.ShouldHaveSingleItem().Properties.ToJsonString().ShouldBe(
			"""
			{"name":"Yoyo","address":{"@type":"PostalAddress","postalCode":"AB1 2CD"},"contactPoint":[{"@type":"ContactPoint","contactType":"Sales","telephone":"01234"},{"@type":"ContactPoint","contactType":"Support","availableLanguage":["English"]}]}
			""");
	}

	[Fact]
	public void Parse_NestedItemsWithoutValues_AreLeftOut() =>
		SchemaPropertyValueConverter.Parse("""[{"type":"Product","values":{"name":"Widgit","offers":[{"type":"Offer","values":{"price":""}}]}}]""")
			.ShouldHaveSingleItem().Properties.ToJsonString().ShouldBe("""{"name":"Widgit"}""");

	// Merged with a provider's item, it still says that item belongs on the page.
	[Theory]
	[InlineData("""[{"type":"Organization","values":{"name":""}}]""")]
	[InlineData("""[{"type":"Organization"}]""")]
	public void Parse_ItemsWithoutValues_AreKept(string source) =>
		SchemaPropertyValueConverter.Parse(source).ShouldHaveSingleItem().Properties.ShouldBeEmpty();

	[Theory]
	[InlineData("""[{"type":"","values":{"name":"Yoyo"}}]""")]
	[InlineData("""[{"values":{"name":"Yoyo"}}]""")]
	[InlineData("""[null, "WebSite"]""")]
	public void Parse_ItemsWithoutAType_AreLeftOut(string source) =>
		SchemaPropertyValueConverter.Parse(source).ShouldBeEmpty();
}
