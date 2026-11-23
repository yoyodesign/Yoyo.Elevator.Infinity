using Yoyo.Elevator.PropertyEditors;

namespace Yoyo.Elevator.Core.Tests.PropertyEditors;

public class IconPickerPropertyValueConverterTests
{
	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("  ")]
	public void Parse_NoIcon_ReturnsNull(string? source)
	{
		IconPickerPropertyValueConverter.Parse(source, new IconPickerConfiguration { SpritePath = "/assets/social.svg" }).ShouldBeNull();
	}

	[Fact]
	public void Parse_Icon_UsesTheDataTypesSprite()
	{
		IconPickerPropertyValueConverter.Parse(" arrow-right ", new IconPickerConfiguration { SpritePath = " /assets/social.svg " })
			.ShouldBe(new Icon("arrow-right", "/assets/social.svg"));
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("  ")]
	public void Parse_NoSprite_UsesTheDefaultSprite(string? spritePath)
	{
		IconPickerPropertyValueConverter.Parse("arrow-right", new IconPickerConfiguration { SpritePath = spritePath })
			.ShouldBe(new Icon("arrow-right", IconPickerConfiguration.DefaultSpritePath));
	}

	[Fact]
	public void Parse_NoConfiguration_UsesTheDefaultSprite()
	{
		IconPickerPropertyValueConverter.Parse("arrow-right", null).ShouldBe(new Icon("arrow-right", IconPickerConfiguration.DefaultSpritePath));
	}

	[Fact]
	public void Href_IsTheSpriteAndSymbol()
	{
		new Icon("arrow-right", "/assets/icons.svg").Href.ShouldBe("/assets/icons.svg#arrow-right");
	}
}
