// Hides Umbraco's "Welcome to Umbraco" dashboard from the Content section.
export const onInit = (_host, extensionRegistry) => {
	extensionRegistry.exclude('Umb.Dashboard.UmbracoNews');
};
