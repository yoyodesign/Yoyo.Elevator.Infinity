import { UmbChangeEvent } from "@umbraco-cms/backoffice/event";
import { css, customElement, html, property } from "@umbraco-cms/backoffice/external/lit";
import { UmbLitElement } from "@umbraco-cms/backoffice/lit-element";
import type { UmbPropertyEditorUiElement } from "@umbraco-cms/backoffice/property-editor";
import { UMB_VALIDATION_EMPTY_LOCALIZATION_KEY, UmbFormControlMixin } from "@umbraco-cms/backoffice/validation";

/**
 * A link to an online video. The server checks it with its video providers when it's saved (VideoUrlPropertyEditor)
 * and turns it into a Video for views (VideoUrlPropertyValueConverter). It's a form control, like Umbraco's text box,
 * so a link the server rejects shows its message under the field.
 */
@customElement("elevator-video-url-property-editor")
export class ElevatorVideoUrlPropertyEditorElement
	extends UmbFormControlMixin<string | undefined, typeof UmbLitElement>(UmbLitElement, undefined)
	implements UmbPropertyEditorUiElement
{
	@property({ type: Boolean, reflect: true })
	readonly = false;

	@property({ type: Boolean })
	mandatory?: boolean;

	@property({ type: String })
	mandatoryMessage = UMB_VALIDATION_EMPTY_LOCALIZATION_KEY;

	protected override firstUpdated() {
		this.addFormControlElement(this.shadowRoot!.querySelector("uui-input")!);
	}

	override focus() {
		this.shadowRoot?.querySelector("uui-input")?.focus();
	}

	#onInput(event: InputEvent) {
		// No link means no value, so a mandatory link fails validation.
		this.value = (event.target as HTMLInputElement).value.trim() || undefined;
		this.dispatchEvent(new UmbChangeEvent());
	}

	override render() {
		return html`
			<uui-input
				.inputMode=${"url"}
				label="Video URL"
				placeholder="https://www.youtube.com/watch?v=…"
				.value=${this.value ?? ""}
				.requiredMessage=${this.mandatoryMessage}
				?required=${this.mandatory}
				?readonly=${this.readonly}
				@input=${this.#onInput}
			></uui-input>
		`;
	}

	static override styles = css`
		uui-input {
			width: 100%;
		}
	`;
}

export default ElevatorVideoUrlPropertyEditorElement;

declare global {
	interface HTMLElementTagNameMap {
		"elevator-video-url-property-editor": ElevatorVideoUrlPropertyEditorElement;
	}
}
