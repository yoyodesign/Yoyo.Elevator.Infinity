using Microsoft.AspNetCore.Razor.TagHelpers;
using Umbraco.Cms.Core.Models.Blocks;
using Umbraco.Cms.Core.Models.PublishedContent;
using Yoyo.Elevator.TagHelpers;

namespace Yoyo.Elevator.Core.Tests.TagHelpers;

public class ElevatorComponentTagHelperTests
{
	private static readonly Guid Key = Guid.Parse("3f2b8c1d-5a4e-4c7b-9d6f-0e1a2b3c4d5e");

	/// <summary>A block of the given element type. <paramref name="anchor"/> null means the settings have no anchor.</summary>
	private static BlockListItem Block(string alias, string? anchor = null, bool settings = true)
	{
		var type = Stub.Of<IPublishedContentType>(("Alias", alias));
		var content = Stub.Of<IPublishedElement>(("Key", Key), ("ContentType", type));
		var anchorProperty = anchor is null ? null : Stub.Of<IPublishedProperty>((method, _) => method.Name == "GetValue" ? anchor : null);
		var settingsElement = settings
			? Stub.Of<IPublishedElement>((method, args) => method.Name == "GetProperty" && args?[0] as string == "anchor" ? anchorProperty : null)
			: null;
		return new BlockListItem(Key, content, null, settingsElement);
	}

	private static TagHelperOutput Render(BlockListItem? item, params TagHelperAttribute[] attributes)
	{
		var context = new TagHelperContext("elevator-component", [.. attributes], new Dictionary<object, object>(), "test");
		var output = new TagHelperOutput(
			"elevator-component",
			[.. attributes],
			(_, _) => Task.FromResult<TagHelperContent>(new DefaultTagHelperContent()));

		new ElevatorComponentTagHelper { Value = item }.Process(context, output);
		return output;
	}

	[Fact]
	public void Process_Component_RendersASectionWithAnIdAndClasses()
	{
		var output = Render(Block("pageHeadingComponent"));

		output.TagName.ShouldBe("section");
		output.TagMode.ShouldBe(TagMode.StartTagAndEndTag);
		output.Attributes["id"].Value.ShouldBe("component-3f2b8c1d5a4e4c7b9d6f0e1a2b3c4d5e");
		output.Attributes["class"].Value.ShouldBe("component component-page-heading");
	}

	[Theory]
	[InlineData("pageHeadingComponent", "page-heading")]
	[InlineData("formComponent", "form")]
	[InlineData("gallery", "gallery")]
	[InlineData("heroBanner", "hero-banner")]
	public void Process_Alias_BecomesAKebabCaseClassWithoutTheComponentSuffix(string alias, string expected)
	{
		Render(Block(alias)).Attributes["class"].Value.ShouldBe($"component component-{expected}");
	}

	[Fact]
	public void Process_Anchor_RendersAnAnchorFirst()
	{
		Render(Block("formComponent", anchor: "contact")).PreContent.GetContent()
			.ShouldBe("<a class=\"anchor\" id=\"contact\"></a>");
	}

	[Fact]
	public void Process_Anchor_IsTrimmedAndHtmlEncoded()
	{
		Render(Block("formComponent", anchor: " a\"b ")).PreContent.GetContent()
			.ShouldBe("<a class=\"anchor\" id=\"a&quot;b\"></a>");
	}

	[Theory]
	[InlineData(null, true)]
	[InlineData(null, false)]
	[InlineData("", true)]
	[InlineData("   ", true)]
	public void Process_NoAnchor_RendersNoAnchor(string? anchor, bool settings)
	{
		Render(Block("formComponent", anchor, settings)).PreContent.GetContent().ShouldBeEmpty();
	}

	[Fact]
	public void Process_OtherAttributes_ArePassedThroughAndClassesAreAddedAfterElevators()
	{
		var output = Render(
			Block("formComponent"),
			new TagHelperAttribute("class", "bg-brand py-12"),
			new TagHelperAttribute("data-theme", "dark"));

		output.Attributes["class"].Value.ShouldBe("component component-form bg-brand py-12");
		output.Attributes["data-theme"].Value.ShouldBe("dark");
	}

	[Fact]
	public void Process_Id_CanBeSetByTheView()
	{
		Render(Block("formComponent"), new TagHelperAttribute("id", "hero")).Attributes["id"].Value.ShouldBe("hero");
	}

	[Fact]
	public void Process_NoItem_RendersNothing()
	{
		var output = Render(null);

		output.TagName.ShouldBeNull();
		output.Content.GetContent().ShouldBeEmpty();
	}
}
