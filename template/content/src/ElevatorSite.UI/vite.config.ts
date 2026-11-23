import tailwindcss from "@tailwindcss/vite";
import { defineConfig } from "vite";

// Builds src/main.ts (and the CSS it imports) into wwwroot/assets, which the site serves at /assets/.
// wwwroot is build output only: it's emptied on every build. Files in static/ are copied as they are.
export default defineConfig({
	base: "/assets/",
	publicDir: "static",
	build: {
		outDir: "wwwroot/assets",
		emptyOutDir: true,
		sourcemap: true,
		rollupOptions: {
			input: "src/main.ts",
			output: {
				// Entry files keep plain names, so views can link to them; asp-append-version busts the cache.
				entryFileNames: "[name].js",
				assetFileNames: (asset) => (asset.names[0]?.endsWith(".css") ? "[name][extname]" : "[name]-[hash][extname]"),
			},
		},
	},
	plugins: [tailwindcss()],
});
