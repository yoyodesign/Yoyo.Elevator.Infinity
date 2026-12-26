using Microsoft.AspNetCore.Razor.TagHelpers;
using Umbraco.Cms.Core.Strings;
using Yoyo.Elevator.TagHelpers;

namespace Yoyo.Elevator.Core.Tests.TagHelpers;

public class ElevatorRichTextTagHelperTests
{
	private static TagHelperOutput Render(string? markup, params TagHelperAttribute[] attributes)
	{
		var context = new TagHelperContext("elevator-rich-text", [.. attributes], new Dictionary<object, object>(), "test");
		var output = new TagHelperOutput(
			"elevator-rich-text",
			[.. attributes],
			(_, _) => Task.FromResult<TagHelperContent>(new DefaultTagHelperContent()));

		new ElevatorRichTextTagHelper { Value = markup is null ? null : new HtmlEncodedString(markup) }.Process(context, output);
		return output;
	}

	[Fact]
	public void Process_Text_RendersTheMarkupUnencodedInADiv()
	{
		var output = Render("<h2>About</h2><p>Hello</p>");

		output.TagName.ShouldBe("div");
		output.TagMode.ShouldBe(TagMode.StartTagAndEndTag);
		output.Attributes["class"].Value.ShouldBe("rich-text");
		output.Content.GetContent().ShouldBe("<h2>About</h2><p>Hello</p>");
	}

	[Fact]
	public void Process_Attributes_ArePassedThroughAndAClassFollowsRichText()
	{
		var output = Render("<p>Hello</p>", new TagHelperAttribute("class", "max-w-prose"), new TagHelperAttribute("id", "intro"));

		output.Attributes["class"].Value.ShouldBe("rich-text max-w-prose");
		output.Attributes["id"].Value.ShouldBe("intro");
	}

	[Fact]
	public void Process_OnlyAnImage_RendersIt() =>
		Render("<p><img src=\"/media/a.jpg\" alt=\"A\"></p>").Content.GetContent().ShouldBe("<p><img src=\"/media/a.jpg\" alt=\"A\"></p>");

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("<p></p>")]
	public void Process_NoTextOrNoWords_RendersNothing(string? markup)
	{
		var output = Render(markup);

		output.TagName.ShouldBeNull();
		output.Content.GetContent().ShouldBeEmpty();
	}
}
