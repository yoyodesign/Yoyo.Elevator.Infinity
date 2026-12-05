import { customElement, html, nothing } from "@umbraco-cms/backoffice/external/lit";
import { UmbModalBaseElement } from "@umbraco-cms/backoffice/modal";
import type { UmbPropertyDatasetElement } from "@umbraco-cms/backoffice/property";
import type { ElevatorSchemaItemModalData, ElevatorSchemaItemModalValue } from "./schema-item-modal.token.js";

/** Edits one schema item's properties in a sidebar, like a block's workspace. */
@customElement("elevator-schema-item-modal")
export class ElevatorSchemaItemModalElement extends UmbModalBaseElement<
	ElevatorSchemaItemModalData,
	ElevatorSchemaItemModalValue
> {
	#onChange(event: Event) {
		const values = Object.fromEntries(
			(event.target as UmbPropertyDatasetElement).value.map(({ alias, value }) => [alias, value]),
		);
		this.modalContext?.updateValue({ values });
	}

	override render() {
		if (!this.data) return nothing;
		const { type, isNew, readonly } = this.data;
		const dataset = Object.entries(this.value?.values ?? {}).map(([alias, value]) => ({ alias, value }));

		return html`
			<umb-body-layout headline=${`${isNew ? "Add" : "Edit"} ${type.meta.label}`}>
				<uui-box>
					<umb-property-dataset .value=${dataset} @change=${this.#onChange}>
						${type.meta.properties.map(
							(property) => html`
								<umb-property
									alias=${property.alias}
									label=${property.label}
									description=${property.description ?? ""}
									property-editor-ui-alias=${property.propertyEditorUiAlias}
									.config=${property.config}
									?readonly=${readonly}
								></umb-property>
							`,
						)}
					</umb-property-dataset>
				</uui-box>
				<uui-button slot="actions" label=${this.localize.term("general_close")} @click=${this._rejectModal}></uui-button>
				${readonly
					? nothing
					: html`
							<uui-button
								slot="actions"
								look="primary"
								color="positive"
								label=${this.localize.term(isNew ? "general_create" : "general_update")}
								@click=${this._submitModal}
							></uui-button>
						`}
			</umb-body-layout>
		`;
	}
}

export default ElevatorSchemaItemModalElement;

declare global {
	interface HTMLElementTagNameMap {
		"elevator-schema-item-modal": ElevatorSchemaItemModalElement;
	}
}
