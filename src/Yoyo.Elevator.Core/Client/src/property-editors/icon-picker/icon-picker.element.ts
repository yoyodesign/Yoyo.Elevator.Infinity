import { UmbChangeEvent } from "@umbraco-cms/backoffice/event";
import { css, customElement, html, nothing, property, state } from "@umbraco-cms/backoffice/external/lit";
import { UmbLitElement } from "@umbraco-cms/backoffice/lit-element";
import { umbOpenModal } from "@umbraco-cms/backoffice/modal";
import type {
	UmbPropertyEditorConfigCollection,
	UmbPropertyEditorUiElement,
} from "@umbraco-cms/backoffice/property-editor";
import { iconCardStyles, iconPreview } from "./icon-card.js";
import { YOYO_ICON_PICKER_MODAL } from "./icon-picker-modal.token.js";

/** Matches IconPickerConfiguration.DefaultSpritePath on the server. */
const DEFAULT_SPRITE_PATH = "/assets/icons.svg";

/** The stored value is the symbol's id. Read on the server by IconPickerPropertyValueConverter. */
@customElement("yoyo-elevator-icon-picker-property-editor")
export class YoyoElevatorIconPickerPropertyEditorElement extends UmbLitElement implements UmbPropertyEditorUiElement {
	@property()
	value?: string;

	@property({ type: Boolean, reflect: true })
	readonly = false;

	@state()
	private _spritePath = DEFAULT_SPRITE_PATH;

	@property({ attribute: false })
	set config(config: UmbPropertyEditorConfigCollection | undefined) {
		this._spritePath = config?.getValueByAlias<string>("spritePath")?.trim() || DEFAULT_SPRITE_PATH;
	}

	#setValue(icon: string) {
		// No icon means no value, so a mandatory icon fails validation.
		this.value = icon || undefined;
		this.dispatchEvent(new UmbChangeEvent());
	}

	async #choose() {
		const result = await umbOpenModal(this, YOYO_ICON_PICKER_MODAL, {
			data: { spritePath: this._spritePath },
			value: { icon: this.value ?? "" },
		}).catch(() => undefined);

		if (result) this.#setValue(result.icon);
	}

	// Laid out like Umbraco's media picker: a card for the picked icon (click to change), or a "Choose" placeholder.
	override render() {
		return html`<div class="cards">${this.value ? this.#renderCard(this.value) : this.#renderChooseButton()}</div>`;
	}

	#renderCard(icon: string) {
		return html`
			<uui-card-media name=${icon} title=${icon} ?readonly=${this.readonly} @open=${this.#choose}>
				${iconPreview(this._spritePath, icon)}
				${this.readonly
					? nothing
					: html`
							<uui-action-bar slot="actions">
								<uui-button label=${this.localize.term("general_remove")} look="secondary" @click=${() => this.#setValue("")}>
									<uui-icon name="icon-trash"></uui-icon>
								</uui-button>
							</uui-action-bar>
						`}
			</uui-card-media>
		`;
	}

	#renderChooseButton() {
		const label = this.localize.term("general_choose");
		return html`
			<uui-button id="btn-add" look="placeholder" label=${label} ?disabled=${this.readonly} @click=${this.#choose}>
				<uui-icon name="icon-add"></uui-icon>
				${label}
			</uui-button>
		`;
	}

	static override styles = [
		iconCardStyles,
		css`
			#btn-add {
				text-align: center;
				height: 100%;
			}

			#btn-add uui-icon {
				display: block;
				margin: 0 auto;
			}
		`,
	];
}

export default YoyoElevatorIconPickerPropertyEditorElement;

declare global {
	interface HTMLElementTagNameMap {
		"yoyo-elevator-icon-picker-property-editor": YoyoElevatorIconPickerPropertyEditorElement;
	}
}
