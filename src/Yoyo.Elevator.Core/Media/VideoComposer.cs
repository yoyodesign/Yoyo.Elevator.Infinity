using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;

namespace Yoyo.Elevator.Media;

/// <summary>
/// <see cref="IVideoParser"/>, with Vimeo's and YouTube's <see cref="IVideoProvider"/>s. Umbraco runs it
/// automatically. A site's own providers are asked after these, which only matters for a bare ID: a link's domain
/// tells them apart.
/// </summary>
public sealed class VideoComposer : IComposer
{
	public void Compose(IUmbracoBuilder builder)
	{
		// Vimeo first, so an ID of 11 digits is Vimeo's rather than YouTube's.
		builder.Services.AddSingleton<IVideoProvider, VimeoVideoProvider>();
		builder.Services.AddSingleton<IVideoProvider, YouTubeVideoProvider>();
		builder.Services.AddSingleton<IVideoParser, VideoParser>();
	}
}
