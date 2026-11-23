import { css, customElement, html, repeat, state } from "@umbraco-cms/backoffice/external/lit";
import type { UUIInputElement } from "@umbraco-cms/backoffice/external/uui";
import { umbFocus } from "@umbraco-cms/backoffice/lit-element";
import { UmbModalBaseElement } from "@umbraco-cms/backoffice/modal";
import { iconCardStyles, iconPreview } from "./icon-card.js";
import type { YoyoIconPickerModalData, YoyoIconPickerModalValue } from "./icon-picker-modal.token.js";

/** Each sprite's symbol ids, fetched once per backoffice session. */
const sprites = new Map<string, Promise<string[]>>();

function loadSymbols(spritePath: string): Promise<string[]> {
	let symbols = sprites.get(spritePath);
	if (!symbols) {
		symbols = fetch(spritePath)
			.then((response) => {
				if (!response.ok) throw new Error(`${response.status} ${response.statusText}`);
				return response.text();
			})
			.then((svg) =>
				Array.from(new DOMParser().parseFromString(svg, "image/svg+xml").querySelectorAll("symbol[id]"), (symbol) => symbol.id),
			);
		// Forget failures, so the next open tries again.
		symbols.catch(() => sprites.delete(spritePath));
		sprites.set(spritePath, symbols);
	}
	return symbols;
}

@customElement("yoyo-elevator-icon-picker-modal")
export class YoyoElevatorIconPickerModalElement extends UmbModalBaseElement<YoyoIconPickerModalData, YoyoIconPickerModalValue> {
	@state()
	private _symbols?: string[];

	@state()
	private _error?: string;

	@state()
	private _search = "";

	override connectedCallback() {
		super.connectedCallback();
		const spritePath = this.data?.spritePath ?? "";
		loadSymbols(spritePath).then(
			(symbols) => (this._symbols = symbols),
			(error: Error) => (this._error = `Couldn't load the icons from ${spritePath} (${error.message}).`),
		);
	}

	#select(icon: string) {
		this.modalContext?.updateValue({ icon });
	}

	override render() {
		return html`
			<umb-body-layout headline="Choose an icon">
				<uui-box>
					<uui-input
						type="search"
						label="Search icons"
						placeholder="Search icons"
						@input=${(event: Event) => (this._search = String((event.target as UUIInputElement).value ?? "").trim().toLowerCase())}
						${umbFocus()}
					>
						<uui-icon name="search" slot="prepend"></uui-icon>
					</uui-input>
					${this.#renderIcons()}
				</uui-box>
				<uui-button slot="actions" label="Close" @click=${this._rejectModal}></uui-button>
				<uui-button slot="actions" look="primary" color="positive" label="Submit" @click=${this._submitModal}></uui-button>
			</umb-body-layout>
		`;
	}

	#renderIcons() {
		if (this._error) return html`<p class="message">${this._error}</p>`;
		if (!this._symbols) return html`<uui-loader></uui-loader>`;

		const symbols = this._search ? this._symbols.filter((symbol) => symbol.toLowerCase().includes(this._search)) : this._symbols;
		if (symbols.length === 0) return html`<p class="message">No icons found.</p>`;

		// Selectable media cards, like Umbraco's media picker modal.
		const spritePath = this.data?.spritePath ?? "";
		return html`
			<div class="cards">
				${repeat(
					symbols,
					(symbol) => symbol,
					(symbol) => html`
						<uui-card-media
							name=${symbol}
							title=${symbol}
							selectable
							select-only
							?selected=${symbol === this.value?.icon}
							@selected=${() => this.#select(symbol)}
							@deselected=${() => this.#select("")}
						>
							${iconPreview(spritePath, symbol)}
						</uui-card-media>
					`,
				)}
			</div>
		`;
	}

	static override styles = [
		iconCardStyles,
		css`
			uui-input {
				width: 100%;
				margin-bottom: var(--uui-size-space-5);
			}

			uui-input uui-icon {
				padding-left: var(--uui-size-space-3);
			}

			.message {
				margin: 0;
				color: var(--uui-color-text-alt);
			}
		`,
	];
}

export default YoyoElevatorIconPickerModalElement;

declare global {
	interface HTMLElementTagNameMap {
		"yoyo-elevator-icon-picker-modal": YoyoElevatorIconPickerModalElement;
	}
}
