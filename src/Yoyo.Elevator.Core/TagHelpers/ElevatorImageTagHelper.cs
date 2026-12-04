using System.Globalization;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.PropertyEditors.ValueConverters;
using Umbraco.Extensions;
using Yoyo.Elevator.Media;

namespace Yoyo.Elevator.TagHelpers;

/// <summary>
/// Renders an image from a Media Picker as a responsive <c>&lt;img&gt;</c>: WebP at several widths in a <c>srcset</c>,
/// so the browser picks the smallest that fills the space it's shown in, never wider than the original. It's cropped
/// to a <see cref="Crop"/> the editor sets in the Media library, or to an <see cref="AspectRatio"/> around the image's
/// focal point, or else kept at its own shape. It gets <c>width</c> and <c>height</c>, so the page doesn't jump as it
/// loads, its Alternative text and <c>loading="lazy"</c>; an <c>alt</c> or <c>loading</c> of your own wins. Any other
/// attributes (class, fetchpriority) are passed through. An SVG is rendered as it is. Renders nothing without media.
/// </summary>
/// <example>
/// <code>&lt;elevator-image value="@Model.Image" aspect-ratio="16/9" class="card__image" /&gt;</code>
/// </example>
[HtmlTargetElement("elevator-image", TagStructure = TagStructure.WithoutEndTag)]
public class ElevatorImageTagHelper : TagHelper
{
	/// <summary>The widths the image is offered at, up to its own.</summary>
	private static readonly int[] Widths = [400, 800, 1200, 1600, 2400];

	/// <summary>The image to render, usually a Media Picker property.</summary>
	public MediaWithCrops? Value { get; set; }

	/// <summary>The alias of an Image Cropper crop, which the editor can adjust in the Media library. Wins over the aspect ratio.</summary>
	public string? Crop { get; set; }

	/// <summary>The shape to crop the image to, around its focal point, as width/height, e.g. <c>16/9</c> or <c>1/1</c>.</summary>
	public string? AspectRatio { get; set; }

	/// <summary>
	/// How wide the image is shown, for the browser to pick a width, e.g. <c>(min-width: 64rem) 33vw, 100vw</c>. By
	/// default, a lazy image's own width (<c>auto</c>) where the browser supports it, otherwise the screen's.
	/// </summary>
	public string? Sizes { get; set; }

	public override void Process(TagHelperContext context, TagHelperOutput output)
	{
		if (Value is null)
		{
			output.SuppressOutput();
			return;
		}

		output.TagName = "img";
		output.TagMode = TagMode.StartTagOnly;

		if (!output.Attributes.ContainsName("alt"))
		{
			output.Attributes.SetAttribute("alt", (Value.Content as IMediaDetails)?.AlternativeText ?? "");
		}

		if (!output.Attributes.ContainsName("loading"))
		{
			output.Attributes.SetAttribute("loading", "lazy");
		}

		var (width, height) = Size(Value);

		// An SVG, or anything else without a width, is shown as it is.
		if (width <= 0)
		{
			output.Attributes.SetAttribute("src", Value.MediaUrl());
			return;
		}

		var crop = Crop is null ? null : CropSize(Value, Crop);
		var ratio = crop is var (cropWidth, cropHeight) ? (double)cropHeight / cropWidth : Ratio(AspectRatio);
		var widths = Widths.Where(w => w < width).Append(Math.Min(width, Widths[^1])).Distinct().ToList();
		int? Height(int w) => ratio is double r ? (int)Math.Round(w * r) : null;
		string? Url(int w) => CropUrl(Value, w, Height(w), crop is null ? null : Crop);

		var largest = widths[^1];
		output.Attributes.SetAttribute("src", Url(largest));
		output.Attributes.SetAttribute("width", largest);
		output.Attributes.SetAttribute("height", Height(largest) ?? (int)Math.Round((double)largest * height / width));

		if (widths.Count > 1)
		{
			var lazy = output.Attributes["loading"]?.Value?.ToString() == "lazy";
			output.Attributes.SetAttribute("srcset", string.Join(", ", widths.Select(w => $"{Url(w)} {w}w")));
			output.Attributes.SetAttribute("sizes", Sizes ?? (lazy ? "auto, 100vw" : "100vw"));
		}
	}

	/// <summary>The image's URL as WebP at a width, and a height when it's cropped, by a named crop when there is one.</summary>
	protected virtual string? CropUrl(MediaWithCrops media, int width, int? height, string? crop) =>
		media.GetCropUrl(width: width, height: height, cropAlias: crop, furtherOptions: "&format=webp");

	/// <summary>The image's own width and height in pixels; 0 when it has none, such as an SVG.</summary>
	protected virtual (int Width, int Height) Size(MediaWithCrops media) =>
		(media.Content.Value<int>(Constants.Conventions.Media.Width), media.Content.Value<int>(Constants.Conventions.Media.Height));

	/// <summary>A named crop's width and height, from the Media Picker's own crops or else the Image Cropper's; null when there's no such crop.</summary>
	protected virtual (int Width, int Height)? CropSize(MediaWithCrops media, string crop) =>
		(media.LocalCrops.GetCrop(crop) ?? media.Content.Value<ImageCropperValue>(Constants.Conventions.Media.File)?.GetCrop(crop))
			is { Width: > 0, Height: > 0 } found ? (found.Width, found.Height) : null;

	/// <summary>Height over width from an aspect ratio such as <c>16/9</c>; null when there's none or it isn't one.</summary>
	private static double? Ratio(string? aspectRatio) =>
		aspectRatio?.Split('/') is [var w, var h] && double.TryParse(w, CultureInfo.InvariantCulture, out var width) && double.TryParse(h, CultureInfo.InvariantCulture, out var height) && width > 0 && height > 0
			? height / width
			: null;
}
