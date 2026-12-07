import type { ManifestDashboard } from "@umbraco-cms/backoffice/dashboard";

const dashboard: ManifestDashboard = {
	type: "dashboard",
	alias: "Yoyo.Elevator.Dashboard.Redirects",
	name: "Elevator Redirects Dashboard",
	element: () => import("./redirects-dashboard.element.js"),
	weight: 10,
	meta: {
		label: "Redirects",
		pathname: "redirects",
	},
	conditions: [{ alias: "Umb.Condition.SectionAlias", match: "Umb.Section.Content" }],
};

export const manifests: Array<UmbExtensionManifest> = [
	dashboard,
	{
		type: "modal",
		alias: "Yoyo.Elevator.Modal.Redirect",
		name: "Elevator Redirect Modal",
		element: () => import("./redirect-modal.element.js"),
	},
	{
		type: "modal",
		alias: "Yoyo.Elevator.Modal.RedirectImport",
		name: "Elevator Redirect Import Modal",
		element: () => import("./redirect-import-modal.element.js"),
	},
];
