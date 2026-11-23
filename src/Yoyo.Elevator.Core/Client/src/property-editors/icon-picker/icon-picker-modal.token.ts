import { UmbModalToken } from "@umbraco-cms/backoffice/modal";

export type YoyoIconPickerModalData = {
	/** The URL of the SVG sprite to pick a symbol from. */
	spritePath: string;
};

export type YoyoIconPickerModalValue = {
	/** The picked symbol's id, or an empty string for none. */
	icon: string;
};

export const YOYO_ICON_PICKER_MODAL = new UmbModalToken<YoyoIconPickerModalData, YoyoIconPickerModalValue>(
	"Yoyo.Elevator.Modal.IconPicker",
	{ modal: { type: "sidebar", size: "medium" } },
);
