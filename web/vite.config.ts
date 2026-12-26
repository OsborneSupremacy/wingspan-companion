import react from "@vitejs/plugin-react";
import { defineConfig } from "vitest/config";

// There's no local API: /api goes to the live one, which only reads.
const proxy = { "/api": { target: "https://wingspan.ahzborn.com", changeOrigin: true } };

export default defineConfig({
  plugins: [react()],
  build: {
    // Small icons are built into the script. Fonts can't be, because the site's content security policy
    // only allows them from a file.
    assetsInlineLimit: (path) => (path.endsWith(".svg") ? undefined : false),
  },
  // The icons are in ../assets, shared with the PDF.
  server: { port: 5173, strictPort: true, proxy, fs: { allow: [".."] } },
  preview: {
    port: 4173,
    strictPort: true,
    proxy,
    // The policy CloudFront sends (iac/cloudfront.tf), so a violation shows up before a deploy.
    headers: {
      "Content-Security-Policy":
        "default-src 'self'; style-src 'self' 'unsafe-inline'; img-src 'self' data:; object-src 'none'; base-uri 'none'; form-action 'self'; frame-ancestors 'none'",
    },
  },
  test: { environment: "jsdom" },
});
