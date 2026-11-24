using Umbraco.Cms.Core.PropertyEditors;
using Yoyo.Elevator.PropertyEditors;

namespace Yoyo.Elevator.Core.Tests.PropertyEditors;

public class HeadingPropertyValueConverterTests
{
	private static readonly HeadingConfiguration H2ToH4DefaultH3 = new() { AllowedElements = ["h2", "h3", "h4"], DefaultElement = "h3" };

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("  ")]
	[InlineData("{}")]
	[InlineData("""{"text":"  ","element":" "}""")]
	[InlineData("{not json")]
	public void Parse_NothingStored_ReturnsNull(string? source)
	{
		HeadingPropertyValueConverter.Parse(source, H2ToH4DefaultH3).ShouldBeNull();
	}

	[Theory]
	[InlineData("""{"text":"","element":"h4"}""")]
	[InlineData("""{"text":"  ","element":"h4"}""")]
	[InlineData("""{"element":"h4"}""")]
	public void Parse_ElementButNoText_KeepsTheElementWithEmptyText(string source)
	{
		var heading = HeadingPropertyValueConverter.Parse(source, H2ToH4DefaultH3);

		heading.ShouldNotBeNull();
		heading.Element.ShouldBe("h4");
		heading.Text.ShouldBeNullOrWhiteSpace();
	}

	[Fact]
	public void Parse_ElementNotAllowedAndNoText_UsesDefaultWithEmptyText()
	{
		HeadingPropertyValueConverter.Parse("""{"text":"","element":"h1"}""", H2ToH4DefaultH3).ShouldBe(new Heading("", "h3"));
	}

	[Theory]
	[InlineData("""{"text":"Hello","element":"h2"}""", true)]
	[InlineData("Hello", true)]
	[InlineData("""{"text":"","element":"h2"}""", false)]
	[InlineData("", false)]
	[InlineData(null, false)]
	public void IsValue_Source_NeedsText(string? source, bool expected)
	{
		new HeadingPropertyValueConverter().IsValue(source, PropertyValueLevel.Source).ShouldBe(expected);
	}

	[Theory]
	[InlineData("Hello", true)]
	[InlineData("", false)]
	public void IsValue_Object_NeedsText(string text, bool expected)
	{
		new HeadingPropertyValueConverter().IsValue(new Heading(text, "h2"), PropertyValueLevel.Inter).ShouldBe(expected);
	}

	[Fact]
	public void Parse_AllowedElement_KeepsIt()
	{
		HeadingPropertyValueConverter.Parse("""{"text":"Hello","element":"h4"}""", H2ToH4DefaultH3)
			.ShouldBe(new Heading("Hello", "h4"));
	}

	[Theory]
	[InlineData("""{"text":"Hello","element":"h1"}""")]
	[InlineData("""{"text":"Hello","element":""}""")]
	[InlineData("""{"text":"Hello"}""")]
	public void Parse_ElementNotAllowedOrMissing_UsesDefault(string source)
	{
		HeadingPropertyValueConverter.Parse(source, H2ToH4DefaultH3).ShouldBe(new Heading("Hello", "h3"));
	}

	[Fact]
	public void Parse_ElementWithDifferentCaseAndSpaces_IsNormalised()
	{
		HeadingPropertyValueConverter.Parse("""{"Text":"Hello","Element":" H2 "}""", H2ToH4DefaultH3)
			.ShouldBe(new Heading("Hello", "h2"));
	}

	[Fact]
	public void Parse_PlainText_IsTheHeadingText()
	{
		HeadingPropertyValueConverter.Parse("Hello", H2ToH4DefaultH3).ShouldBe(new Heading("Hello", "h3"));
	}

	[Fact]
	public void Parse_DefaultNotAllowed_UsesFirstAllowed()
	{
		var configuration = new HeadingConfiguration { AllowedElements = ["h2", "h3"], DefaultElement = "h5" };

		HeadingPropertyValueConverter.Parse("Hello", configuration).ShouldBe(new Heading("Hello", "h2"));
	}

	[Fact]
	public void Parse_NoConfiguration_UsesH1()
	{
		HeadingPropertyValueConverter.Parse("""{"text":"Hello","element":"h2"}""", null).ShouldBe(new Heading("Hello", "h1"));
	}
}
