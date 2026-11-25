import type { Editor } from "@umbraco-cms/backoffice/tiptap";

/**
 * What a style does, in the `data` of a style menu item: add `class` to every `type` in the selection, where `type`
 * is the name of a block (e.g. `heading`, `paragraph`) or an inline mark (e.g. `span`). The Heading buttons stay in
 * charge of which element a heading is, and a style only adds a class to it, e.g. `<h2 class="h1">`.
 */
export type ElevatorStyle = { type: string; class: string };

const classesOf = (value: unknown): string[] =>
	typeof value === "string" ? value.split(/\s+/).filter(Boolean) : [];

/** The blocks of a type that the selection is in or spans. */
function blocksOf(editor: Editor, type: string) {
	const blocks: Array<{ attrs: Record<string, unknown> }> = [];
	const { from, to } = editor.state.selection;
	editor.state.doc.nodesBetween(from, to, (node) => {
		if (node.type.name === type) blocks.push(node);
	});
	return blocks;
}

/** True when every block (or the text) the style is for has its class. */
export function isStyleActive(editor: Editor, style: ElevatorStyle): boolean {
	if (editor.schema.marks[style.type]) return editor.isActive(style.type, { class: style.class });

	const blocks = blocksOf(editor, style.type);
	return blocks.length > 0 && blocks.every((block) => classesOf(block.attrs.class).includes(style.class));
}

/**
 * Adds the style's class, or removes it when it's active. `alternatives` are the classes of the styles it's a choice
 * between, which a block loses when it gets this one. Only the style's own type is touched, so the elements the
 * Heading buttons choose, and the bold or links inside them, stay as they are.
 */
export function toggleStyle(editor: Editor, style: ElevatorStyle, alternatives: string[]): void {
	const chain = editor.chain().focus();

	if (editor.schema.marks[style.type]) {
		if (isStyleActive(editor, style)) {
			chain.unsetMark(style.type, { extendEmptyMarkRange: true }).run();
		} else {
			chain.setMark(style.type, { class: style.class }).run();
		}
		return;
	}

	const remove = isStyleActive(editor, style);
	chain
		.command(({ tr, state }) => {
			state.doc.nodesBetween(state.selection.from, state.selection.to, (node, pos) => {
				if (node.type.name !== style.type) return;
				const classes = classesOf(node.attrs.class).filter((c) => c !== style.class && !alternatives.includes(c));
				if (!remove) classes.push(style.class);
				tr.setNodeMarkup(pos, undefined, { ...node.attrs, class: classes.length ? classes.join(" ") : null });
			});
			return true;
		})
		.run();
}
