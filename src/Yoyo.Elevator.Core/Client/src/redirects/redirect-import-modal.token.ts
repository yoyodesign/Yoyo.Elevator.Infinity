import { UmbModalToken } from "@umbraco-cms/backoffice/modal";
import type { ElevatorRedirectImport } from "./redirects.api.js";

export type ElevatorRedirectImportModalValue = {
	/** What the import did. */
	import: ElevatorRedirectImport;
};

export const ELEVATOR_REDIRECT_IMPORT_MODAL = new UmbModalToken<never, ElevatorRedirectImportModalValue>("Yoyo.Elevator.Modal.RedirectImport", {
	modal: { type: "sidebar", size: "large" },
});
