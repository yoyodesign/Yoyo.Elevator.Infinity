import { defineConfig, type Plugin } from "vite";

// Builds the backoffice extensions into ../wwwroot, which the Razor Class Library serves
// at /App_Plugins/Yoyo.Elevator/. wwwroot is build output only: it's emptied on every build.
const basePath = "/App_Plugins/Yoyo.Elevator";

// The package version comes from MSBuild (see Yoyo.Elevator.Core.csproj), so the
// backoffice's Packages section shows the same version as the NuGet package.
const version = process.env.ELEVATOR_VERSION ?? "0.0.0-dev";

function umbracoPackageManifest(): Plugin {
	return {
		name: "umbraco-package-manifest",
		generateBundle() {
			const manifest = {
				id: "Yoyo.Elevator",
				name: "Yoyo Elevator",
				version,
				allowTelemetry: false,
				// Public, so the login screen also runs the backoffice theme (see src/backoffice-theme).
				allowPublicAccess: true,
				extensions: [
					{
						type: "bundle",
						alias: "Yoyo.Elevator.Bundle",
						name: "Yoyo Elevator Bundle",
						js: `${basePath}/elevator.js`,
					},
				],
			};

			this.emitFile({
				type: "asset",
				fileName: "umbraco-package.json",
				source: JSON.stringify(manifest, null, "\t") + "\n",
			});
		},
	};
}

export default defineConfig({
	build: {
		lib: {
			entry: "src/manifests.ts",
			formats: ["es"],
			fileName: "elevator",
		},
		outDir: "../wwwroot",
		emptyOutDir: true,
		sourcemap: true,
		rollupOptions: {
			// Provided by the backoffice at runtime, never bundled.
			external: [/^@umbraco/],
		},
	},
	plugins: [umbracoPackageManifest()],
});
