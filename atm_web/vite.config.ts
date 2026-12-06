import vue from '@vitejs/plugin-vue';
import { fileURLToPath, URL } from 'node:url';
import type { Plugin, Rule } from 'postcss';
import { defineConfig } from 'vite';
import vuetify from 'vite-plugin-vuetify';

const src = (path: string) => fileURLToPath(new URL(`./src/${path}`, import.meta.url));

// 1rem is 10px in this project but Vuetify's CSS assumes 16px,
// so its rem values are multiplied by 1.6 to keep its components the same size.
const vuetifyRemScale: Plugin = {
    postcssPlugin: 'vuetify-rem-scale',
    Once(root) {
        root.walkDecls((declaration) => {
            const file = (declaration.source?.input.file ?? '').replaceAll('\\', '/');

            if (!file.includes('/node_modules/vuetify/') || !declaration.value.includes('rem')) {
                return;
            }

            if ((declaration.parent as Rule | undefined)?.selector === 'html') {
                return;
            }

            declaration.value = declaration.value.replace(/(-?\d*\.?\d+)rem/g, (_match, amount: string) => {
                return `${Number((parseFloat(amount) * 1.6).toFixed(4))}rem`;
            });
        });
    },
};

// https://vite.dev/config/
export default defineConfig({
    plugins: [vue(), vuetify()],
    resolve: {
        alias: {
            '@components': src('components'),
            '@models': src('models'),
            '@pages': src('pages'),
            '@services': src('services'),
            '@styles': src('styles'),
            '@types': src('types'),
            '@': src(''),
        },
    },
    css: {
        postcss: {
            plugins: [vuetifyRemScale],
        },
    },
});
