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

/**
 * Things a label looks up, kept once loaded so a label can use them straight away. A block's editor reads its label
 * a frame after the values change to make its title, which is too soon for anything awaited, so a label works only
 * from what's loaded, and updates again when something it was waiting for arrives.
 */
class Loaded {
	#values = new Map<string, unknown>();
	#requests = new Map<string, Promise<void>>();

	/** The value loaded for the key, or nothing yet: it's requested once, and `onLoaded` is called when it arrives. */
	get<T>(key: string, load: () => Promise<T>, onLoaded: () => void): T | undefined {
		if (this.#values.has(key)) return this.#values.get(key) as T | undefined;
		let request = this.#requests.get(key);
		if (!request) {
			request = load().then(
				(value) => void this.#values.set(key, value),
				() => void this.#values.set(key, undefined),
			);
			this.#requests.set(key, request);
		}
		void request.then(onLoaded);
		return undefined;
	}
}

/** What's the same for every label: an element type's properties, and the site's label overrides. */
const shared = new Loaded();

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

	// Kept per label, so a form's name is looked up again when the page is opened again, in case it was renamed.
	#forms = new Loaded();
	#lookups: PreviewLookups = {
		formName: (id) => this.#forms.get(id, () => this.#requestFormName(id), () => this.#updatePreview()),
	};

	constructor() {
		super();

		this.consumeContext(UMB_BLOCK_ENTRY_CONTEXT, (context) => {
			this.observe(context?.contentElementTypeName, (name) => (this._name = name ?? ""), "observeName");
			this.observe(
				context?.contentTypeKey,
				(key) => {
					this.#typeKey = key;
					this.#updatePreview();
				},
				"observeTypeKey",
			);
			this.observe(
				context?.contentElementTypeAlias,
				(alias) => {
					this.#alias = alias ?? "";
					this.#updatePreview();
				},
				"observeAlias",
			);
		});

		this.consumeContext(UMB_UFM_RENDER_CONTEXT, (context) => {
			this.observe(
				context?.value,
				(value) => {
					this.#component = (value as Record<string, unknown> | undefined) ?? {};
					this.#updatePreview();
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
					this.#updatePreview();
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
	#withEveryProperty(values: Record<string, unknown>): Record<string, unknown> {
		const key = this.#typeKey;
		if (!key) return values;
		const aliases = shared.get(
			`type:${key}`,
			async () => {
				const { data } = await new UmbDocumentTypeDetailRepository(this).requestByUnique(key);
				return data?.properties.map((property) => property.alias) ?? [];
			},
			() => this.#updatePreview(),
		);
		return { ...Object.fromEntries((aliases ?? []).map((alias) => [alias, undefined])), ...values };
	}

	#updatePreview() {
		const component = this.#withEveryProperty(this.#component);
		let preview = previewByConvention(component, this.#lookups);

		for (const manifest of umbExtensionsRegistry.getByType("elevatorComponentLabel")) {
			const module = shared.get(
				`js:${manifest.alias}`,
				() => loadManifestPlainJs(manifest.js),
				() => this.#updatePreview(),
			);
			preview = module?.default({ alias: this.#alias, component, pageName: this.#pageName, preview }) ?? preview;
		}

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
