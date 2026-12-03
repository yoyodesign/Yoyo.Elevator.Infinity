import { UMB_BLOCK_ENTRY_CONTEXT, UMB_BLOCK_MANAGER_CONTEXT, UMB_BLOCK_WORKSPACE_CONTEXT } from "@umbraco-cms/backoffice/block";
import { UMB_DOCUMENT_WORKSPACE_CONTEXT } from "@umbraco-cms/backoffice/document";
import { UmbDocumentTypeDetailRepository } from "@umbraco-cms/backoffice/document-type";
import { loadManifestPlainJs } from "@umbraco-cms/backoffice/extension-api";
import { umbExtensionsRegistry } from "@umbraco-cms/backoffice/extension-registry";
import { customElement, html, nothing, state } from "@umbraco-cms/backoffice/external/lit";
import { UmbLitElement } from "@umbraco-cms/backoffice/lit-element";
import { UmbMediaItemRepository } from "@umbraco-cms/backoffice/media";
import { UMB_UFM_RENDER_CONTEXT } from "@umbraco-cms/backoffice/ufm";
import {
	headingLevelByConvention,
	previewByConvention,
	warningByConvention,
	type PreviewLookups,
} from "./conventions.js";

/** What a label override returns: a string replaces the preview; an object can also replace the warning, with null for none. */
type LabelOverride = string | undefined | { preview?: string; warning?: string | null };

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
 * needs to show anything, e.g. "Form: <No form selected>". In a block list that allows only one element type, such
 * as an Accordion's items, the name says nothing, so it's left out when there's a preview or warning to show.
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

	@state()
	private _onlyType = false;

	#alias = "";
	#component: Record<string, unknown> = {};
	#typeKey?: string;
	// The element type as the block's editor has it: the label in the editor's title has no block entry, so this is its source.
	#workspaceTypeKey?: string;
	#pageName?: string;

	// Kept per label, so a form's or media item's name is looked up again when the page is opened again, in case it was renamed.
	#forms = new Loaded();
	#media = new Loaded();
	#lookups: PreviewLookups = {
		formName: (id) => this.#forms.get(id, () => this.#requestFormName(id), () => this.#updatePreview()),
		mediaName: (id) => this.#media.get(id, () => this.#requestMediaName(id), () => this.#updatePreview()),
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

		// The block list (or grid) the block is in, and so the element types it allows.
		this.consumeContext(UMB_BLOCK_MANAGER_CONTEXT, (context) => {
			this.observe(context?.blockTypes, (types) => (this._onlyType = types?.length === 1), "observeBlockTypes");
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

		this.consumeContext(UMB_BLOCK_WORKSPACE_CONTEXT, (context) => {
			this.observe(
				context?.content.contentTypeId,
				(key) => {
					this.#workspaceTypeKey = key;
					this.#updatePreview();
				},
				"observeWorkspaceTypeKey",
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

	async #requestMediaName(id: string): Promise<string | undefined> {
		const { data } = await new UmbMediaItemRepository(this).requestItems([id]);
		return data?.[0]?.name;
	}

	/**
	 * The component's values with every property of its element type in them. A block that's never been edited has
	 * no values at all, so without this the conventions couldn't tell it has an `items` or a `form` that's empty.
	 */
	#withEveryProperty(values: Record<string, unknown>): Record<string, unknown> {
		const key = this.#typeKey ?? this.#workspaceTypeKey;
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

	/** The element type's alias, which the overrides switch on: from the block entry, or looked up from its key when there's no entry. */
	#aliasOf(key: string | undefined): string {
		if (this.#alias || !key) return this.#alias;
		return (
			shared.get(
				`alias:${key}`,
				async () => {
					const { data } = await new UmbDocumentTypeDetailRepository(this).requestByUnique(key);
					return data?.alias ?? "";
				},
				() => this.#updatePreview(),
			) ?? ""
		);
	}

	#updatePreview() {
		const component = this.#withEveryProperty(this.#component);
		const alias = this.#aliasOf(this.#typeKey ?? this.#workspaceTypeKey);
		let preview = previewByConvention(component, this.#lookups);
		let warning: string | null | undefined;

		for (const manifest of umbExtensionsRegistry.getByType("elevatorComponentLabel")) {
			const module = shared.get(
				`js:${manifest.alias}`,
				() => loadManifestPlainJs(manifest.js),
				() => this.#updatePreview(),
			);
			const override = module?.default({ alias, component, pageName: this.#pageName, preview }) as LabelOverride;
			if (typeof override === "string") {
				preview = override;
			} else if (override) {
				preview = override.preview ?? preview;
				if ("warning" in override) warning = override.warning;
			}
		}

		this._preview = preview;
		this._level = headingLevelByConvention(component);
		// An override can replace the warning, with null for none, e.g. an embed with neither a name nor code.
		this._warning = (warning === undefined ? warningByConvention(component, preview) : warning) ?? undefined;
	}

	override render() {
		const level = this._preview ? this._level : undefined;
		const content = this._preview || this._warning;
		const name = this._onlyType && content ? "" : this._name;
		return html`${name}${name && content ? ": " : nothing}${this._preview ?? nothing}${level
			? ` (${level})`
			: nothing}${this._warning ? html` <uui-tag color="warning">${this._warning}</uui-tag>` : nothing}`;
	}
}

declare global {
	interface HTMLElementTagNameMap {
		"ufm-elevator-component": UfmElevatorComponentElement;
	}
}
