using Microsoft.AspNetCore.Razor.TagHelpers;
using Yoyo.Elevator.PropertyEditors;
using Yoyo.Elevator.TagHelpers;

namespace Yoyo.Elevator.Core.Tests.TagHelpers;

public class ElevatorHeadingTagHelperTests
{
	private static Task<TagHelperOutput> Render(Heading? value, params TagHelperAttribute[] attributes) => Render(value, null, attributes);

	/// <param name="fallback">The content of the tag, as Razor renders it: already HTML encoded.</param>
	private static async Task<TagHelperOutput> Render(Heading? value, string? fallback, params TagHelperAttribute[] attributes)
	{
		var context = new TagHelperContext("elevator-heading", [.. attributes], new Dictionary<object, object>(), "test");
		var output = new TagHelperOutput(
			"elevator-heading",
			[.. attributes],
			(_, _) =>
			{
				var content = new DefaultTagHelperContent();
				if (fallback is not null)
				{
					content.AppendHtml(fallback);
				}
				return Task.FromResult<TagHelperContent>(content);
			});

		await new ElevatorHeadingTagHelper { Value = value }.ProcessAsync(context, output);
		return output;
	}

	[Fact]
	public async Task Process_Heading_RendersTheElementWithTheText()
	{
		var output = await Render(new Heading("Welcome", "h2"));

		output.TagName.ShouldBe("h2");
		output.TagMode.ShouldBe(TagMode.StartTagAndEndTag);
		output.Content.GetContent().ShouldBe("Welcome");
	}

	[Fact]
	public async Task Process_Attributes_ArePassedThrough()
	{
		var output = await Render(new Heading("Welcome", "h3"), new TagHelperAttribute("class", "text-h2 mb-4"), new TagHelperAttribute("id", "intro"));

		output.Attributes["class"].Value.ShouldBe("text-h2 mb-4");
		output.Attributes["id"].Value.ShouldBe("intro");
	}

	[Fact]
	public async Task Process_Text_IsHtmlEncoded()
	{
		var output = await Render(new Heading("<b>Fish</b> & chips", "h1"));

		using var writer = new StringWriter();
		output.Content.WriteTo(writer, System.Text.Encodings.Web.HtmlEncoder.Default);

		writer.ToString().ShouldBe("&lt;b&gt;Fish&lt;/b&gt; &amp; chips");
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("   ")]
	public async Task Process_NoHeadingOrNoText_RendersNothing(string? text)
	{
		var output = await Render(text is null ? null : new Heading(text, "h2"));

		output.TagName.ShouldBeNull();
		output.Content.GetContent().ShouldBeEmpty();
	}

	[Theory]
	[InlineData("")]
	[InlineData("  ")]
	public async Task Process_HeadingWithoutText_RendersTheContentInTheHeadingsElement(string headingText)
	{
		var output = await Render(new Heading(headingText, "h3"), "Home");

		output.TagName.ShouldBe("h3");
		output.Content.GetContent().ShouldBe("Home");
	}

	[Fact]
	public async Task Process_NoHeading_RendersTheContentInH1()
	{
		var output = await Render(null, "Home");

		output.TagName.ShouldBe("h1");
		output.Content.GetContent().ShouldBe("Home");
	}

	[Fact]
	public async Task Process_HeadingWithText_ReplacesTheContent()
	{
		var output = await Render(new Heading("Welcome", "h2"), "Home");

		output.TagName.ShouldBe("h2");
		output.Content.GetContent().ShouldBe("Welcome");
	}

	[Fact]
	public async Task Process_Content_IsNotEncodedAgain()
	{
		var output = await Render(null, "Fish &amp; chips");

		output.Content.GetContent().ShouldBe("Fish &amp; chips");
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("  ")]
	public async Task Process_NoTextAndNoContent_RendersNothing(string? fallback)
	{
		var output = await Render(new Heading("", "h2"), fallback);

		output.TagName.ShouldBeNull();
	}
}
