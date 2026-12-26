using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PropertyEditors;
using Yoyo.Elevator.Media;
using Yoyo.Elevator.PropertyEditors;

namespace Yoyo.Elevator.Core.Tests.PropertyEditors;

public class VideoUrlPropertyValueConverterTests
{
	private const string Link = "https://vimeo.com/76979871";

	private static object? Convert(VideoUrlPropertyValueConverter converter, string? source) =>
		converter.ConvertSourceToIntermediate(Stub.Of<IPublishedElement>(), Stub.Of<IPublishedPropertyType>(), source, false);

	[Fact]
	public void Convert_LinkToAVideo_IsTheVideo()
	{
		var converter = new VideoUrlPropertyValueConverter(new VideoParser([new VimeoVideoProvider()]));

		Convert(converter, Link).ShouldBeOfType<Video>().Id.ShouldBe("76979871");
		converter.IsValue(Link, PropertyValueLevel.Source).ShouldBe(true);
	}

	// Umbraco creates every converter before it renders any page, so this one failing would take the whole site down.
	[Fact]
	public void Convert_VideoComposerDisabled_IsNothing()
	{
		using var services = new ServiceCollection().AddSingleton<VideoUrlPropertyValueConverter>().BuildServiceProvider();

		var converter = services.GetRequiredService<VideoUrlPropertyValueConverter>();

		Convert(converter, Link).ShouldBeNull();
		converter.IsValue(Link, PropertyValueLevel.Source).ShouldBe(false);
	}
}
