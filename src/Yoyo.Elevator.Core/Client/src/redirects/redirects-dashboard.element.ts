import { UmbDocumentItemRepository } from "@umbraco-cms/backoffice/document";
import { css, customElement, html, nothing, query, repeat, state } from "@umbraco-cms/backoffice/external/lit";
import type { UUIInputElement, UUIPaginationElement } from "@umbraco-cms/backoffice/external/uui";
import { UmbLitElement } from "@umbraco-cms/backoffice/lit-element";
import { UmbMediaItemRepository } from "@umbraco-cms/backoffice/media";
import { umbConfirmModal, umbOpenModal } from "@umbraco-cms/backoffice/modal";
import { UMB_NOTIFICATION_CONTEXT } from "@umbraco-cms/backoffice/notification";
import { tryExecute, type UmbApiError } from "@umbraco-cms/backoffice/resources";
import { UmbTextStyles } from "@umbraco-cms/backoffice/style";
import { ELEVATOR_REDIRECT_MODAL } from "./redirect-modal.token.js";
import { deleteRedirect, exportRedirects, getRedirects, importRedirects, type ElevatorRedirect } from "./redirects.api.js";

const pageSize = 50;

/**
 * The Content section's Redirects dashboard: the site's redirects, to search, add, edit and delete. It looks like
 * Umbraco's own Redirect URL Management dashboard beside it.
 */
@customElement("elevator-redirects-dashboard")
export class ElevatorRedirectsDashboardElement extends UmbLitElement {
	@state() private _redirects?: Array<ElevatorRedirect>;
	@state() private _names = new Map<string, string>();
	@state() private _filter?: string;
	@state() private _page = 1;

	@state() private _importProblems?: Array<string>;

	@query("#search") private _search!: UUIInputElement;
	@query("#file") private _file!: HTMLInputElement;

	#documents = new UmbDocumentItemRepository(this);
	#media = new UmbMediaItemRepository(this);

	override connectedCallback() {
		super.connectedCallback();
		this.#load();
	}

	async #load() {
		const { data } = await tryExecute(this, getRedirects());
		const redirects = data ?? [];

		// The names of the pages and media items redirected to.
		const keys = (type: ElevatorRedirect["targetType"]) =>
			[...new Set(redirects.filter((redirect) => redirect.targetType === type && redirect.targetKey).map((redirect) => redirect.targetKey!))];
		const [documents, media] = await Promise.all([this.#documents.requestItems(keys("Content")), this.#media.requestItems(keys("Media"))]);
		this._names = new Map([...(documents.data ?? []), ...(media.data ?? [])].map((item) => [item.unique, item.variants[0]?.name ?? item.unique]));
		// Newest first, so imported ones are at the top, in the CSV's order.
		this._redirects = redirects.sort((a, b) => Date.parse(b.createDate ?? "") - Date.parse(a.createDate ?? ""));
	}

	#onSearch() {
		this._filter = this._search.value.toString().trim().toLowerCase() || undefined;
		this._page = 1;
	}

	async #edit(redirect?: ElevatorRedirect) {
		const saved = await umbOpenModal(this, ELEVATOR_REDIRECT_MODAL, { data: { redirect } }).catch(() => undefined);
		if (saved) this.#load();
	}

	async #delete(redirect: ElevatorRedirect) {
		const confirmed = await umbConfirmModal(this, {
			headline: "Delete redirect?",
			content: `${redirect.originalUrl} will no longer redirect.`,
			color: "danger",
			confirmLabel: this.localize.term("general_delete"),
		}).then(
			() => true,
			() => false,
		);
		if (!confirmed) return;

		const { error } = await tryExecute(this, deleteRedirect(redirect.key));
		if (!error) this.#load();
	}

	/** Downloads every redirect as redirects.csv. */
	async #export() {
		const { data } = await tryExecute(this, exportRedirects());
		if (data === undefined) return;

		const link = document.createElement("a");
		link.href = URL.createObjectURL(new Blob([data], { type: "text/csv" }));
		link.download = "redirects.csv";
		link.click();
		URL.revokeObjectURL(link.href);
	}

	/** Imports the CSV file picked, showing its problems when it couldn't be. */
	async #import(event: Event) {
		const input = event.target as HTMLInputElement;
		const file = input.files?.[0];
		input.value = "";
		if (!file) return;

		const { data, error } = await tryExecute(this, importRedirects(await file.text()), { disableNotifications: true });
		if (error || !data) {
			this._importProblems = (error as UmbApiError)?.problemDetails?.detail?.split("\n") ?? ["The CSV couldn't be imported."];
			return;
		}

		this._importProblems = undefined;
		const notifications = await this.getContext(UMB_NOTIFICATION_CONTEXT);
		notifications?.peek("positive", { data: { headline: "Redirects imported", message: `${data.added} added and ${data.updated} updated.` } });
		this.#load();
	}

	#targetName(redirect: ElevatorRedirect) {
		if (redirect.targetType === "Url") return redirect.targetUrl ?? "";
		return (redirect.targetKey && this._names.get(redirect.targetKey)) ?? "";
	}

	#matches(redirect: ElevatorRedirect) {
		return !this._filter || redirect.originalUrl.toLowerCase().includes(this._filter) || this.#targetName(redirect).toLowerCase().includes(this._filter);
	}

	override render() {
		return html`
			<div id="redirect-actions">
				<div id="search-wrapper">
					<uui-input
						id="search"
						label="Original URL"
						placeholder="Original URL"
						@keypress=${(event: KeyboardEvent) => event.key === "Enter" && this.#onSearch()}
					></uui-input>
					<uui-button look="outline" label=${this.localize.term("general_search")} @click=${this.#onSearch}></uui-button>
				</div>
				<div id="buttons">
					<uui-button look="outline" label="Import" @click=${() => this._file.click()}></uui-button>
					<input id="file" type="file" accept=".csv,text/csv" hidden @change=${this.#import} />
					<uui-button look="outline" label="Export" @click=${this.#export}></uui-button>
					<uui-button look="primary" color="positive" label="Add redirect" @click=${() => this.#edit()}></uui-button>
				</div>
			</div>
			${this._importProblems
				? html`
						<uui-box headline="The CSV wasn't imported">
							<p>Nothing was imported. Fix these and import it again:</p>
							<ul>
								${this._importProblems.map((problem) => html`<li>${problem}</li>`)}
							</ul>
						</uui-box>
					`
				: nothing}
			${this.#renderContent()}
		`;
	}

	#renderContent() {
		if (!this._redirects) return html`<uui-loader></uui-loader>`;

		if (this._redirects.length === 0) {
			return html`
				<uui-box>
					<strong>No redirects have been made</strong>
					<p>
						Add a redirect for an original URL that isn't a page, such as the old site's after a move, to a page, a media item
						or a URL, or import a CSV of them. A page at the original URL always wins.
					</p>
				</uui-box>
			`;
		}

		const redirects = this._redirects.filter((redirect) => this.#matches(redirect));
		if (redirects.length === 0) {
			return html`
				<uui-box>
					<strong>No redirects matching this search</strong>
					<p>Try searching for part of an original URL, or the page, media item or URL it redirects to.</p>
				</uui-box>
			`;
		}

		const pages = Math.ceil(redirects.length / pageSize);
		const page = Math.min(this._page, pages);
		return html`
			<uui-box id="redirect-wrapper">
				<uui-table>
					<uui-table-head>
						<uui-table-head-cell>Original URL</uui-table-head-cell>
						<uui-table-head-cell style="width:10%;"></uui-table-head-cell>
						<uui-table-head-cell>Redirected To</uui-table-head-cell>
						<uui-table-head-cell style="width:10%;">Type</uui-table-head-cell>
						<uui-table-head-cell style="width:15%;">${this.localize.term("content_createDate")}</uui-table-head-cell>
						<uui-table-head-cell style="width:10%;">${this.localize.term("general_actions")}</uui-table-head-cell>
					</uui-table-head>
					${repeat(
						redirects.slice((page - 1) * pageSize, page * pageSize),
						(redirect) => redirect.key,
						(redirect) => this.#renderRow(redirect),
					)}
				</uui-table>
			</uui-box>
			${pages > 1
				? html`
						<div class="pagination">
							<uui-pagination
								.total=${pages}
								.current=${page}
								firstlabel=${this.localize.term("general_first")}
								previouslabel=${this.localize.term("general_previous")}
								nextlabel=${this.localize.term("general_next")}
								lastlabel=${this.localize.term("general_last")}
								@change=${(event: Event) => (this._page = (event.target as UUIPaginationElement).current)}
							></uui-pagination>
						</div>
					`
				: nothing}
		`;
	}

	#renderRow(redirect: ElevatorRedirect) {
		return html`
			<uui-table-row>
				<uui-table-cell>
					${redirect.isRegex ? html`<span>${redirect.originalUrl}</span>` : this.#renderLink(redirect.originalUrl, redirect.originalUrl)}
				</uui-table-cell>
				<uui-table-cell><uui-icon name="icon-arrow-right"></uui-icon></uui-table-cell>
				<uui-table-cell>${this.#renderTarget(redirect)}</uui-table-cell>
				<uui-table-cell>
					${redirect.permanent
						? html`<uui-tag look="primary" title="Permanent">301</uui-tag>`
						: html`<uui-tag look="primary" color="warning" title="Temporary">302</uui-tag>`}
				</uui-table-cell>
				<uui-table-cell><umb-localize-date .date=${redirect.createDate}></umb-localize-date></uui-table-cell>
				<uui-table-cell>
					<uui-action-bar>
						<uui-button label=${this.localize.term("general_edit")} look="secondary" @click=${() => this.#edit(redirect)}>
							<uui-icon name="edit"></uui-icon>
						</uui-button>
						<uui-button label=${this.localize.term("general_delete")} look="secondary" @click=${() => this.#delete(redirect)}>
							<uui-icon name="delete"></uui-icon>
						</uui-button>
					</uui-action-bar>
				</uui-table-cell>
			</uui-table-row>
		`;
	}

	/** A URL to redirect to opens in a new tab; a page or media item opens in its editor. */
	#renderTarget(redirect: ElevatorRedirect) {
		if (redirect.targetType === "Url") return this.#renderLink(redirect.targetUrl ?? "", redirect.targetUrl ?? "");

		const name = redirect.targetKey ? this._names.get(redirect.targetKey) : undefined;
		const isPage = redirect.targetType === "Content";
		if (!name) return html`<span>${isPage ? "A deleted page" : "A deleted media item"}</span>`;

		const editor = `section/${isPage ? "content" : "media"}/workspace/${isPage ? "document" : "media"}/edit/${redirect.targetKey}`;
		return html`
			<a href=${editor}>
				<uui-icon name=${isPage ? "icon-document" : "icon-picture"}></uui-icon>
				<span>${name}</span>
			</a>
		`;
	}

	#renderLink(url: string, text: string) {
		return html`<a href=${url} title=${url} target="_blank" rel="noopener noreferrer"><span>${text}</span></a>`;
	}

	static override styles = [
		UmbTextStyles,
		css`
			:host {
				display: flex;
				flex-direction: column;
				gap: var(--uui-size-4);
				padding: var(--uui-size-layout-1);
			}

			#redirect-actions {
				display: flex;
				justify-content: space-between;
			}

			#search-wrapper,
			#buttons {
				display: flex;
				gap: var(--uui-size-4);
			}

			#redirect-wrapper {
				--uui-box-default-padding: 0;
				display: block;
			}

			.pagination {
				display: flex;
				justify-content: center;
				margin-top: var(--uui-size-space-5);
			}

			uui-table-cell a:has(span, uui-icon) {
				display: inline-flex;
				align-items: center;
				gap: var(--uui-size-2);
			}
		`,
	];
}

export default ElevatorRedirectsDashboardElement;

declare global {
	interface HTMLElementTagNameMap {
		"elevator-redirects-dashboard": ElevatorRedirectsDashboardElement;
	}
}
