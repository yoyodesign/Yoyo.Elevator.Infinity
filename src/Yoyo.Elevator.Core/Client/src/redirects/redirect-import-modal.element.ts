import { css, customElement, html, nothing, query, state } from "@umbraco-cms/backoffice/external/lit";
import type { UUIFileDropzoneElement, UUIFileDropzoneEvent } from "@umbraco-cms/backoffice/external/uui";
import { UmbModalBaseElement } from "@umbraco-cms/backoffice/modal";
import { tryExecute } from "@umbraco-cms/backoffice/resources";
import type { ElevatorRedirectImportModalValue } from "./redirect-import-modal.token.js";
import { importRedirects, type ElevatorRedirect, type ElevatorRedirectImport } from "./redirects.api.js";
import { targetNames } from "./target-names.js";
import { typeTag } from "./type-tag.js";

/** Imports a CSV of redirects in a sidebar, showing what the import will do before it's done. */
@customElement("elevator-redirect-import-modal")
export class ElevatorRedirectImportModalElement extends UmbModalBaseElement<never, ElevatorRedirectImportModalValue> {
	@query("#dropzone") private _dropzone!: UUIFileDropzoneElement;
	@state() private _file?: string;
	@state() private _csv?: string;
	@state() private _dryRun?: ElevatorRedirectImport;
	@state() private _names = new Map<string, string>();
	@state() private _checking = false;
	@state() private _importing = false;

	/** Runs the import without saving anything, to show what it would do. */
	async #check(event: UUIFileDropzoneEvent) {
		const [file] = event.detail.files as Array<File>;
		this._file = file.name;
		this._dryRun = undefined;
		this._csv = await file.text();

		this._checking = true;
		const { data } = await tryExecute(this, importRedirects(this._csv, true));
		if (data) this._names = await targetNames(this, data.rows.flatMap((row) => (row.current ? [row.redirect, row.current] : [row.redirect])));
		this._dryRun = data;
		this._checking = false;
	}

	async #import() {
		this._importing = true;
		const { data } = await tryExecute(this, importRedirects(this._csv!, false));
		this._importing = false;
		if (!data) return;

		// The redirects changed since the check, so it can't be imported now.
		if (data.problems.length > 0) {
			this._dryRun = data;
			return;
		}

		this.modalContext?.setValue({ import: data });
		this._submitModal();
	}

	override render() {
		const changes = this._dryRun?.rows.filter((row) => row.action !== "None") ?? [];
		return html`
			<umb-body-layout headline="Import redirects">
				<uui-box headline="CSV file">
					<p>
						Columns are found by their headers: "Original URL" and "Redirect to", and optionally "Regular expression", "Match
						the query string", "Exclude the query string" (each Yes or No) and "Type" (301 or 302). An export has them all.
						A redirect from an original URL already on the site is updated.
					</p>
					<uui-file-dropzone id="dropzone" accept=".csv,text/csv" label="Drop a CSV file here" @change=${this.#check}>
						<uui-button look="placeholder" label=${this._file ?? "Choose a CSV file"} @click=${() => this._dropzone.browse()}></uui-button>
					</uui-file-dropzone>
				</uui-box>
				${this._checking ? html`<uui-loader></uui-loader>` : this.#renderDryRun(changes.length)}
				${changes.length > 0 ? this.#renderChanges(changes) : nothing}
				<uui-button slot="actions" label=${this.localize.term("general_close")} @click=${this._rejectModal}></uui-button>
				<uui-button
					slot="actions"
					look="primary"
					color="positive"
					label="Import"
					?disabled=${this._checking || !this._dryRun || this._dryRun.problems.length > 0 || changes.length === 0}
					.state=${this._importing ? "waiting" : undefined}
					@click=${this.#import}
				></uui-button>
			</umb-body-layout>
		`;
	}

	#renderDryRun(changes: number) {
		if (!this._dryRun) return nothing;

		const { rows, problems } = this._dryRun;
		if (problems.length > 0) {
			return html`
				<uui-box headline="This file can't be imported">
					<p>Nothing will be imported. Fix these and upload it again:</p>
					<ul>
						${problems.map((problem) => html`<li>${problem}</li>`)}
					</ul>
				</uui-box>
			`;
		}

		const count = (action: string) => rows.filter((row) => row.action === action).length;
		return html`
			<uui-box headline="What the import will do">
				<p>
					${changes === 0
						? "Nothing: every redirect in this file is already on the site, as it is."
						: `${count("Add")} to add, ${count("Update")} to update and ${count("None")} already as they are.`}
				</p>
			</uui-box>
		`;
	}

	#renderChanges(rows: ElevatorRedirectImport["rows"]) {
		return html`
			<uui-box id="changes">
				<uui-table>
					<uui-table-head>
						<uui-table-head-cell class="narrow">Line</uui-table-head-cell>
						<uui-table-head-cell class="narrow">Change</uui-table-head-cell>
						<uui-table-head-cell>Original URL</uui-table-head-cell>
						<uui-table-head-cell>Redirected To</uui-table-head-cell>
						<uui-table-head-cell class="narrow">Type</uui-table-head-cell>
						<uui-table-head-cell>What changes</uui-table-head-cell>
					</uui-table-head>
					${rows.map(
						({ line, action, redirect, current }) => html`
							<uui-table-row>
								<uui-table-cell class="narrow">${line}</uui-table-cell>
								<uui-table-cell class="narrow">
									<uui-tag look="primary" color=${action === "Add" ? "positive" : "warning"}>${action}</uui-tag>
								</uui-table-cell>
								<uui-table-cell>${redirect.originalUrl}</uui-table-cell>
								<uui-table-cell>${this.#target(redirect)}</uui-table-cell>
								<uui-table-cell class="narrow">${typeTag(redirect)}</uui-table-cell>
								<uui-table-cell>${current ? this.#differences(current, redirect) : "A new redirect"}</uui-table-cell>
							</uui-table-row>
						`,
					)}
				</uui-table>
			</uui-box>
		`;
	}

	/** Each setting the import changes, from the current redirect's to the row's. */
	#differences(current: ElevatorRedirect, redirect: ElevatorRedirect) {
		const yesNo = (value: boolean) => (value ? "Yes" : "No");
		const differences = [
			["Original URL", current.originalUrl !== redirect.originalUrl, current.originalUrl, redirect.originalUrl],
			[
				"Redirect to",
				current.targetType !== redirect.targetType || current.targetKey !== redirect.targetKey || current.targetUrl !== redirect.targetUrl,
				this.#target(current),
				this.#target(redirect),
			],
			["Regular expression", current.isRegex !== redirect.isRegex, yesNo(current.isRegex), yesNo(redirect.isRegex)],
			["Match the query string", current.matchQueryString !== redirect.matchQueryString, yesNo(current.matchQueryString), yesNo(redirect.matchQueryString)],
			["Exclude the query string", current.excludeQueryString !== redirect.excludeQueryString, yesNo(current.excludeQueryString), yesNo(redirect.excludeQueryString)],
			["Type", current.permanent !== redirect.permanent, typeTag(current), typeTag(redirect)],
		] as const;
		return differences
			.filter(([, changed]) => changed)
			.map(([name, , from, to]) => html`<div class="difference">${name}: ${from} → ${to}</div>`);
	}

	#target(redirect: ElevatorRedirect) {
		if (redirect.targetType === "Url") return redirect.targetUrl;

		const isPage = redirect.targetType === "Content";
		const name = redirect.targetKey ? this._names.get(redirect.targetKey) : undefined;
		return html`<span class="target">
			<uui-icon name=${isPage ? "icon-document" : "icon-picture"}></uui-icon>
			${name ?? (isPage ? "A page that isn't there" : "A media item that isn't there")}
		</span>`;
	}

	static override styles = css`
		uui-box + uui-box,
		uui-box + uui-loader {
			display: block;
			margin-top: var(--uui-size-layout-1);
		}

		/* Columns with short content take only the width it needs. */
		.narrow {
			width: 1%;
			white-space: nowrap;
		}

		#changes {
			--uui-box-default-padding: 0;
		}

		.difference {
			display: flex;
			flex-wrap: wrap;
			align-items: center;
			gap: var(--uui-size-2);
		}

		.target {
			display: inline-flex;
			align-items: center;
			gap: var(--uui-size-2);
		}
	`;
}

export default ElevatorRedirectImportModalElement;

declare global {
	interface HTMLElementTagNameMap {
		"elevator-redirect-import-modal": ElevatorRedirectImportModalElement;
	}
}
