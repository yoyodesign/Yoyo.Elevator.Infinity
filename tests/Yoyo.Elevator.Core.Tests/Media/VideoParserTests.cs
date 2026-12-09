using Yoyo.Elevator.Media;

namespace Yoyo.Elevator.Core.Tests.Media;

public class VideoParserTests
{
	/// <summary>Core's providers, in the order its composer registers them.</summary>
	private static readonly VideoParser Parser = new([new VimeoVideoProvider(), new YouTubeVideoProvider()]);

	private static readonly Video YouTube = new(
		"YouTube",
		"dQw4w9WgXcQ",
		"https://www.youtube-nocookie.com/embed/dQw4w9WgXcQ?autoplay=1&enablejsapi=1",
		"https://www.youtube.com/watch?v=dQw4w9WgXcQ",
		"https://i.ytimg.com/vi/dQw4w9WgXcQ/hqdefault.jpg",
		"https://www.youtube.com/embed/dQw4w9WgXcQ",
		"https://i.ytimg.com/vi/dQw4w9WgXcQ/maxresdefault.jpg");

	private static readonly Video Vimeo = new("Vimeo", "76979871", "https://player.vimeo.com/video/76979871?autoplay=1&dnt=1", "https://vimeo.com/76979871");

	[Theory]
	[InlineData("https://www.youtube.com/watch?v=dQw4w9WgXcQ")]
	[InlineData("https://www.youtube.com/watch?v=dQw4w9WgXcQ&t=42s&list=PL123")]
	[InlineData("https://m.youtube.com/watch?v=dQw4w9WgXcQ")]
	[InlineData("https://youtu.be/dQw4w9WgXcQ")]
	[InlineData("https://youtu.be/dQw4w9WgXcQ?si=abc")]
	[InlineData("https://www.youtube.com/shorts/dQw4w9WgXcQ")]
	[InlineData("https://www.youtube.com/live/dQw4w9WgXcQ")]
	[InlineData("https://www.youtube.com/embed/dQw4w9WgXcQ")]
	[InlineData("https://www.youtube-nocookie.com/embed/dQw4w9WgXcQ")]
	[InlineData("youtube.com/watch?v=dQw4w9WgXcQ")]
	[InlineData("  dQw4w9WgXcQ  ")]
	public void Parse_YouTubeLinkOrId_IsTheVideo(string value) =>
		Parser.Parse(value).ShouldBe(YouTube);

	[Theory]
	[InlineData("https://vimeo.com/76979871")]
	[InlineData("https://www.vimeo.com/76979871")]
	[InlineData("https://vimeo.com/channels/staffpicks/76979871")]
	[InlineData("https://player.vimeo.com/video/76979871")]
	[InlineData("vimeo.com/76979871")]
	[InlineData("76979871")]
	public void Parse_VimeoLinkOrId_IsTheVideo(string value) =>
		Parser.Parse(value).ShouldBe(Vimeo);

	[Theory]
	[InlineData("https://vimeo.com/76979871/abcdef1234")]
	[InlineData("https://player.vimeo.com/video/76979871?h=abcdef1234")]
	public void Parse_UnlistedVimeoLink_PassesItsHash(string value) =>
		Parser.Parse(value).ShouldBe(Vimeo with
		{
			EmbedUrl = "https://player.vimeo.com/video/76979871?autoplay=1&dnt=1&h=abcdef1234",
			WatchUrl = "https://vimeo.com/76979871/abcdef1234",
		});

	[Fact]
	public void Parse_ElevenDigitId_IsVimeos() =>
		Parser.Parse("12345678901")?.Provider.ShouldBe("Vimeo");

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("   ")]
	[InlineData("https://example.com/watch?v=dQw4w9WgXcQ")]
	[InlineData("https://notyoutube.com/watch?v=dQw4w9WgXcQ")]
	[InlineData("https://www.youtube.com/")]
	[InlineData("https://www.youtube.com/watch?v=short")]
	[InlineData("https://www.youtube.com/@channel")]
	[InlineData("https://vimeo.com/about")]
	[InlineData("not a video")]
	public void Parse_AnythingElse_IsNull(string? value) =>
		Parser.Parse(value).ShouldBeNull();

	[Fact]
	public void Parse_SitesOwnProvider_FindsItsVideos()
	{
		var parser = new VideoParser([new VimeoVideoProvider(), new YouTubeVideoProvider(), new ExampleVideoProvider()]);

		parser.Parse("https://videos.example.com/abc")?.Id.ShouldBe("abc");
		parser.Parse("https://youtu.be/dQw4w9WgXcQ").ShouldBe(YouTube);
	}

	[Fact]
	public void Providers_AreTheirNamesInTheOrderTheyreAsked() =>
		Parser.Providers.ShouldBe(["Vimeo", "YouTube"]);

	private sealed class ExampleVideoProvider : IVideoProvider
	{
		public string Name => "Example";

		public Video? Parse(string value, Uri? uri) =>
			uri?.Host == "videos.example.com" ? new("Example", uri.AbsolutePath.Trim('/'), $"https://videos.example.com/embed{uri.AbsolutePath}", uri.ToString()) : null;
	}
}
