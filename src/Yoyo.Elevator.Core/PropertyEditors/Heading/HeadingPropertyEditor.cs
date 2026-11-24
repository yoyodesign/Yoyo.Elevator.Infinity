using Umbraco.Cms.Core.IO;
using Umbraco.Cms.Core.PropertyEditors;

namespace Yoyo.Elevator.PropertyEditors;

/// <summary>
/// The server side of the Elevator Heading property editor. The editor UI is
/// <c>Yoyo.Elevator.PropertyEditorUi.Heading</c>, in Client/src/property-editors/heading.
/// </summary>
[DataEditor(EditorAlias, ValueType = ValueTypes.Json)]
public sealed class HeadingPropertyEditor : DataEditor
{
	public const string EditorAlias = "Yoyo.Elevator.Heading";

	private readonly IIOHelper _ioHelper;

	public HeadingPropertyEditor(IDataValueEditorFactory dataValueEditorFactory, IIOHelper ioHelper)
		: base(dataValueEditorFactory)
	{
		_ioHelper = ioHelper;
		SupportsReadOnly = true;
	}

	protected override IConfigurationEditor CreateConfigurationEditor() => new HeadingConfigurationEditor(_ioHelper);
}
