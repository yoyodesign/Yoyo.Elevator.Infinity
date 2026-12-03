// Overrides for the block labels in the backoffice, by the alias of the component's element type. A label is the
// component's name and a preview of its content, which `preview` holds as the conventions found it (its heading, text,
// form, links, media or items). Add a case for a component that needs something else.
// Returning a string replaces `preview`. Returning { preview, warning } can also replace the warning, where
// `warning: null` shows none. Returning nothing keeps `preview`.
// See "Block labels" in the README.
const MAX_LENGTH = 80;

/** Code as one line of text, truncated, so it can be read at a glance. The label escapes it when it's shown. */
const oneLine = (text) => {
	const flat = text.replace(/\s+/g, " ").trim();
	return flat.length > MAX_LENGTH ? `${flat.slice(0, MAX_LENGTH).trimEnd()}…` : flat;
};

/** The text of rich text markup, without its tags. */
const plainText = (markup) =>
	typeof markup === "string" ? (new DOMParser().parseFromString(markup, "text/html").body.textContent ?? "").trim() : "";

/** A statistic and what it counts, e.g. "700+ Horses cared for", or nothing when both are empty. */
const statisticText = (statistic, label) =>
	[statistic, label].map((part) => (typeof part === "string" ? part.trim() : "")).filter(Boolean).join(" ") || undefined;

/** A moment in a timeline, e.g. "1998: Founded", or nothing without both. */
const timelineText = (date, heading) => {
	const [when, what] = [date, heading].map((part) => (typeof part === "string" ? part.trim() : ""));
	return when && what ? `${when}: ${what}` : undefined;
};

/**
 * The first of a block list's items in the order they're shown, as a function from a property alias to its value,
 * and how many more items there are, or nothing without items.
 */
const firstItem = (items) => {
	const firstKey = items?.layout && Object.values(items.layout)[0]?.[0]?.contentKey;
	const first = items?.contentData?.find((item) => item.key === firstKey);
	if (!first) return;
	return { value: (alias) => first.values?.find((property) => property.alias === alias)?.value, more: items.contentData.length - 1 };
};

/** A first item's preview and how many more there are, e.g. "Founded (+2 items)". */
const withMore = (text, more) => text && text + (more > 0 ? ` (+${more === 1 ? "1 item" : `${more} items`})` : "");

export default ({ alias, component, preview, pageName }) => {
	switch (alias) {
		case "articleListComponent": {
			// How many articles it shows, how many tags they're limited to, and whether visitors can filter them and page
			// through them, e.g. "Latest 12 with 1 tag, tag filter, 6 per page". With no listings picked it shows its own
			// Article Listing Page's articles, so that's not a warning.
			const count = Number(component.count) || 0;
			const tags = Array.isArray(component.tags) ? component.tags.length : 0;
			const pageSize = Number(component.pageSize) || 0;
			const parts = [
				(count > 0 ? `Latest ${count}` : "All articles") + (tags > 0 ? ` with ${tags === 1 ? "1 tag" : `${tags} tags`}` : ""),
				Array.isArray(component.filterTags) && component.filterTags.length > 0 ? "tag filter" : "",
				pageSize > 0 ? `${pageSize} per page` : "",
			];
			return { preview: parts.filter(Boolean).join(", "), warning: null };
		}

		case "cardsComponent": {
			// Its text and how many pages it shows, e.g. "Explore our work (3 pages)". Without pages, it isn't shown, so
			// that's the warning.
			const count = Array.isArray(component.pages) ? component.pages.length : 0;
			if (count === 0) return { warning: "Not shown: no pages" };
			const pages = count === 1 ? "1 page" : `${count} pages`;
			return preview ? `${preview} (${pages})` : pages;
		}

		case "embedComponent": {
			// A name is what the editor gave the embed, so it's the label. Without one, the start of the code is, since
			// that's the only thing about the embed the label can show. With neither, there's nothing to show and nothing
			// to warn about, so the "No content" warning is turned off.
			const name = typeof component.embedName === "string" ? component.embedName.trim() : "";
			if (name) return { preview: name };
			const code = typeof component.embedCode === "string" ? oneLine(component.embedCode) : "";
			return code ? { preview: code } : { warning: null };
		}

		case "footerLinkGroup": {
			// Its heading, or its heading link's name, and how many links it has, e.g. "About (+2 links)".
			const headingLink = Array.isArray(component.headingLink) ? component.headingLink[0] : undefined;
			const heading = (typeof component.heading === "string" && component.heading.trim()) || headingLink?.name;
			const count = Array.isArray(component.links) ? component.links.length : 0;
			const links = count > 0 ? `${count === 1 ? "1 link" : `${count} links`}` : "";
			if (!heading) return links || undefined;
			return heading + (links ? ` (+${links})` : "");
		}

		case "navigationItem": {
			// Its link's name (or URL), and how many links its panel has, e.g. "About (+2 links)". Without a link, the item
			// isn't shown, so the conventions' preview is kept.
			const link = Array.isArray(component.link) ? component.link[0] : undefined;
			const name = link?.name || link?.url;
			if (!name) return;
			const count = Array.isArray(component.links) ? component.links.length : 0;
			return name + (count > 0 ? ` (+${count === 1 ? "1 link" : `${count} links`})` : "");
		}

		case "quoteComponent":
			// The words quoted, in quotation marks as on the page, e.g. “I came for one volunteer day…”.
			return preview && `“${preview}”`;

		case "statisticsComponent": {
			// Its text, or without any, its first statistic and what it counts, and how many more there are, e.g.
			// "700+ Horses cared for (+2 items)".
			if (plainText(component.text?.markup)) return;
			const first = firstItem(component.items);
			return first && withMore(statisticText(first.value("heading"), first.value("text")), first.more);
		}

		case "statisticsItem":
			// Its number and what it counts, e.g. "700+ Horses cared for".
			return statisticText(component.heading, component.text);

		case "timelineComponent": {
			// Its text, or without any, its first item's when and heading, and how many more items there are, e.g.
			// "1998: Founded (+2 items)". Without both, the conventions' "Founded (+2 items)" is kept.
			if (plainText(component.text?.markup)) return;
			const first = firstItem(component.items);
			return first && withMore(timelineText(first.value("date"), first.value("heading")), first.more);
		}

		case "timelineItem":
			// When it happened and its heading, e.g. "1998: Founded", when it has both.
			return timelineText(component.date, component.heading);

		case "script": {
			// Its name, or the start of its code, and where it goes, e.g. "Google Tag Manager (Start of <head>, and
			// below)". Without a position, it isn't added to the page, so that's the warning.
			const name = typeof component.scriptName === "string" ? component.scriptName.trim() : "";
			const code = typeof component.scriptCode === "string" ? oneLine(component.scriptCode) : "";
			const position = typeof component.scriptPosition === "string" ? component.scriptPosition : "";
			const where = [position, component.applyToDescendants ? "and below" : ""].filter(Boolean).join(", ");
			const preview = (name || code) + (where ? ` (${where})` : "");
			return { preview: preview || undefined, warning: position ? null : "Not added: no position" };
		}

		case "pageHeadingComponent":
			// Its view shows the page's name when the heading is empty, so the label does too.
			return preview ?? pageName;
	}
};
