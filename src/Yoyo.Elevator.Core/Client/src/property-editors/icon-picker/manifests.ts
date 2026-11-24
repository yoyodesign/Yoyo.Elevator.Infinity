export const manifests: Array<UmbExtensionManifest> = [
	{
		type: "propertyEditorUi",
		alias: "Yoyo.Elevator.PropertyEditorUi.IconPicker",
		name: "Elevator Icon Picker Property Editor UI",
		element: () => import("./icon-picker.element.js"),
		meta: {
			label: "Icon Picker",
			icon: "icon-favorite",
			group: "Elevator",
			propertyEditorSchemaAlias: "Yoyo.Elevator.IconPicker",
			supportsReadOnly: true,
			settings: {
				properties: [
					{
						alias: "spritePath",
						label: "Sprite",
						description:
							"The URL of the SVG sprite to pick icons from: each <symbol> with an id is an icon. Leave empty for the site's /assets/icons.svg.",
						propertyEditorUiAlias: "Umb.PropertyEditorUi.TextBox",
					},
				],
			},
		},
	},
	{
		type: "modal",
		alias: "Yoyo.Elevator.Modal.IconPicker",
		name: "Elevator Icon Picker Modal",
		element: () => import("./icon-picker-modal.element.js"),
	},
];
