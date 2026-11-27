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

export default ({ alias, component, preview, pageName }) => {
	switch (alias) {
		case "embedComponent": {
			// A name is what the editor gave the embed, so it's the label. Without one, the start of the code is, since
			// that's the only thing about the embed the label can show. With neither, there's nothing to show and nothing
			// to warn about, so the "No content" warning is turned off.
			const name = typeof component.embedName === "string" ? component.embedName.trim() : "";
			if (name) return { preview: name };
			const code = typeof component.embedCode === "string" ? oneLine(component.embedCode) : "";
			return code ? { preview: code } : { warning: null };
		}

		case "pageHeadingComponent":
			// Its view shows the page's name when the heading is empty, so the label does too.
			return preview ?? pageName;
	}
};
