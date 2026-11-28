import { defineConfig } from 'vitest/config';
import react from '@vitejs/plugin-react';

export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    // Falha em vez de trocar de porta: a API libera CORS apenas para http://localhost:5173.
    strictPort: true,
  },
  test: {
    environment: 'node',
  },
});
