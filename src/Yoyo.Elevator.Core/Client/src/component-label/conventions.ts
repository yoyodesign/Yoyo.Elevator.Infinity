const MAX_LENGTH = 80;

/**
 * A preview of a component's content, found by the property aliases Elevator's components share rather than by
 * the component's type: the text of `heading` or `text`, otherwise how many `items` there are.
 */
export function previewByConvention(component: Record<string, unknown>): string | undefined {
	return truncate(textOf(component.heading) || textOf(component.text)) || itemsOf(component.items);
}

/** The plain text of a string, a Yoyo Heading (`{ text, element }`) or a rich text value (`{ markup }`). */
function textOf(value: unknown): string {
	if (typeof value === "string") {
		const text = new DOMParser().parseFromString(value, "text/html").body.textContent ?? "";
		return text.replace(/\s+/g, " ").trim();
	}
	if (value && typeof value === "object") {
		if ("text" in value) return textOf(value.text);
		if ("markup" in value) return textOf(value.markup);
	}
	return "";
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
