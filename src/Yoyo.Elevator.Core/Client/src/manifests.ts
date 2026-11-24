import { manifests as backofficeThemeManifests } from "./backoffice-theme/manifests.js";
import { manifests as componentLabelManifests } from "./component-label/manifests.js";
import { manifests as headingManifests } from "./property-editors/heading/manifests.js";
import { manifests as iconPickerManifests } from "./property-editors/icon-picker/manifests.js";

// Every Elevator backoffice extension, registered by the single "bundle" extension in
// umbraco-package.json. Add each feature's manifests here.
export const manifests: Array<UmbExtensionManifest> = [
	...backofficeThemeManifests,
	...componentLabelManifests,
	...headingManifests,
	...iconPickerManifests,
];
