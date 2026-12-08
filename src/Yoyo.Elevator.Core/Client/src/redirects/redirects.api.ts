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

export const deleteRedirects = (keys: Array<string>) => umbHttpClient.post({ url: `${url}/delete`, body: keys, security: [...security] });

/** Every redirect as CSV, and its file name. */
export const exportRedirects = async () => {
	const { data, error, response } = (await umbHttpClient.get({ url: `${url}/export`, parseAs: "text", security: [...security] })) as {
		data: string;
		error?: unknown;
		response: Response;
	};
	if (error) return { error };

	const name = response.headers.get("Content-Disposition")?.match(/filename\*=UTF-8''([^;]+)/)?.[1];
	return { data: { csv: data, fileName: name ? decodeURIComponent(name) : "redirects.csv" } };
};

/** What importing a CSV did, or would do: each row's redirect and what happens to it, or else the problems, by line. */
export type ElevatorRedirectImport = {
	rows: Array<{ line: number; action: "Add" | "Update" | "None"; redirect: ElevatorRedirect; current: ElevatorRedirect | null }>;
	problems: Array<string>;
};

/** Imports the CSV, all of it or, when a row has a problem, none of it. A dry run imports nothing, to show what an import would do. */
export const importRedirects = (csv: string, dryRun: boolean) =>
	umbHttpClient.post({
		url: `${url}/import`,
		query: { dryRun },
		body: csv,
		bodySerializer: null,
		headers: { "Content-Type": "text/csv" },
		security: [...security],
	}) as Promise<{ data: ElevatorRedirectImport }>;
