const MAX_LENGTH = 80;

/** What a label can't read from the block's own values, and so has to look up. */
export type PreviewLookups = {
	/** The name of an Umbraco Forms form, from its key. */
	formName(id: string): Promise<string | undefined>;
};

/**
 * A preview of a component's content, found by the property aliases Elevator's components share rather than by
 * the component's type: the text of `heading` or `text`, otherwise the name of the `form`, otherwise how many
 * `items` there are.
 */
export async function previewByConvention(
	component: Record<string, unknown>,
	lookups: PreviewLookups,
): Promise<string | undefined> {
	return (
		truncate(textOf(component.heading) || textOf(component.text)) ||
		truncate(await formNameOf(component.form, lookups)) ||
		itemsOf(component.items)
	);
}

/**
 * What stops a component from showing anything on the page, found the same way: a `form` property with no form
 * chosen. Properties are never mandatory, so the label says what's missing instead.
 */
export function warningByConvention(component: Record<string, unknown>): string | undefined {
	return "form" in component && !component.form ? "No form selected" : undefined;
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

/** "3 items" for a block list (`{ contentData }`) or an array with something in it. */
function itemsOf(value: unknown): string | undefined {
	const items = Array.isArray(value)
		? value
		: value && typeof value === "object" && "contentData" in value && Array.isArray(value.contentData)
			? value.contentData
			: [];
	return items.length ? `${items.length} ${items.length === 1 ? "item" : "items"}` : undefined;
}

function truncate(text: string): string {
	return text.length > MAX_LENGTH ? `${text.slice(0, MAX_LENGTH).trimEnd()}…` : text;
}
