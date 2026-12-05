import type { ManifestBase } from "@umbraco-cms/backoffice/extension-api";
import type { UmbPropertyEditorConfig } from "@umbraco-cms/backoffice/property-editor";

/** A field of a schema type, edited with any property editor UI. */
export type ElevatorSchemaTypeProperty = {
	/** The schema.org property it sets, e.g. `name` or `sameAs`. It's rendered as is, so it must be the schema.org name. */
	alias: string;
	label: string;
	description?: string;
	propertyEditorUiAlias: string;
	config?: UmbPropertyEditorConfig;
};

/**
 * A schema.org type editors can add with the Elevator Schema property editor. Sites and packages can register more in
 * their own `umbraco-package.json`, or replace one with `overwrites`. Values are rendered by name, so only property
 * editors whose values are plain JSON (text, lists of text) work as they are. A field of items of other types, such as
 * an address, uses the Elevator Schema editor itself (`Yoyo.Elevator.PropertyEditorUi.Schema`), with the types it allows
 * (`types`) and how many (`max`) as its config.
 */
export interface ManifestElevatorSchemaType extends ManifestBase {
	type: "elevatorSchemaType";
	/**
	 * The aliases of schema types this one replaces, e.g. `Yoyo.Elevator.SchemaType.Organization`. Keep their
	 * `schemaType` so items already saved with them can still be edited.
	 */
	overwrites?: string | Array<string>;
	meta: {
		/** The schema.org type, e.g. `Organization`. It's what's stored, so it must not change once used. */
		schemaType: string;
		label: string;
		description?: string;
		icon?: string;
		properties: Array<ElevatorSchemaTypeProperty>;
		/**
		 * True for a type that's only part of others, such as a `PostalAddress`: it's only offered in fields that allow it,
		 * not as an item of its own.
		 */
		nested?: boolean;
	};
}

declare global {
	interface UmbExtensionManifestMap {
		elevatorSchemaType: ManifestElevatorSchemaType;
	}
}
