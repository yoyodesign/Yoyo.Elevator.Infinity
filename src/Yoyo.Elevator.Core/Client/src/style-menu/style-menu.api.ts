import {
	UmbTiptapToolbarElementApiBase,
	type Editor,
	type MetaTiptapToolbarMenuItem,
} from "@umbraco-cms/backoffice/tiptap";
import { isStyleActive, toggleStyle, type ElevatorStyle } from "./style.js";

type Item = MetaTiptapToolbarMenuItem<ElevatorStyle>;

/**
 * A style menu where each style says what it may style (see {@link ElevatorStyle}), so a "looks like H1" style only
 * touches headings and can't land on the bold or links inside one. The styles in a group are alternatives: choosing
 * one replaces the others of the same type in that group, and choosing the active one removes it.
 */
export default class ElevatorStyleMenuApi extends UmbTiptapToolbarElementApiBase {
	override isActive(editor?: Editor, item?: Item): boolean {
		return !!editor && !!item?.data?.type && !!item.data.class && isStyleActive(editor, item.data);
	}

	override execute(editor?: Editor, item?: Item): void {
		if (!editor || !item?.data?.type || !item.data.class) return;
		toggleStyle(editor, item.data, this.#alternatives(item.data));
	}

	/** The classes of the other styles of the same type in the style's group. */
	#alternatives(style: ElevatorStyle): string[] {
		const items = (this.manifest as unknown as { items?: Item[] } | undefined)?.items;
		return (findGroup(items, style) ?? [])
			.filter((item) => item.data?.type === style.type && item.data.class !== style.class)
			.map((item) => item.data!.class);
	}
}

/** The list of items that the style is in: a group of the menu, or the menu itself. */
function findGroup(items: Item[] | undefined, style: ElevatorStyle): Item[] | undefined {
	for (const item of items ?? []) {
		if (item.data?.type === style.type && item.data.class === style.class) return items;
		const found = findGroup(item.items, style);
		if (found) return found;
	}
	return undefined;
}
