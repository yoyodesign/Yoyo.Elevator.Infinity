import { UmbModalToken } from "@umbraco-cms/backoffice/modal";
import type { ManifestElevatorSchemaType } from "./schema-type.extension.js";

export type ElevatorSchemaItemModalData = {
	/** The item's schema type, whose properties the modal edits. */
	type: ManifestElevatorSchemaType;
	/** True when the item is being added, so it's only kept if the editor submits. */
	isNew: boolean;
	readonly: boolean;
};

export type ElevatorSchemaItemModalValue = {
	/** The schema.org property values, by name. */
	values: Record<string, unknown>;
};

export const ELEVATOR_SCHEMA_ITEM_MODAL = new UmbModalToken<ElevatorSchemaItemModalData, ElevatorSchemaItemModalValue>(
	"Yoyo.Elevator.Modal.SchemaItem",
	{ modal: { type: "sidebar", size: "medium" } },
);
