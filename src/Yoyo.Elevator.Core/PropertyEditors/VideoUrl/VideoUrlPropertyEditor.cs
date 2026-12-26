using System.ComponentModel.DataAnnotations;
using Umbraco.Cms.Core.IO;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.Validation;
using Umbraco.Cms.Core.PropertyEditors;
using Umbraco.Cms.Core.Serialization;
using Umbraco.Cms.Core.Strings;
using Yoyo.Elevator.Media;

namespace Yoyo.Elevator.PropertyEditors;

/// <summary>
/// The server side of the Elevator Video URL property editor: a link to an online video, which only saves when an
/// <see cref="IVideoProvider"/> knows it, so a site's own providers are allowed with no change to the schema. The
/// editor UI is <c>Yoyo.Elevator.PropertyEditorUi.VideoUrl</c>, in Client/src/property-editors/video-url.
/// </summary>
[DataEditor(EditorAlias, ValueType = ValueTypes.String)]
public sealed class VideoUrlPropertyEditor : DataEditor
{
	public const string EditorAlias = "Yoyo.Elevator.VideoUrl";

	public VideoUrlPropertyEditor(IDataValueEditorFactory dataValueEditorFactory)
		: base(dataValueEditorFactory) =>
		SupportsReadOnly = true;

	protected override IDataValueEditor CreateValueEditor() =>
		DataValueEditorFactory.Create<VideoUrlValueEditor>(Attribute!);
}

/// <summary>
/// Validates the link with <see cref="IVideoParser"/>. Umbraco creates this whether or not the site uses the editor, so
/// the parser is optional: a site can disable <see cref="VideoComposer"/>, and then no link is valid.
/// </summary>
public sealed class VideoUrlValueEditor : DataValueEditor
{
	public VideoUrlValueEditor(IShortStringHelper shortStringHelper, IJsonSerializer jsonSerializer, IIOHelper ioHelper, DataEditorAttribute attribute, IVideoParser? videoParser = null)
		: base(shortStringHelper, jsonSerializer, ioHelper, attribute) =>
		Validators.Add(new VideoUrlValidator(videoParser ?? new VideoParser([])));

	private sealed class VideoUrlValidator(IVideoParser videoParser) : IValueValidator
	{
		// An empty value is left to the property's Mandatory setting.
		public IEnumerable<ValidationResult> Validate(object? value, string? valueType, object? dataTypeConfiguration, PropertyValidationContext validationContext) =>
			value is string link && !string.IsNullOrWhiteSpace(link) && videoParser.Parse(link) is null
				? [new ValidationResult($"Paste a link to a video on {Sites(videoParser.Providers)}.", ["value"])]
				: [];

		/// <summary>The platforms in alphabetical order, e.g. "Vimeo or YouTube", or "Vimeo, Wistia or YouTube".</summary>
		private static string Sites(IReadOnlyList<string> names)
		{
			var sorted = names.Order(StringComparer.OrdinalIgnoreCase).ToArray();
			return sorted.Length > 1 ? $"{string.Join(", ", sorted[..^1])} or {sorted[^1]}" : sorted.FirstOrDefault() ?? "a supported site";
		}
	}
}
