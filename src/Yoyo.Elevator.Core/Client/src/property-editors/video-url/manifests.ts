export const manifests: Array<UmbExtensionManifest> = [
	{
		type: "propertyEditorUi",
		alias: "Yoyo.Elevator.PropertyEditorUi.VideoUrl",
		name: "Elevator Video URL Property Editor UI",
		element: () => import("./video-url.element.js"),
		meta: {
			label: "Video URL",
			icon: "icon-tv",
			group: "Elevator",
			propertyEditorSchemaAlias: "Yoyo.Elevator.VideoUrl",
			supportsReadOnly: true,
		},
	},
];
