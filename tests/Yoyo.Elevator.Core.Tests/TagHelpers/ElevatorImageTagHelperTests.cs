using Microsoft.AspNetCore.Razor.TagHelpers;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PropertyEditors.ValueConverters;
using Yoyo.Elevator.Media;
using Yoyo.Elevator.TagHelpers;

namespace Yoyo.Elevator.Core.Tests.TagHelpers;

public class ElevatorImageTagHelperTests
{
	/// <summary>Answers its URLs as /image?width=…&amp;height=…&amp;crop=…, its size as given and a square crop called "square".</summary>
	private sealed class TestTagHelper((int, int) size) : ElevatorImageTagHelper
	{
		protected override string? CropUrl(MediaWithCrops media, int width, int? height, string? crop) =>
			$"/image?width={width}&height={height}&crop={crop}";

		protected override (int Width, int Height) Size(MediaWithCrops media) => size;

		protected override (int Width, int Height)? CropSize(MediaWithCrops media, string crop) => crop == "square" ? (500, 500) : null;
	}

	private static MediaWithCrops Media(string? alt = "A view") =>
		new(Stub.Of<IMediaDetails>(("AlternativeText", alt)), Stub.Of<IPublishedValueFallback>(), new ImageCropperValue());

	private static TagHelperOutput Render(
		MediaWithCrops? value,
		(int, int) size,
		string? crop = null,
		string? aspectRatio = null,
		string? sizes = null,
		params TagHelperAttribute[] attributes)
	{
		var context = new TagHelperContext("elevator-image", [.. attributes], new Dictionary<object, object>(), "test");
		var output = new TagHelperOutput(
			"elevator-image",
			[.. attributes],
			(_, _) => Task.FromResult<TagHelperContent>(new DefaultTagHelperContent()));

		new TestTagHelper(size) { Value = value, Crop = crop, AspectRatio = aspectRatio, Sizes = sizes }.Process(context, output);
		return output;
	}

	private static string? Attribute(TagHelperOutput output, string name) => output.Attributes[name]?.Value?.ToString();

	[Fact]
	public void Process_NoMedia_RendersNothing()
	{
		var output = Render(null, (3000, 2000));

		output.TagName.ShouldBeNull();
	}

	[Fact]
	public void Process_LargeImage_OffersEveryWidthAtItsOwnShape()
	{
		var output = Render(Media(), (3000, 2000));

		output.TagName.ShouldBe("img");
		output.TagMode.ShouldBe(TagMode.StartTagOnly);
		Attribute(output, "srcset").ShouldBe(
			"/image?width=400&height=&crop= 400w, /image?width=800&height=&crop= 800w, /image?width=1200&height=&crop= 1200w, " +
			"/image?width=1600&height=&crop= 1600w, /image?width=2400&height=&crop= 2400w");
		Attribute(output, "src").ShouldBe("/image?width=2400&height=&crop=");
		Attribute(output, "width").ShouldBe("2400");
		Attribute(output, "height").ShouldBe("1600");
	}

	[Fact]
	public void Process_SmallImage_IsNeverOfferedWiderThanItsOwn()
	{
		var output = Render(Media(), (600, 400));

		Attribute(output, "srcset").ShouldBe("/image?width=400&height=&crop= 400w, /image?width=600&height=&crop= 600w");
		Attribute(output, "width").ShouldBe("600");
		Attribute(output, "height").ShouldBe("400");
	}

	[Fact]
	public void Process_TinyImage_HasOnlyASource()
	{
		var output = Render(Media(), (300, 200));

		Attribute(output, "src").ShouldBe("/image?width=300&height=&crop=");
		output.Attributes.ContainsName("srcset").ShouldBeFalse();
		output.Attributes.ContainsName("sizes").ShouldBeFalse();
	}

	[Fact]
	public void Process_AspectRatio_CropsEveryWidthToIt()
	{
		var output = Render(Media(), (3000, 3000), aspectRatio: "16/9");

		Attribute(output, "srcset").ShouldStartWith("/image?width=400&height=225&crop= 400w, /image?width=800&height=450&crop= 800w");
		Attribute(output, "width").ShouldBe("2400");
		Attribute(output, "height").ShouldBe("1350");
	}

	[Fact]
	public void Process_Crop_UsesItsShapeAndAlias()
	{
		var output = Render(Media(), (3000, 2000), crop: "square", aspectRatio: "16/9");

		Attribute(output, "srcset").ShouldStartWith("/image?width=400&height=400&crop=square 400w");
		Attribute(output, "height").ShouldBe("2400");
	}

	[Fact]
	public void Process_UnknownCrop_FallsBackToTheAspectRatio()
	{
		var output = Render(Media(), (3000, 2000), crop: "missing", aspectRatio: "1/1");

		Attribute(output, "srcset").ShouldStartWith("/image?width=400&height=400&crop= 400w");
	}

	[Fact]
	public void Process_Media_HasItsAlternativeTextAndLoadsLazily()
	{
		var output = Render(Media(), (3000, 2000));

		Attribute(output, "alt").ShouldBe("A view");
		Attribute(output, "loading").ShouldBe("lazy");
		Attribute(output, "sizes").ShouldBe("auto, 100vw");
	}

	[Fact]
	public void Process_NoAlternativeText_HasAnEmptyAlt()
	{
		var output = Render(Media(alt: null), (3000, 2000));

		Attribute(output, "alt").ShouldBe("");
	}

	[Fact]
	public void Process_OwnAltAndLoading_Win()
	{
		var output = Render(Media(), (3000, 2000), attributes: [new("alt", ""), new("loading", "eager"), new("class", "hero__media")]);

		Attribute(output, "alt").ShouldBe("");
		Attribute(output, "loading").ShouldBe("eager");
		Attribute(output, "sizes").ShouldBe("100vw");
		Attribute(output, "class").ShouldBe("hero__media");
	}

	[Fact]
	public void Process_Sizes_IsUsed()
	{
		var output = Render(Media(), (3000, 2000), sizes: "(min-width: 64rem) 33vw, 100vw");

		Attribute(output, "sizes").ShouldBe("(min-width: 64rem) 33vw, 100vw");
	}
}
