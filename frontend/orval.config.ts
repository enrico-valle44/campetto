import { defineConfig } from "orval";

export default defineConfig({
  campetto: {
    input: {
      // The contract exported by the backend build
      target: "../openapi/openapi.json",
    },
    output: {
      // One folder per OpenAPI tag (i.e. per backend controller)
      mode: "tags-split",
      target: "src/api/generated/campetto.ts",
      schemas: "src/api/generated/model",
      client: "react-query",
      // Delete old generated files before writing the new ones
      clean: true,
      override: {
        // Every request goes through our fetch wrapper
        mutator: {
          path: "./src/lib/http.ts",
          name: "customFetch",
        },
        // Return the response body only, not { status, data, headers }
        fetch: {
          includeHttpResponseReturnType: false,
        },
      },
    },
  },
});
