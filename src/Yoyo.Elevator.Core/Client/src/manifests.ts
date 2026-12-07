import type { UmbExtensionManifestKind } from "@umbraco-cms/backoffice/extension-registry";
import { manifests as backofficeThemeManifests } from "./backoffice-theme/manifests.js";
import { manifests as componentLabelManifests } from "./component-label/manifests.js";
import { manifests as headingManifests } from "./property-editors/heading/manifests.js";
import { manifests as iconPickerManifests } from "./property-editors/icon-picker/manifests.js";
import { manifests as schemaManifests } from "./property-editors/schema/manifests.js";
import { manifests as videoUrlManifests } from "./property-editors/video-url/manifests.js";
import { manifests as redirectsManifests } from "./redirects/manifests.js";
import { manifests as styleMenuManifests } from "./style-menu/manifests.js";

// Every Elevator backoffice extension, registered by the single "bundle" extension in
// umbraco-package.json. Add each feature's manifests here.
export const manifests: Array<UmbExtensionManifest | UmbExtensionManifestKind> = [
	...backofficeThemeManifests,
	...componentLabelManifests,
	...headingManifests,
	...iconPickerManifests,
	...redirectsManifests,
	...schemaManifests,
	...styleMenuManifests,
	...videoUrlManifests,
];
