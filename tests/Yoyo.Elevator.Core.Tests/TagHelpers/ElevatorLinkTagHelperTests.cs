using Microsoft.AspNetCore.Razor.TagHelpers;
using Umbraco.Cms.Core.Models;
using Yoyo.Elevator.TagHelpers;

namespace Yoyo.Elevator.Core.Tests.TagHelpers;

public class ElevatorLinkTagHelperTests
{
	private static async Task<TagHelperOutput> Render(Link? value, string? content = null, params TagHelperAttribute[] attributes)
	{
		var context = new TagHelperContext("elevator-link", [.. attributes], new Dictionary<object, object>(), "test");
		var output = new TagHelperOutput(
			"elevator-link",
			[.. attributes],
			(_, _) =>
			{
				var child = new DefaultTagHelperContent();
				child.SetContent(content ?? "");
				return Task.FromResult<TagHelperContent>(child);
			});

		await new ElevatorLinkTagHelper { Value = value }.ProcessAsync(context, output);
		return output;
	}

	private static Link Link(string? url, string? name = "Contact", string? target = null) =>
		new() { Url = url, Name = name, Target = target };

	[Fact]
	public async Task Process_Link_RendersAnAnchorWithItsUrlAndName()
	{
		var output = await Render(Link("/contact"));

		output.TagName.ShouldBe("a");
		output.TagMode.ShouldBe(TagMode.StartTagAndEndTag);
		output.Attributes["href"].Value.ShouldBe("/contact");
		output.Content.GetContent().ShouldBe("Contact");
		output.Attributes.ContainsName("target").ShouldBeFalse();
		output.Attributes.ContainsName("rel").ShouldBeFalse();
	}

	[Fact]
	public async Task Process_TagContent_IsUsedInsteadOfTheName()
	{
		var output = await Render(Link("/contact"), "Get in touch");

		output.Content.GetContent().ShouldBe("");
		(await output.GetChildContentAsync()).GetContent().ShouldBe("Get in touch");
	}

	[Fact]
	public async Task Process_NewTab_AddsTargetAndRel()
	{
		var output = await Render(Link("https://example.com", target: "_blank"));

		output.Attributes["target"].Value.ShouldBe("_blank");
		output.Attributes["rel"].Value.ShouldBe("noopener noreferrer");
	}

	[Fact]
	public async Task Process_OwnRel_IsKept()
	{
		var output = await Render(Link("https://example.com", target: "_blank"), null, new TagHelperAttribute("rel", "nofollow"));

		output.Attributes["rel"].Value.ShouldBe("nofollow");
	}

	[Fact]
	public async Task Process_OtherAttributes_ArePassedThrough()
	{
		var output = await Render(Link("/contact"), null, new TagHelperAttribute("class", "button"));

		output.Attributes["class"].Value.ShouldBe("button");
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("  ")]
	public async Task Process_NoUrl_RendersNothing(string? url)
	{
		var output = await Render(Link(url));

		output.TagName.ShouldBeNull();
		output.Content.GetContent().ShouldBeEmpty();
	}

	[Fact]
	public async Task Process_NoLink_RendersNothing()
	{
		var output = await Render(null);

		output.TagName.ShouldBeNull();
	}
}
