import { UMB_BLOCK_ENTRY_CONTEXT } from "@umbraco-cms/backoffice/block";
import { UMB_DOCUMENT_WORKSPACE_CONTEXT } from "@umbraco-cms/backoffice/document";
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

	async #updatePreview() {
		const update = ++this.#update;
		let preview = await previewByConvention(this.#component, this.#lookups);

		for (const manifest of umbExtensionsRegistry.getByType("elevatorComponentLabel")) {
			const module = await loadManifestPlainJs(manifest.js);
			preview =
				module?.default({ alias: this.#alias, component: this.#component, pageName: this.#pageName, preview }) ?? preview;
		}

		// A newer update started while the overrides loaded, so this one is out of date.
		if (update !== this.#update) return;
		this._preview = preview;
		this._level = headingLevelByConvention(this.#component);
		this._warning = warningByConvention(this.#component);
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
