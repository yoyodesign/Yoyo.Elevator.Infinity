import type { ManifestPlainJs } from "@umbraco-cms/backoffice/extension-api";

/** What a component label override gets to work with. */
export type ElevatorComponentLabelContext = {
	/** The alias of the component's element type, e.g. `pageHeadingComponent`. */
	alias: string;
	/** The block's property values, by alias. */
	component: Record<string, unknown>;
	/** The name of the page being edited, when there is one. */
	pageName?: string;
	/** What the conventions found (the first of heading, text and items with a value), if anything. */
	preview?: string;
};

/** Returns the preview shown after the component's name, or nothing to keep the one it was given. */
export type ElevatorComponentLabel = (context: ElevatorComponentLabelContext) => string | undefined;

/**
 * Overrides the conventional block label (see `{elevatorComponent:}`) for any component: the module's default export is
 * an {@link ElevatorComponentLabel} that switches on the component's `alias`. Sites and packages register one in their
 * own `umbraco-package.json`. When there are several, each gets the preview the one before it ended up with.
 */
export interface ManifestElevatorComponentLabel extends ManifestPlainJs<{ default: ElevatorComponentLabel }> {
	type: "elevatorComponentLabel";
}

declare global {
	interface UmbExtensionManifestMap {
		elevatorComponentLabel: ManifestElevatorComponentLabel;
	}
}
