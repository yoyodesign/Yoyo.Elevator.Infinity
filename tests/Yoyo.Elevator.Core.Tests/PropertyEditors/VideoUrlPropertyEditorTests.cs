using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.IO;
using Umbraco.Cms.Core.Models.Validation;
using Umbraco.Cms.Core.PropertyEditors;
using Umbraco.Cms.Core.Serialization;
using Umbraco.Cms.Core.Strings;
using Yoyo.Elevator.Media;
using Yoyo.Elevator.PropertyEditors;

namespace Yoyo.Elevator.Core.Tests.PropertyEditors;

public class VideoUrlPropertyEditorTests
{
	private static readonly VideoParser Parser = new([new VimeoVideoProvider(), new YouTubeVideoProvider()]);

	private static string[] Errors(object? value)
	{
		var editor = new VideoUrlValueEditor(
			Stub.Of<IShortStringHelper>(),
			Stub.Of<IJsonSerializer>(),
			Stub.Of<IIOHelper>(),
			new DataEditorAttribute(VideoUrlPropertyEditor.EditorAlias),
			Parser);

		return Errors(editor, value);
	}

	private static string[] Errors(VideoUrlValueEditor editor, object? value) =>
		editor.Validators
			.SelectMany(validator => validator.Validate(value, ValueTypes.String, null, PropertyValidationContext.Empty()))
			.Select(result => result.ErrorMessage ?? "")
			.ToArray();

	[Theory]
	[InlineData("https://youtu.be/dQw4w9WgXcQ")]
	[InlineData("https://vimeo.com/76979871")]
	public void Validate_LinkToAVideo_IsValid(string value) =>
		Errors(value).ShouldBeEmpty();

	// Whether there must be one is up to the property's Mandatory setting.
	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("  ")]
	public void Validate_NoLink_IsValid(string? value) =>
		Errors(value).ShouldBeEmpty();

	[Theory]
	[InlineData("https://example.com/video")]
	[InlineData("not a video")]
	public void Validate_LinkNoProviderKnows_IsInvalid(string value) =>
		Errors(value).ShouldHaveSingleItem().ShouldBe("Paste a link to a video on Vimeo or YouTube.");

	// Umbraco creates every editor's value editor when it saves any content, so this one has to work without the parser.
	[Fact]
	public void Validate_VideoComposerDisabled_KnowsNoVideos()
	{
		using var services = new ServiceCollection()
			.AddSingleton(Stub.Of<IShortStringHelper>())
			.AddSingleton(Stub.Of<IJsonSerializer>())
			.AddSingleton(Stub.Of<IIOHelper>())
			.BuildServiceProvider();

		var editor = ActivatorUtilities.CreateInstance<VideoUrlValueEditor>(services, new DataEditorAttribute(VideoUrlPropertyEditor.EditorAlias));

		Errors(editor, null).ShouldBeEmpty();
		Errors(editor, "https://vimeo.com/76979871").ShouldHaveSingleItem().ShouldBe("Paste a link to a video on a supported site.");
	}
}
