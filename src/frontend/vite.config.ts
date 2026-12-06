import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'

export default defineConfig({
  plugins: [react(), tailwindcss()],
  server: {
    // Not Vite's default 5173, which KnowledgeNetwork-Code's page server takes: both run at once.
    port: 5180,
    strictPort: true,
    // The API is a separate process on port 5100. Proxying keeps the browser on a single
    // origin, so pages fetch "/api/..." during development exactly as they would once the
    // two are served together.
    proxy: {
      '/api': {
        target: 'http://localhost:5100',
        changeOrigin: true,
      },
    },
  },
})
