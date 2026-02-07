import { defineConfig } from 'vite'
import tailwindcss from '@tailwindcss/vite'
    export default defineConfig({
        css: {
          postcss: './postcss.config.js', // Assure-toi que PostCSS est bien configuré
        },
})