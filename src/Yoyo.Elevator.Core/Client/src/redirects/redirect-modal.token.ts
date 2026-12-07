import { UmbModalToken } from "@umbraco-cms/backoffice/modal";
import type { ElevatorRedirect } from "./redirects.api.js";

export type ElevatorRedirectModalData = {
	/** The redirect to edit, or nothing to add one. */
	redirect?: ElevatorRedirect;
};

export type ElevatorRedirectModalValue = {
	/** The redirect as it was saved. */
	redirect: ElevatorRedirect;
};

export const ELEVATOR_REDIRECT_MODAL = new UmbModalToken<ElevatorRedirectModalData, ElevatorRedirectModalValue>(
	"Yoyo.Elevator.Modal.Redirect",
	{ modal: { type: "sidebar", size: "medium" } },
);
