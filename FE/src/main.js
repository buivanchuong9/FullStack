import 'vuetify/styles'
import '@mdi/font/css/materialdesignicons.css'
import '@fontsource/be-vietnam-pro/400.css'
import '@fontsource/be-vietnam-pro/500.css'
import '@fontsource/be-vietnam-pro/600.css'
import '@fontsource/be-vietnam-pro/700.css'
import './assets/style.css' // đặt sau cùng để ghi đè style của Vuetify
import './assets/animations.css'

import { createApp } from 'vue'
import { createPinia } from 'pinia'
import { createVuetify } from 'vuetify'
import * as components from 'vuetify/components'
import * as directives from 'vuetify/directives'

import App from './App.vue'
import router from './router'
import { reveal } from './directives/reveal'

const vuetify = createVuetify({
  components,
  directives,
  // bảng màu của trung tâm, đổi ở đây là đổi cả web
  theme: {
    defaultTheme: 'center',
    themes: {
      center: {
        colors: {
          background: '#FFFFFF',
          surface: '#FFFFFF',
          primary: '#0077C8',
          secondary: '#C8651B',
          success: '#2E7D32',
          error: '#C62828',
        },
      },
    },
  },
  // giá trị mặc định cho các component
  defaults: {
    VBtn: { variant: 'flat' },
    VTextField: { variant: 'outlined', density: 'comfortable' },
    VSelect: { variant: 'outlined', density: 'comfortable' },
    VTextarea: { variant: 'outlined', density: 'comfortable' },
  },
})

const app = createApp(App)

app.use(createPinia()) // pinia phải khai báo trước router
app.use(router)
app.use(vuetify)
app.directive('reveal', reveal) // dùng: v-reveal

app.mount('#app')

// đổi tài khoản ở tab khác thì tab này tải lại, tránh menu người này mà token người kia
window.addEventListener('storage', (event) => {
  if (event.key === 'user' || event.key === null) location.reload()
})
