using Yoyo.Elevator.PropertyEditors;

namespace Yoyo.Elevator.Core.Tests.PropertyEditors;

public class HeadingPropertyValueConverterTests
{
	private static readonly HeadingConfiguration H2ToH4DefaultH3 = new() { AllowedElements = ["h2", "h3", "h4"], DefaultElement = "h3" };

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("  ")]
	[InlineData("""{"text":"","element":"h2"}""")]
	[InlineData("""{"text":"  ","element":"h2"}""")]
	[InlineData("""{"element":"h2"}""")]
	[InlineData("{not json")]
	public void Parse_NoText_ReturnsNull(string? source)
	{
		HeadingPropertyValueConverter.Parse(source, H2ToH4DefaultH3).ShouldBeNull();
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
