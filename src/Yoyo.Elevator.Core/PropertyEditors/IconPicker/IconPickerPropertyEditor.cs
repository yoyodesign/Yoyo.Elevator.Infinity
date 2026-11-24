using Umbraco.Cms.Core.IO;
using Umbraco.Cms.Core.PropertyEditors;

namespace Yoyo.Elevator.PropertyEditors;

/// <summary>
/// The server side of the Elevator Icon Picker property editor. It stores only the symbol's name: the sprite comes from the
/// data type, so moving the sprite doesn't break saved values. The editor UI is
/// <c>Yoyo.Elevator.PropertyEditorUi.IconPicker</c>, in Client/src/property-editors/icon-picker.
/// </summary>
[DataEditor(EditorAlias, ValueType = ValueTypes.String)]
public sealed class IconPickerPropertyEditor : DataEditor
{
	public const string EditorAlias = "Yoyo.Elevator.IconPicker";

	private readonly IIOHelper _ioHelper;

	public IconPickerPropertyEditor(IDataValueEditorFactory dataValueEditorFactory, IIOHelper ioHelper)
		: base(dataValueEditorFactory)
	{
		_ioHelper = ioHelper;
		SupportsReadOnly = true;
	}

	protected override IConfigurationEditor CreateConfigurationEditor() => new IconPickerConfigurationEditor(_ioHelper);
}
