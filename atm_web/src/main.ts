import '@mdi/font/css/materialdesignicons.css';
import { createApp } from 'vue';
import { createVuetify } from 'vuetify';
import 'vuetify/styles';
import '@styles/main.scss';
import App from './App.vue';

// Same green as --atm-color-primary in styles/main.scss
const vuetify = createVuetify({
    theme: {
        themes: {
            light: {
                colors: {
                    primary: '#0f7a5a',
                    success: '#0f7a5a',
                },
            },
        },
    },
});

createApp(App).use(vuetify).mount('#app');
