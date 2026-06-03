import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// During development the SPA calls relative "/api/..." URLs, which Vite proxies to the API.
// This keeps the frontend same-origin (no CORS juggling) and matches the production setup.
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      '/api': 'http://localhost:5080',
    },
  },
})
