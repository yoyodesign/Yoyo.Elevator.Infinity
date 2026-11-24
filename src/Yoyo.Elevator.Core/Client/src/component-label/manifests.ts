export const manifests: Array<UmbExtensionManifest> = [
	{
		type: "ufmComponent",
		alias: "Yoyo.Elevator.Ufm.Component",
		name: "Elevator Component UFM",
		api: () => import("./component-label.ufm.js"),
		meta: { alias: "elevatorComponent" },
	},
];
