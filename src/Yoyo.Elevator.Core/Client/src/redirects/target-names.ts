import type { UmbControllerHost } from "@umbraco-cms/backoffice/controller-api";
import { UmbDocumentItemRepository } from "@umbraco-cms/backoffice/document";
import { UmbMediaItemRepository } from "@umbraco-cms/backoffice/media";
import type { ElevatorRedirect } from "./redirects.api.js";

/** The names of the pages and media items the redirects go to, by key. */
export async function targetNames(host: UmbControllerHost, redirects: Array<ElevatorRedirect>) {
	const keys = (type: ElevatorRedirect["targetType"]) =>
		[...new Set(redirects.filter((redirect) => redirect.targetType === type && redirect.targetKey).map((redirect) => redirect.targetKey!))];
	const documents = new UmbDocumentItemRepository(host);
	const media = new UmbMediaItemRepository(host);
	const [pages, items] = await Promise.all([documents.requestItems(keys("Content")), media.requestItems(keys("Media"))]);
	documents.destroy();
	media.destroy();
	return new Map([...(pages.data ?? []), ...(items.data ?? [])].map((item) => [item.unique, item.variants[0]?.name ?? item.unique]));
}
