import { UMB_BLOCK_ENTRY_CONTEXT } from "@umbraco-cms/backoffice/block";
import { UMB_DOCUMENT_WORKSPACE_CONTEXT } from "@umbraco-cms/backoffice/document";
import { UmbDocumentTypeDetailRepository } from "@umbraco-cms/backoffice/document-type";
import { loadManifestPlainJs } from "@umbraco-cms/backoffice/extension-api";
import { umbExtensionsRegistry } from "@umbraco-cms/backoffice/extension-registry";
import { customElement, html, nothing, state } from "@umbraco-cms/backoffice/external/lit";
import { UmbLitElement } from "@umbraco-cms/backoffice/lit-element";
import { UMB_UFM_RENDER_CONTEXT } from "@umbraco-cms/backoffice/ufm";
import {
	headingLevelByConvention,
	previewByConvention,
	warningByConvention,
	type PreviewLookups,
} from "./conventions.js";

/** The property aliases of an element type, by its key. */
const propertyAliasesByType = new Map<string, Promise<string[]>>();

/**
 * A block's label: the name of its element type, and a preview of its content, e.g. "Page Heading: Welcome (h1)",
 * with the heading's element when it has one. The preview comes from the conventions, which
 * `elevatorComponentLabel` extensions can override. A warning follows it when the component is missing what it
 * needs to show anything, e.g. "Form: <No form selected>".
 */
@customElement("ufm-elevator-component")
export class UfmElevatorComponentElement extends UmbLitElement {
	@state()
	private _name = "";

	@state()
	private _preview?: string;

	@state()
	private _warning?: string;

	@state()
	private _level?: string;

	#alias = "";
	#component: Record<string, unknown> = {};
	#typeKey?: string;
	#pageName?: string;
	#update = 0;

	// Kept per label, so the page name changing as the editor types doesn't ask for the form again each time.
	#formNames = new Map<string, Promise<string | undefined>>();
	#lookups: PreviewLookups = {
		formName: (id) => {
			let name = this.#formNames.get(id);
			if (!name) this.#formNames.set(id, (name = this.#requestFormName(id)));
			return name;
		},
	};

	constructor() {
		super();

		this.consumeContext(UMB_BLOCK_ENTRY_CONTEXT, (context) => {
			this.observe(context?.contentElementTypeName, (name) => (this._name = name ?? ""), "observeName");
			this.observe(
				context?.contentTypeKey,
				(key) => {
					this.#typeKey = key;
					void this.#updatePreview();
				},
				"observeTypeKey",
			);
			this.observe(
				context?.contentElementTypeAlias,
				(alias) => {
					this.#alias = alias ?? "";
					void this.#updatePreview();
				},
				"observeAlias",
			);
		});

		this.consumeContext(UMB_UFM_RENDER_CONTEXT, (context) => {
			this.observe(
				context?.value,
				(value) => {
					this.#component = (value as Record<string, unknown> | undefined) ?? {};
					void this.#updatePreview();
				},
				"observeValue",
			);
		});

		// Only there when the block is on a page, and it follows the name as the editor types it.
		this.consumeContext(UMB_DOCUMENT_WORKSPACE_CONTEXT, (context) => {
			this.observe(
				context?.name(),
				(name) => {
					this.#pageName = name;
					void this.#updatePreview();
				},
				"observePageName",
			);
		});
	}

	async #requestFormName(id: string): Promise<string | undefined> {
		try {
			// Umbraco Forms provides its backoffice module, so it's imported on demand: sites without Forms don't have it.
			const { FormsFormDetailRepository } = await import("@umbraco-forms/backoffice");
			const { data } = await new FormsFormDetailRepository(this).requestByUnique(id);
			return data?.name;
		} catch {
			return undefined;
		}
	}

	/**
	 * The component's values with every property of its element type in them. A block that's never been edited has
	 * no values at all, so without this the conventions couldn't tell it has an `items` or a `form` that's empty.
	 */
	async #withEveryProperty(values: Record<string, unknown>): Promise<Record<string, unknown>> {
		const key = this.#typeKey;
		if (!key) return values;
		let request = propertyAliasesByType.get(key);
		if (!request) {
			// Shared by every label of the type, and forgotten if it fails so the next update tries again.
			request = new UmbDocumentTypeDetailRepository(this).requestByUnique(key).then(({ data }) => {
				if (!data) throw new Error(`No element type ${key}`);
				return data.properties.map((property) => property.alias);
			});
			propertyAliasesByType.set(key, request);
			request.catch(() => propertyAliasesByType.delete(key));
		}
		const aliases = await request.catch(() => []);
		return { ...Object.fromEntries(aliases.map((alias) => [alias, undefined])), ...values };
	}

	async #updatePreview() {
		const update = ++this.#update;
		const component = await this.#withEveryProperty(this.#component);
		let preview = await previewByConvention(component, this.#lookups);

		for (const manifest of umbExtensionsRegistry.getByType("elevatorComponentLabel")) {
			const module = await loadManifestPlainJs(manifest.js);
			preview = module?.default({ alias: this.#alias, component, pageName: this.#pageName, preview }) ?? preview;
		}

		// A newer update started while the overrides loaded, so this one is out of date.
		if (update !== this.#update) return;
		this._preview = preview;
		this._level = headingLevelByConvention(component);
		this._warning = warningByConvention(component, preview);
	}

	override render() {
		const level = this._preview ? this._level : undefined;
		return html`${this._name}${this._preview || this._warning ? ": " : nothing}${this._preview ?? nothing}${level
			? ` (${level})`
			: nothing}${this._warning ? html` <uui-tag color="warning">${this._warning}</uui-tag>` : nothing}`;
	}
}

declare global {
	interface HTMLElementTagNameMap {
		"ufm-elevator-component": UfmElevatorComponentElement;
	}
}
