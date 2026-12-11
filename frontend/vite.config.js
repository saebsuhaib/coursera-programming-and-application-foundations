import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// Frontend configuration
export default defineConfig({
    plugins: [react()],
    server: {
        proxy: {
            '/api': 'http://localhost:5041'
        }
    }
})