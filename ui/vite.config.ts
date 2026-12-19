import { fileURLToPath } from 'node:url'
import vue from '@vitejs/plugin-vue'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [vue()],
  resolve: {
    alias: { '@': fileURLToPath(new URL('./src', import.meta.url)) },
  },
  server: {
    port: 5175,
    strictPort: true, // fail instead of silently moving to another port
    proxy: {
      '/api': 'http://localhost:8175', // TradeBlotter.Api
      '/hubs': { target: 'http://localhost:8175', ws: true },
    },
  },
})
