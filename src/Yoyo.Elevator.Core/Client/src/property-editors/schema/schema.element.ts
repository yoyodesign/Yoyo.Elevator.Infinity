import { UmbChangeEvent } from "@umbraco-cms/backoffice/event";
import { css, customElement, html, nothing, property, repeat, state } from "@umbraco-cms/backoffice/external/lit";
import { umbExtensionsRegistry } from "@umbraco-cms/backoffice/extension-registry";
import { UmbLitElement } from "@umbraco-cms/backoffice/lit-element";
import { UMB_ITEM_PICKER_MODAL, umbConfirmModal, umbOpenModal } from "@umbraco-cms/backoffice/modal";
import type { UmbPropertyEditorConfigCollection, UmbPropertyEditorUiElement } from "@umbraco-cms/backoffice/property-editor";
import { UmbSorterController } from "@umbraco-cms/backoffice/sorter";
import { ELEVATOR_SCHEMA_ITEM_MODAL } from "./schema-item-modal.token.js";
import type { ManifestElevatorSchemaType } from "./schema-type.extension.js";

/** One item of the stored value. Read on the server by SchemaPropertyValueConverter. */
export type SchemaItemValue = {
	/** The schema.org type, e.g. `Organization`. */
	type: string;
	/** The schema.org property values, by name. */
	values: Record<string, unknown>;
};

/** A rendered item, which the sorter maps back to its item. */
type SchemaItemElement = HTMLElement & { item: SchemaItemValue };

/**
 * Edits a list of schema.org items like a block list: editors add an item of any registered `elevatorSchemaType`, fill
 * in its properties in a sidebar, each with that property's own editor, and drag items to reorder them. A schema type's
 * field of items of other types, such as an address, uses this editor too, with the types it allows (`types`) and how
 * many (`max`) as its config.
 */
@customElement("elevator-schema-property-editor")
export class ElevatorSchemaPropertyEditorElement extends UmbLitElement implements UmbPropertyEditorUiElement {
	// Items aren't saved with keys, so the sorter tells them apart by a symbol for each item object.
	#keys = new WeakMap<SchemaItemValue, symbol>();

	#keyOf(item: SchemaItemValue) {
		let key = this.#keys.get(item);
		if (!key) this.#keys.set(item, (key = Symbol()));
		return key;
	}

	#sorter = new UmbSorterController<SchemaItemValue, SchemaItemElement>(this, {
		getUniqueOfElement: (element) => this.#keyOf(element.item),
		getUniqueOfModel: (item) => this.#keyOf(item),
		itemSelector: ".item",
		onChange: ({ model }) => this.#setValue(model),
	});

	#value?: Array<SchemaItemValue>;

	@property({ attribute: false })
	get value() {
		return this.#value;
	}
	set value(value: Array<SchemaItemValue> | undefined) {
		this.#value = value;
		this.#sorter.setModel(value ?? []);
		this.requestUpdate("value");
	}

	#readonly = false;

	@property({ type: Boolean, reflect: true })
	get readonly() {
		return this.#readonly;
	}
	set readonly(readonly: boolean) {
		this.#readonly = readonly;
		if (readonly) this.#sorter.disable();
		else this.#sorter.enable();
		this.requestUpdate("readonly");
	}

	@state()
	private _types: Array<ManifestElevatorSchemaType> = [];

	/** The schema types editors can add, or every type that isn't only nested in others. */
	@state()
	private _allowed?: Array<string>;

	/** How many items editors can add, or as many as they like. */
	@state()
	private _max?: number;

	@property({ attribute: false })
	set config(config: UmbPropertyEditorConfigCollection | undefined) {
		this._allowed = config?.getValueByAlias<Array<string>>("types");
		this._max = config?.getValueByAlias<number>("max");
	}

	constructor() {
		super();
		this.observe(umbExtensionsRegistry.byType("elevatorSchemaType"), (types) => {
			// The registry doesn't apply `overwrites` itself, so leave out the types others replace.
			const replaced = new Set(types.flatMap((type) => type.overwrites ?? []));
			this._types = types.filter((type) => !replaced.has(type.alias));
		});
	}

	get #addable() {
		return this._types.filter(({ meta }) => (this._allowed?.length ? this._allowed.includes(meta.schemaType) : !meta.nested));
	}

	/** "Add schema", or "Add address" when there's only one type to add. */
	get #addLabel() {
		const types = this.#addable;
		return types.length === 1 ? `Add ${types[0].meta.label.toLowerCase()}` : "Add schema";
	}

	get #canAdd() {
		return !this.readonly && (!this._max || (this.value?.length ?? 0) < this._max);
	}

	#typeOf(item: SchemaItemValue) {
		return this._types.find(({ meta }) => meta.schemaType === item.type);
	}

	#setValue(items: Array<SchemaItemValue>) {
		// No items means no value, so a mandatory property fails validation.
		this.value = items.length ? items : undefined;
		this.dispatchEvent(new UmbChangeEvent());
	}

	/** Opens the item's properties in a sidebar. Resolves with its values when the editor submits. */
	#openItem(type: ManifestElevatorSchemaType, values: Record<string, unknown>, isNew: boolean) {
		return umbOpenModal(this, ELEVATOR_SCHEMA_ITEM_MODAL, {
			data: { type, isNew, readonly: this.readonly },
			value: { values },
		}).then(
			(result) => result.values,
			() => undefined,
		);
	}

	/** Adds an item at the index, or at the end. */
	async #add(index?: number) {
		const types = this.#addable;
		const type = types.length === 1 ? types[0] : await this.#pick(types);
		if (!type) return;

		// Like a block, a new item is only added when the editor creates it, not when they close the sidebar.
		const values = await this.#openItem(type, {}, true);
		if (!values) return;
		const items = [...(this.value ?? [])];
		items.splice(index ?? items.length, 0, { type: type.meta.schemaType, values });
		this.#setValue(items);
	}

	/** Asks which of the types to add. */
	async #pick(types: Array<ManifestElevatorSchemaType>) {
		const picked = await umbOpenModal(this, UMB_ITEM_PICKER_MODAL, {
			data: {
				headline: "Add schema",
				items: types.map(({ meta }) => ({
					label: meta.label,
					description: meta.description,
					icon: meta.icon,
					value: meta.schemaType,
				})),
			},
		}).catch(() => undefined);

		return types.find(({ meta }) => meta.schemaType === picked?.value);
	}

	async #edit(item: SchemaItemValue) {
		const type = this.#typeOf(item);
		if (!type) return;

		const values = await this.#openItem(type, item.values ?? {}, false);
		if (values) this.#setValue((this.value ?? []).map((existing) => (existing === item ? { ...existing, values } : existing)));
	}

	async #remove(item: SchemaItemValue) {
		const confirmed = await umbConfirmModal(this, {
			headline: `Delete ${this.#labelOf(item)}?`,
			content: "Are you sure you want to delete this schema?",
			color: "danger",
			confirmLabel: this.localize.term("general_delete"),
		}).then(
			() => true,
			() => false,
		);

		if (confirmed) this.#setValue((this.value ?? []).filter((existing) => existing !== item));
	}

	/** Like a component's block label: the type, then the item's name, or else the subtype picked, when it has one. */
	#labelOf(item: SchemaItemValue) {
		const label = this.#typeOf(item)?.meta.label ?? item.type;
		const text = (value: unknown) => (typeof value === "string" ? value.trim() : "");
		const name = text(item.values?.name) || text(item.values?.["@type"]);
		return name ? `${label}: ${name}` : label;
	}

	override render() {
		return html`
			${repeat(
				this.value ?? [],
				(item) => item,
				(item, index) => html`${this.#renderInlineAdd(index)}${this.#renderItem(item)}`,
			)}
			${!this.#canAdd
				? nothing
				: html`
						<uui-button-group>
							<uui-button look="placeholder" label=${this.#addLabel} @click=${() => this.#add()}></uui-button>
						</uui-button-group>
					`}
		`;
	}

	// Like a block list's: shown between items on hover, to add one at that position.
	#renderInlineAdd(index: number) {
		if (!this.#canAdd) return nothing;
		return html`<uui-button-inline-create label=${this.#addLabel} @click=${() => this.#add(index)}></uui-button-inline-create>`;
	}

	#renderItem(item: SchemaItemValue) {
		const type = this.#typeOf(item);

		return html`
			<div class="item" .item=${item}>
				<uui-ref-node
					standalone
					name=${this.#labelOf(item)}
					detail=${type ? "" : `There's no "${item.type}" schema type registered, so this can't be edited. It's still rendered.`}
					?readonly=${!type}
					@open=${() => this.#edit(item)}
				>
					<umb-icon slot="icon" name=${type?.meta.icon ?? "icon-code"}></umb-icon>
				</uui-ref-node>
				${this.readonly ? nothing : this.#renderActions(item, !!type)}
			</div>
		`;
	}

	#renderActions(item: SchemaItemValue, canEdit: boolean) {
		return html`
			<uui-action-bar class="actions">
				${canEdit
					? html`
							<uui-button label=${this.localize.term("general_edit")} look="secondary" @click=${() => this.#edit(item)}>
								<uui-icon name="icon-edit"></uui-icon>
							</uui-button>
						`
					: nothing}
				<uui-button label=${this.localize.term("general_delete")} look="secondary" @click=${() => this.#remove(item)}>
					<uui-icon name="icon-remove"></uui-icon>
				</uui-button>
			</uui-action-bar>
		`;
	}

	// The item styles follow Umbraco's umb-block-list-entry: a border and the actions on hover, and a highlighted
	// placeholder while dragging.
	static override styles = css`
		:host {
			display: block;
		}

		.item {
			position: relative;
			display: block;
			margin-bottom: 1px;
			--elevator-schema-actions-opacity: 0;
		}

		.item:hover,
		.item:focus-within {
			--elevator-schema-actions-opacity: 1;
		}

		.item::after {
			content: "";
			position: absolute;
			z-index: 1;
			pointer-events: none;
			inset: 0;
			border: 1px solid transparent;
			border-radius: var(--uui-border-radius);
			transition: border-color 240ms ease-in;
		}

		.item:hover::after {
			border-color: var(--uui-color-interactive-emphasis);
		}

		.item[drag-placeholder]::after {
			border-width: 2px;
			border-color: var(--uui-color-interactive-emphasis);
		}

		.item[drag-placeholder]::before {
			content: "";
			position: absolute;
			pointer-events: none;
			inset: 0;
			border-radius: var(--uui-border-radius);
			background-color: var(--uui-color-interactive-emphasis);
			opacity: 0.12;
		}

		.item[drag-placeholder] > * {
			opacity: 0;
		}

		uui-ref-node {
			min-height: var(--uui-size-16);
		}

		.actions {
			position: absolute;
			top: var(--uui-size-2);
			right: var(--uui-size-2);
			z-index: 1;
			opacity: var(--elevator-schema-actions-opacity);
			transition: opacity 120ms;
		}

		uui-button-group {
			display: grid;
		}
	`;
}

export default ElevatorSchemaPropertyEditorElement;

declare global {
	interface HTMLElementTagNameMap {
		"elevator-schema-property-editor": ElevatorSchemaPropertyEditorElement;
	}
}
