using Umbraco.Cms.Core.PropertyEditors;

namespace Yoyo.Elevator.PropertyEditors;

/// <summary>
/// The server side of the Elevator Schema property editor: a list of schema.org items, each stored as its type and its
/// property values, e.g. <c>[{"type":"Organization","values":{"name":"Yoyo"}}]</c>. The editor UI is
/// <c>Yoyo.Elevator.PropertyEditorUi.Schema</c>, in Client/src/property-editors/schema, and each type an editor can add is
/// an <c>elevatorSchemaType</c> extension there.
/// </summary>
[DataEditor(EditorAlias, ValueType = ValueTypes.Json)]
public sealed class SchemaPropertyEditor : DataEditor
{
	public const string EditorAlias = "Yoyo.Elevator.Schema";

	public SchemaPropertyEditor(IDataValueEditorFactory dataValueEditorFactory)
		: base(dataValueEditorFactory) =>
		SupportsReadOnly = true;
}
