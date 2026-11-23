using Microsoft.AspNetCore.Razor.TagHelpers;
using Yoyo.Elevator.PropertyEditors;
using Yoyo.Elevator.TagHelpers;

namespace Yoyo.Elevator.Core.Tests.TagHelpers;

public class ElevatorIconTagHelperTests
{
	private static TagHelperOutput Render(Icon? value, string? label = null, params TagHelperAttribute[] attributes)
	{
		var context = new TagHelperContext("elevator-icon", [.. attributes], new Dictionary<object, object>(), "test");
		var output = new TagHelperOutput(
			"elevator-icon",
			[.. attributes],
			(_, _) => Task.FromResult<TagHelperContent>(new DefaultTagHelperContent()));

		new ElevatorIconTagHelper { Value = value, Label = label }.Process(context, output);
		return output;
	}

	[Fact]
	public void Process_Icon_RendersAnSvgUsingTheSymbol()
	{
		var output = Render(new Icon("arrow-right", "/assets/icons.svg"));

		output.TagName.ShouldBe("svg");
		output.TagMode.ShouldBe(TagMode.StartTagAndEndTag);
		output.Content.GetContent().ShouldBe("<use href=\"/assets/icons.svg#arrow-right\"></use>");
	}

	[Fact]
	public void Process_NoLabel_IsHiddenFromScreenReaders()
	{
		var output = Render(new Icon("arrow-right", "/assets/icons.svg"));

		output.Attributes["aria-hidden"].Value.ShouldBe("true");
		output.Attributes.ContainsName("role").ShouldBeFalse();
	}

	[Fact]
	public void Process_Label_IsAnImageWithThatLabel()
	{
		var output = Render(new Icon("linkedin", "/assets/icons.svg"), "LinkedIn");

		output.Attributes["role"].Value.ShouldBe("img");
		output.Attributes["aria-label"].Value.ShouldBe("LinkedIn");
		output.Attributes.ContainsName("aria-hidden").ShouldBeFalse();
	}

	[Fact]
	public void Process_Attributes_ArePassedThrough()
	{
		var output = Render(new Icon("arrow-right", "/assets/icons.svg"), null, new TagHelperAttribute("class", "size-5 text-primary"));

		output.Attributes["class"].Value.ShouldBe("size-5 text-primary");
	}

	[Fact]
	public void Process_Href_IsHtmlEncoded()
	{
		var output = Render(new Icon("a\"b", "/assets/icons.svg"));

		output.Content.GetContent().ShouldBe("<use href=\"/assets/icons.svg#a&quot;b\"></use>");
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("   ")]
	public void Process_NoIconOrNoName_RendersNothing(string? name)
	{
		var output = Render(name is null ? null : new Icon(name, "/assets/icons.svg"));

		output.TagName.ShouldBeNull();
		output.Content.GetContent().ShouldBeEmpty();
	}
}
