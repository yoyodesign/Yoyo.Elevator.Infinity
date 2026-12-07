import { html } from "@umbraco-cms/backoffice/external/lit";
import type { ElevatorRedirect } from "./redirects.api.js";

/** The redirect's type, 301 or 302, as a tag. */
export const typeTag = (redirect: ElevatorRedirect) =>
	redirect.permanent
		? html`<uui-tag look="primary" color="positive" title="Permanent">301</uui-tag>`
		: html`<uui-tag look="primary" color="warning" title="Temporary">302</uui-tag>`;
