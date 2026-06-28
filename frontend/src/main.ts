import { createApp } from 'vue'
import { createPinia } from 'pinia'
import router from './router'
import './style.css'
import App from './App.vue'
import PrimeVue from 'primevue/config'
import Aura from '@primeuix/themes/aura'
import Lara from '@primeuix/themes/lara'
import Nora from '@primeuix/themes/nora'
import Material from '@primeuix/themes/material'
import ToastService from 'primevue/toastservice'
import { useAuthStore } from './stores/auth'

const app = createApp(App)

// Créer Pinia
const pinia = createPinia()

// Utiliser Pinia AVANT router
app.use(pinia)
app.use(router)
app.use(PrimeVue, {
    theme: {
        preset: Aura,
    },
})
app.use(ToastService)

// Initialiser l'authentification au démarrage
const authStore = useAuthStore()
authStore.initializeAuth()

app.mount('#app')