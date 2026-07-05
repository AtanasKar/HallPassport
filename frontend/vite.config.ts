import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      '/api': {
        target: process.env.API_HTTPS || process.env.API_HTTP || 'http://localhost:5441',
        changeOrigin: true,
        secure: false,
      }
    }
  }
});
