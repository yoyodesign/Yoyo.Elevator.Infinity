export const manifests: Array<UmbExtensionManifest> = [
	{
		type: "appEntryPoint",
		alias: "Yoyo.Elevator.BackofficeTheme",
		name: "Yoyo Backoffice Theme",
		js: () => import("./backoffice-theme.js"),
	},
];
