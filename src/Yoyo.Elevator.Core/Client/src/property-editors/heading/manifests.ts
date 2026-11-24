const elements = ["h1", "h2", "h3", "h4", "h5", "h6"];

export const manifests: Array<UmbExtensionManifest> = [
	{
		type: "propertyEditorUi",
		alias: "Yoyo.Elevator.PropertyEditorUi.Heading",
		name: "Elevator Heading Property Editor UI",
		element: () => import("./heading.element.js"),
		meta: {
			label: "Heading",
			icon: "icon-heading-1",
			group: "Elevator",
			propertyEditorSchemaAlias: "Yoyo.Elevator.Heading",
			supportsReadOnly: true,
			settings: {
				properties: [
					{
						alias: "allowedElements",
						label: "Allowed elements",
						description: "The heading levels editors can choose from. Leave empty to allow only h1.",
						propertyEditorUiAlias: "Umb.PropertyEditorUi.CheckBoxList",
						config: [{ alias: "items", value: elements }],
					},
					{
						alias: "defaultElement",
						label: "Default element",
						description: "Used until an editor picks one. Must be an allowed element, otherwise the first allowed element is used.",
						propertyEditorUiAlias: "Umb.PropertyEditorUi.RadioButtonList",
						config: [{ alias: "items", value: elements }],
					},
				],
			},
		},
	},
];
