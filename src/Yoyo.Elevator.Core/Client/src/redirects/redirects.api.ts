import { umbHttpClient } from "@umbraco-cms/backoffice/http-client";

/** A redirect, as Core's RedirectsController sends and takes it. */
export type ElevatorRedirect = {
	key: string;
	originalUrl: string;
	isRegex: boolean;
	matchQueryString: boolean;
	excludeQueryString: boolean;
	targetType: "Url" | "Content" | "Media";
	targetKey: string | null;
	targetUrl: string | null;
	permanent: boolean;
	createDate?: string;
	updateDate?: string;
};

const url = "/umbraco/management/api/v1/elevator/redirects";

// Tells the client to send the backoffice user's token.
const security = [{ type: "http", scheme: "bearer" }] as const;

export const getRedirects = () => umbHttpClient.get({ url, security: [...security] }) as Promise<{ data: Array<ElevatorRedirect> }>;

/** Adds the redirect without a key, or saves the one with it. */
export const saveRedirect = (redirect: ElevatorRedirect) =>
	(redirect.key
		? umbHttpClient.put({ url: `${url}/${redirect.key}`, body: redirect, security: [...security] })
		: umbHttpClient.post({ url, body: { ...redirect, key: undefined }, security: [...security] })) as Promise<{ data: ElevatorRedirect }>;

export const deleteRedirect = (key: string) => umbHttpClient.delete({ url: `${url}/${key}`, security: [...security] });

/** Every redirect as CSV. */
export const exportRedirects = () => umbHttpClient.get({ url: `${url}/export`, parseAs: "text", security: [...security] }) as Promise<{ data: string }>;

/** Imports the CSV, all of it or, when a row has a problem, none of it, with the problems in the error's detail, one a line. */
export const importRedirects = (csv: string) =>
	umbHttpClient.post({
		url: `${url}/import`,
		body: csv,
		bodySerializer: null,
		headers: { "Content-Type": "text/csv" },
		security: [...security],
	}) as Promise<{ data: { added: number; updated: number } }>;
