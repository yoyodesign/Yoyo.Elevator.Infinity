import { css, html } from "@umbraco-cms/backoffice/external/lit";

/** An icon for the default slot of a <uui-card-media>, centred the way Umbraco centres media thumbnails. */
export const iconPreview = (spritePath: string, icon: string) =>
	html`<span class="icon-preview"><svg aria-hidden="true"><use href="${spritePath}#${icon}"></use></svg></span>`;

/** Lays out icon cards like Umbraco's media picker: a grid of medium cards. */
export const iconCardStyles = css`
	.cards {
		display: grid;
		gap: var(--uui-size-space-3);
		grid-template-columns: repeat(auto-fill, minmax(var(--umb-card-medium-min-width), 1fr));
		grid-auto-rows: var(--umb-card-medium-min-width);
	}

	.icon-preview {
		display: flex;
		align-items: center;
		justify-content: center;
	}

	.icon-preview svg {
		width: var(--uui-size-12);
		height: var(--uui-size-12);
	}
`;
