import { umbExtensionsRegistry, type UmbExtensionManifestKind } from "@umbraco-cms/backoffice/extension-registry";
import { firstValueFrom } from "@umbraco-cms/backoffice/external/rxjs";

/**
 * The menu element of Umbraco's own style menu, so ours looks and behaves the same. Umbraco doesn't export it, and
 * its path isn't ours to depend on, so it's asked for from the kind that uses it.
 */
async function umbracoMenuElement() {
	const kinds = await firstValueFrom(umbExtensionsRegistry.kinds);
	const loader = (kinds.find((kind) => kind.matchKind === "styleMenu")?.manifest as { element?: () => Promise<{ default: unknown }> } | undefined)?.element;
	return loader!();
}

export const manifests: Array<UmbExtensionManifest | UmbExtensionManifestKind> = [
	{
		// A toolbar menu of styles, `kind: "elevatorStyleMenu"`, which sites declare in their own package with the
		// `items` they want: see "Rich text styles" in the template's README.
		type: "kind",
		alias: "Yoyo.Elevator.Kind.TiptapToolbar.StyleMenu",
		matchType: "tiptapToolbarExtension",
		matchKind: "elevatorStyleMenu",
		manifest: {
			api: () => import("./style-menu.api.js"),
			element: umbracoMenuElement,
		} as UmbExtensionManifestKind["manifest"],
	},
];
