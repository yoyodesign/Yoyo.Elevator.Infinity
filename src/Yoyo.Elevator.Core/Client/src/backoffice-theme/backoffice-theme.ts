import type { UmbEntryPointOnInit, UmbEntryPointOnUnload } from "@umbraco-cms/backoffice/extension-api";

/**
 * Loads the site's own backoffice stylesheet, /umbraco/branding/theme.css, which overrides Umbraco's CSS variables to
 * brand the backoffice header and the login screen. An app entry point in a public package (allowPublicAccess in
 * umbraco-package.json), so it runs on the login screen as well as in the backoffice.
 */
const link = Object.assign(document.createElement("link"), { rel: "stylesheet", href: "/umbraco/branding/theme.css" });

export const onInit: UmbEntryPointOnInit = () => document.head.append(link);

export const onUnload: UmbEntryPointOnUnload = () => link.remove();
