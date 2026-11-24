// Overrides for the block labels in the backoffice, by the alias of the component's element type. A label is the
// component's name and a preview of its content, which `preview` holds as the conventions found it (its heading, text
// or items). Add a case for a component that needs something else. Returning nothing keeps `preview`.
// See "Block labels" in the README.
export default ({ alias, preview, pageName }) => {
	switch (alias) {
		case "pageHeadingComponent":
			// Its view shows the page's name when the heading is empty, so the label does too.
			return preview ?? pageName;
	}
};
