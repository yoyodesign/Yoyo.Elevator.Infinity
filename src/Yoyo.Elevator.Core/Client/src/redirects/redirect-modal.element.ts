import { css, customElement, html, nothing, state } from "@umbraco-cms/backoffice/external/lit";
import { UmbModalBaseElement, umbOpenModal } from "@umbraco-cms/backoffice/modal";
import { UMB_LINK_PICKER_MODAL, type UmbLinkPickerLink } from "@umbraco-cms/backoffice/multi-url-picker";
import { tryExecute, type UmbApiError } from "@umbraco-cms/backoffice/resources";
import type { ElevatorRedirectModalData, ElevatorRedirectModalValue } from "./redirect-modal.token.js";
import { saveRedirect, type ElevatorRedirect } from "./redirects.api.js";

const empty: ElevatorRedirect = {
	key: "",
	originalUrl: "",
	isRegex: false,
	matchQueryString: false,
	excludeQueryString: false,
	targetType: "Content",
	targetKey: null,
	targetUrl: null,
	permanent: true,
};

/** Adds or edits a redirect in a sidebar, saving it itself, so a problem can be fixed without losing the form. */
@customElement("elevator-redirect-modal")
export class ElevatorRedirectModalElement extends UmbModalBaseElement<ElevatorRedirectModalData, ElevatorRedirectModalValue> {
	@state() private _redirect = empty;
	@state() private _problem?: string;
	@state() private _saving = false;

	override connectedCallback() {
		super.connectedCallback();
		this._redirect = { ...empty, ...this.data?.redirect };
	}

	#set(changes: Partial<ElevatorRedirect>) {
		this._redirect = { ...this._redirect, ...changes };
	}

	async #save() {
		this._saving = true;
		const { data, error } = await tryExecute(this, saveRedirect(this._redirect), { disableNotifications: true });
		this._saving = false;
		if (error || !data) {
			this._problem = (error as UmbApiError)?.problemDetails?.detail ?? "The redirect couldn't be saved.";
			return;
		}

		this.modalContext?.setValue({ redirect: data });
		this._submitModal();
	}

	/** The page, media item or URL to redirect to, as Umbraco's link picker has it. */
	#link(): UmbLinkPickerLink | undefined {
		const { targetType, targetKey, targetUrl } = this._redirect;
		if (targetType === "Url") return targetUrl ? { type: "external", url: targetUrl } : undefined;
		if (!targetKey) return undefined;
		return targetType === "Content" ? { type: "document", unique: targetKey, icon: "icon-document" } : { type: "media", unique: targetKey, icon: "icon-picture" };
	}

	/** Picks what to redirect to with Umbraco's link picker, without its anchor and new window settings, which a redirect can't use. */
	async #pick() {
		const link = this.#link();
		const value = await umbOpenModal(this, UMB_LINK_PICKER_MODAL, {
			data: { config: { hideAnchor: true, hideTarget: true }, index: null, isNew: !link },
			value: { link: link ?? {} },
		}).catch(() => undefined);
		if (!value) return;

		const { type, unique, url } = value.link;
		if (type === "external") this.#set({ targetType: "Url", targetKey: null, targetUrl: url ?? null });
		else this.#set({ targetType: type === "media" ? "Media" : "Content", targetKey: unique ?? null, targetUrl: null });
	}

	#target() {
		const link = this.#link();
		if (!link) return html`<uui-button look="placeholder" label=${this.localize.term("general_choose")} @click=${this.#pick}></uui-button>`;

		const actions = html`
			<uui-action-bar slot="actions">
				<uui-button label=${this.localize.term("general_edit")} @click=${this.#pick}></uui-button>
				<uui-button label=${this.localize.term("general_remove")} @click=${() => this.#set({ targetKey: null, targetUrl: null })}></uui-button>
			</uui-action-bar>
		`;
		switch (link.type) {
			case "document":
				return html`<umb-link-picker-document-ref .link=${link} standalone>${actions}</umb-link-picker-document-ref>`;
			case "media":
				return html`<umb-link-picker-media-ref .link=${link} standalone>${actions}</umb-link-picker-media-ref>`;
			default:
				return html`<umb-link-picker-link-ref .link=${link} standalone>${actions}</umb-link-picker-link-ref>`;
		}
	}

	override render() {
		const redirect = this._redirect;
		const isNew = !redirect.key;

		return html`
			<umb-body-layout headline=${isNew ? "Add redirect" : "Edit redirect"}>
				<uui-box>
					<umb-property-layout label="Original URL" description="A path on this site, e.g. /old-page, or the old site's full URL. Letter case and a trailing slash don't matter.">
						<uui-input
							slot="editor"
							label="Original URL"
							.value=${redirect.originalUrl}
							@input=${(event: InputEvent) => this.#set({ originalUrl: (event.target as HTMLInputElement).value })}
						></uui-input>
					</umb-property-layout>
					<umb-property-layout label="Regular expression" description="Treat the original URL as a regular expression matched against the path, e.g. ^/old-news/(.*)$. A URL to redirect to can use its groups, e.g. /news/$1/.">
						<uui-toggle slot="editor" label="Regular expression" .checked=${redirect.isRegex} @change=${(event: Event) => this.#set({ isRegex: (event.target as HTMLInputElement).checked })}></uui-toggle>
					</umb-property-layout>
					<umb-property-layout label="Match the query string" description="Only redirect when the query string is the original URL's, e.g. /page?id=1. Otherwise it's ignored.">
						<uui-toggle slot="editor" label="Match the query string" .checked=${redirect.matchQueryString} @change=${(event: Event) => this.#set({ matchQueryString: (event.target as HTMLInputElement).checked })}></uui-toggle>
					</umb-property-layout>
					<umb-property-layout label="Exclude the query string" description="Leave the visitor's query string off the URL they're redirected to. Otherwise it's added, so UTM parameters still attribute the visit.">
						<uui-toggle slot="editor" label="Exclude the query string" .checked=${redirect.excludeQueryString} @change=${(event: Event) => this.#set({ excludeQueryString: (event.target as HTMLInputElement).checked })}></uui-toggle>
					</umb-property-layout>
					<umb-property-layout label="Redirect to" description="A page, a media item, or a URL on this site or another. A page or media item keeps working when it's renamed or moved.">
						<div slot="editor">${this.#target()}</div>
					</umb-property-layout>
					<umb-property-layout label="Type" description="Permanent, unless the original URL will be back.">
						<uui-radio-group
							slot="editor"
							.value=${redirect.permanent ? "301" : "302"}
							@change=${(event: Event) => this.#set({ permanent: (event.target as HTMLInputElement).value === "301" })}
						>
							<uui-radio value="301" label="Permanent (301)"></uui-radio>
							<uui-radio value="302" label="Temporary (302)"></uui-radio>
						</uui-radio-group>
					</umb-property-layout>
				</uui-box>
				${this._problem ? html`<p class="problem" role="alert">${this._problem}</p>` : nothing}
				<uui-button slot="actions" label=${this.localize.term("general_close")} @click=${this._rejectModal}></uui-button>
				<uui-button
					slot="actions"
					look="primary"
					color="positive"
					label=${this.localize.term(isNew ? "general_create" : "buttons_save")}
					.state=${this._saving ? "waiting" : undefined}
					@click=${this.#save}
				></uui-button>
			</umb-body-layout>
		`;
	}

	static override styles = css`
		uui-input,
		uui-button[look="placeholder"] {
			width: 100%;
		}

		uui-radio-group {
			display: flex;
			gap: var(--uui-size-space-5);
			margin-bottom: var(--uui-size-space-3);
		}

		.problem {
			color: var(--uui-color-danger);
		}
	`;
}

export default ElevatorRedirectModalElement;

declare global {
	interface HTMLElementTagNameMap {
		"elevator-redirect-modal": ElevatorRedirectModalElement;
	}
}
