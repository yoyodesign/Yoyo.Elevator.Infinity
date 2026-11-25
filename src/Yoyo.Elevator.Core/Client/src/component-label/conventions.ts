const MAX_LENGTH = 80;

/** What a label can't read from the block's own values, and so has to look up. */
export type PreviewLookups = {
	/** The name of an Umbraco Forms form, from its key. */
	formName(id: string): Promise<string | undefined>;
};

/**
 * A preview of a component's content, found by the property aliases Elevator's components share rather than by
 * the component's type: the text of `heading` or `text`, otherwise the name of the `form`, otherwise its `items`:
 * the first one's `heading` or `text` and how many more there are, e.g. "Item 1 (+2 items)", or just how many
 * there are when the first has no text.
 */
export async function previewByConvention(
	component: Record<string, unknown>,
	lookups: PreviewLookups,
): Promise<string | undefined> {
	return (
		truncate(textOf(component.heading) || textOf(component.text)) ||
		truncate(await formNameOf(component.form, lookups)) ||
		itemsPreview(itemsOf(component.items))
	);
}

/**
 * What stops a component from showing anything on the page, found the same way: a `form` property with no form
 * chosen, or no content at all, meaning every property is empty and there's no `preview` to show instead (a
 * component can show something its properties don't have, e.g. Page Heading shows the page's name). Properties are
 * never mandatory, so the label says what's missing instead.
 */
export function warningByConvention(component: Record<string, unknown>, preview?: string): string | undefined {
	if ("form" in component && !component.form) return "No form selected";
	// Keys starting with $ are Umbraco's (the block's settings and position), not the component's own properties.
	const values = Object.entries(component).filter(([alias]) => !alias.startsWith("$")).map(([, value]) => value);
	return !preview && values.length && values.every(isEmpty) ? "No content" : undefined;
}

/** Whether a property has nothing in it: no value, no text, no items. Anything else, e.g. a picked media item, counts. */
function isEmpty(value: unknown): boolean {
	if (value === undefined || value === null) return true;
	if (typeof value === "string") return !textOf(value);
	if (Array.isArray(value)) return !value.length;
	if (typeof value === "object") {
		if ("text" in value || "markup" in value) return !textOf(value);
		if ("contentData" in value) return !itemsOf(value).length;
	}
	return false;
}

/** The element of an Elevator Heading in the `heading` property, e.g. "h1", when it has one, for the label to show. */
export function headingLevelByConvention(component: Record<string, unknown>): string | undefined {
	const heading = component.heading;
	return heading && typeof heading === "object" && "element" in heading && typeof heading.element === "string"
		? heading.element || undefined
		: undefined;
}

/** The plain text of a string, an Elevator Heading (`{ text, element }`) or a rich text value (`{ markup }`). */
function textOf(value: unknown): string {
	if (typeof value === "string") {
		// Text of separate blocks would run together (<p>One</p><p>Two</p> is "OneTwo"), so a space goes after each.
		const spaced = value.replace(/<\/(?:p|h[1-6]|li|div|blockquote)>|<br\s*\/?>/gi, "$& ");
		const text = new DOMParser().parseFromString(spaced, "text/html").body.textContent ?? "";
		return text.replace(/\s+/g, " ").trim();
	}
	if (value && typeof value === "object") {
		if ("text" in value) return textOf(value.text);
		if ("markup" in value) return textOf(value.markup);
	}
	return "";
}

/** The name of a form, from a Form Picker (Single) value, which is the form's key. */
async function formNameOf(value: unknown, lookups: PreviewLookups): Promise<string> {
	return typeof value === "string" && value ? ((await lookups.formName(value)) ?? "") : "";
}

/**
 * The items of a block list (`{ layout, contentData }`) or an array. A block list keeps its items in the order they
 * were created (`contentData`) and their order on the page in `layout`, which dragging an item changes, so the layout
 * has the last word on which items there are and which is first.
 */
function itemsOf(value: unknown): unknown[] {
	if (Array.isArray(value)) return value;
	if (!value || typeof value !== "object" || !("contentData" in value) || !Array.isArray(value.contentData)) return [];
	const contentData: { key?: unknown }[] = value.contentData;
	const layout = "layout" in value && value.layout && typeof value.layout === "object" ? Object.values(value.layout)[0] : undefined;
	if (!Array.isArray(layout)) return contentData;
	return layout.map((entry) => contentData.find((block) => block?.key === entry?.contentKey)).filter(Boolean);
}

/** "Item 1 (+2 items)", from the first item's `heading` or `text`, or "3 items" when it has neither. */
function itemsPreview(items: unknown[]): string | undefined {
	if (!items.length) return undefined;
	const first = truncate(textOf(propertyOf(items[0], "heading")) || textOf(propertyOf(items[0], "text")));
	if (!first) return count(items.length);
	return items.length > 1 ? `${first} (+${count(items.length - 1)})` : first;
}

/** The value of a property of a block in a block list: `{ values: [{ alias, value }] }`. */
function propertyOf(block: unknown, alias: string): unknown {
	if (!block || typeof block !== "object" || !("values" in block) || !Array.isArray(block.values)) return undefined;
	return block.values.find((property) => property?.alias === alias)?.value;
}

function count(items: number): string {
	return `${items} ${items === 1 ? "item" : "items"}`;
}

function truncate(text: string): string {
	return text.length > MAX_LENGTH ? `${text.slice(0, MAX_LENGTH).trimEnd()}…` : text;
}
