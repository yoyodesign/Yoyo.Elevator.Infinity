import { UMB_BLOCK_ENTRY_CONTEXT } from "@umbraco-cms/backoffice/block";
import { UMB_DOCUMENT_WORKSPACE_CONTEXT } from "@umbraco-cms/backoffice/document";
import { loadManifestPlainJs } from "@umbraco-cms/backoffice/extension-api";
import { umbExtensionsRegistry } from "@umbraco-cms/backoffice/extension-registry";
import { customElement, html, nothing, state } from "@umbraco-cms/backoffice/external/lit";
import { UmbLitElement } from "@umbraco-cms/backoffice/lit-element";
import { UMB_UFM_RENDER_CONTEXT } from "@umbraco-cms/backoffice/ufm";
import { previewByConvention } from "./conventions.js";

/**
 * A block's label: the name of its element type, and a preview of its content, e.g. "Page Heading: Welcome".
 * The preview comes from the conventions, which `elevatorComponentLabel` extensions can override.
 */
@customElement("ufm-elevator-component")
export class UfmElevatorComponentElement extends UmbLitElement {
	@state()
	private _name = "";

	@state()
	private _preview?: string;

	#alias = "";
	#component: Record<string, unknown> = {};
	#pageName?: string;
	#update = 0;

	constructor() {
		super();

		this.consumeContext(UMB_BLOCK_ENTRY_CONTEXT, (context) => {
			this.observe(context?.contentElementTypeName, (name) => (this._name = name ?? ""), "observeName");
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

	async #updatePreview() {
		const update = ++this.#update;
		let preview = previewByConvention(this.#component);

		for (const manifest of umbExtensionsRegistry.getByType("elevatorComponentLabel")) {
			const module = await loadManifestPlainJs(manifest.js);
			preview =
				module?.default({ alias: this.#alias, component: this.#component, pageName: this.#pageName, preview }) ?? preview;
		}

		// A newer update started while the overrides loaded, so this one is out of date.
		if (update !== this.#update) return;
		this._preview = preview;
	}

	override render() {
		return html`${this._name}${this._preview ? html`: ${this._preview}` : nothing}`;
	}
}

declare global {
	interface HTMLElementTagNameMap {
		"ufm-elevator-component": UfmElevatorComponentElement;
	}
}
