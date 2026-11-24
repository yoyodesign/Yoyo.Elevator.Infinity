import { UmbModalToken } from "@umbraco-cms/backoffice/modal";

export type ElevatorIconPickerModalData = {
	/** The URL of the SVG sprite to pick a symbol from. */
	spritePath: string;
};

export type ElevatorIconPickerModalValue = {
	/** The picked symbol's id, or an empty string for none. */
	icon: string;
};

export const ELEVATOR_ICON_PICKER_MODAL = new UmbModalToken<ElevatorIconPickerModalData, ElevatorIconPickerModalValue>(
	"Yoyo.Elevator.Modal.IconPicker",
	{ modal: { type: "sidebar", size: "medium" } },
);
