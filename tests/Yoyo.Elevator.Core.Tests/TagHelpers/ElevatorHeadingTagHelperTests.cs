using Microsoft.AspNetCore.Razor.TagHelpers;
using Yoyo.Elevator.PropertyEditors;
using Yoyo.Elevator.TagHelpers;

namespace Yoyo.Elevator.Core.Tests.TagHelpers;

public class ElevatorHeadingTagHelperTests
{
	private static TagHelperOutput Render(Heading? value, params TagHelperAttribute[] attributes)
	{
		var context = new TagHelperContext("elevator-heading", [.. attributes], new Dictionary<object, object>(), "test");
		var output = new TagHelperOutput(
			"elevator-heading",
			[.. attributes],
			(_, _) => Task.FromResult<TagHelperContent>(new DefaultTagHelperContent()));

		new ElevatorHeadingTagHelper { Value = value }.Process(context, output);
		return output;
	}

	[Fact]
	public void Process_Heading_RendersTheElementWithTheText()
	{
		var output = Render(new Heading("Welcome", "h2"));

		output.TagName.ShouldBe("h2");
		output.TagMode.ShouldBe(TagMode.StartTagAndEndTag);
		output.Content.GetContent().ShouldBe("Welcome");
	}

	[Fact]
	public void Process_Attributes_ArePassedThrough()
	{
		var output = Render(new Heading("Welcome", "h3"), new TagHelperAttribute("class", "text-h2 mb-4"), new TagHelperAttribute("id", "intro"));

		output.Attributes["class"].Value.ShouldBe("text-h2 mb-4");
		output.Attributes["id"].Value.ShouldBe("intro");
	}

	[Fact]
	public void Process_Text_IsHtmlEncoded()
	{
		var output = Render(new Heading("<b>Fish</b> & chips", "h1"));

		using var writer = new StringWriter();
		output.Content.WriteTo(writer, System.Text.Encodings.Web.HtmlEncoder.Default);

		writer.ToString().ShouldBe("&lt;b&gt;Fish&lt;/b&gt; &amp; chips");
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("   ")]
	public void Process_NoHeadingOrNoText_RendersNothing(string? text)
	{
		var output = Render(text is null ? null : new Heading(text, "h2"));

		output.TagName.ShouldBeNull();
		output.Content.GetContent().ShouldBeEmpty();
	}
}
