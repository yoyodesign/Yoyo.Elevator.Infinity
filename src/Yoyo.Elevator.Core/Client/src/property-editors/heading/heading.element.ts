import { UmbChangeEvent } from "@umbraco-cms/backoffice/event";
import { css, customElement, html, property, state } from "@umbraco-cms/backoffice/external/lit";
import type { UUIInputElement, UUISelectElement } from "@umbraco-cms/backoffice/external/uui";
import { UmbLitElement } from "@umbraco-cms/backoffice/lit-element";
import type {
	UmbPropertyEditorConfigCollection,
	UmbPropertyEditorUiElement,
} from "@umbraco-cms/backoffice/property-editor";

/** The stored value. Read on the server by HeadingPropertyValueConverter. */
export type HeadingValue = {
	text: string;
	element: string;
};

const FALLBACK_ELEMENT = "h1";

@customElement("yoyo-elevator-heading-property-editor")
export class YoyoElevatorHeadingPropertyEditorElement extends UmbLitElement implements UmbPropertyEditorUiElement {
	@property({ attribute: false })
	value?: HeadingValue;

	@property({ type: Boolean, reflect: true })
	readonly = false;

	@state()
	private _allowedElements: string[] = [FALLBACK_ELEMENT];

	@state()
	private _defaultElement = FALLBACK_ELEMENT;

	@property({ attribute: false })
	set config(config: UmbPropertyEditorConfigCollection | undefined) {
		const allowed = (config?.getValueByAlias<string[]>("allowedElements") ?? [])
			.map((element) => element.trim().toLowerCase())
			.filter(Boolean);
		this._allowedElements = allowed.length > 0 ? allowed : [FALLBACK_ELEMENT];

		const configuredDefault = config?.getValueByAlias<string>("defaultElement")?.trim().toLowerCase();
		this._defaultElement =
			configuredDefault && this._allowedElements.includes(configuredDefault)
				? configuredDefault
				: this._allowedElements[0];
	}

	/** The element to show: the stored one if it's still allowed, otherwise the default. */
	get #element() {
		const element = this.value?.element;
		return element && this._allowedElements.includes(element) ? element : this._defaultElement;
	}

	#setValue(text: string, element: string) {
		// No text and the default element means nothing to keep, so there's no value (and a mandatory heading fails
		// validation). A chosen element is kept without text, so a view can fall back to its own text.
		this.value = text.trim() || element !== this._defaultElement ? { text, element } : undefined;
		this.dispatchEvent(new UmbChangeEvent());
	}

	#onTextInput(event: Event) {
		this.#setValue(String((event.target as UUIInputElement).value ?? ""), this.#element);
	}

	#onElementChange(event: Event) {
		this.#setValue(this.value?.text ?? "", String((event.target as UUISelectElement).value));
	}

	override render() {
		const element = this.#element;

		return html`
			<uui-input
				label="Heading text"
				.value=${this.value?.text ?? ""}
				?readonly=${this.readonly}
				@input=${this.#onTextInput}
			></uui-input>
			<uui-select
				label="Heading element"
				.options=${this._allowedElements.map((value) => ({
					name: value,
					value,
					selected: value === element,
				}))}
				?disabled=${this.readonly || this._allowedElements.length < 2}
				@change=${this.#onElementChange}
			></uui-select>
		`;
	}

	static override styles = css`
		:host {
			display: flex;
			gap: var(--uui-size-space-2);
		}

		uui-input {
			flex: 1 1 auto;
			min-width: 0;
		}

		uui-select {
			flex: 0 0 auto;
			min-width: 5rem;
		}
	`;
}

export default YoyoElevatorHeadingPropertyEditorElement;

declare global {
	interface HTMLElementTagNameMap {
		"yoyo-elevator-heading-property-editor": YoyoElevatorHeadingPropertyEditorElement;
	}
}
