import { manifests as typeManifests } from "./types.js";

export const manifests: Array<UmbExtensionManifest> = [
	{
		type: "propertyEditorUi",
		alias: "Yoyo.Elevator.PropertyEditorUi.Schema",
		name: "Elevator Schema Property Editor UI",
		element: () => import("./schema.element.js"),
		meta: {
			label: "Schema",
			icon: "icon-code",
			group: "Elevator",
			propertyEditorSchemaAlias: "Yoyo.Elevator.Schema",
			supportsReadOnly: true,
		},
	},
	{
		type: "modal",
		alias: "Yoyo.Elevator.Modal.SchemaItem",
		name: "Elevator Schema Item Modal",
		element: () => import("./schema-item-modal.element.js"),
	},
	...typeManifests,
];
