<script setup>
import { computed } from 'vue'
import { RouterView, useRouter } from 'vue-router'
import { useDisplay } from 'vuetify'
import { useAuthStore } from '@/stores/auth'
import { useNotifyStore } from '@/stores/notify'
import { center } from '@/utils/center'

const auth = useAuthStore()
const notify = useNotifyStore()
const router = useRouter()
const { mdAndUp, lgAndUp } = useDisplay() // màn hình nhỏ thì gom menu lại

const roleNames = { Parent: 'Phụ huynh', Specialist: 'Bác sĩ', Admin: 'Admin' }

// menu thay đổi theo vai trò
const menu = computed(() => {
  const items = [
    { title: 'Trang chủ', to: '/' },
    { title: 'Chương trình', to: '/services' },
    { title: 'Bác sĩ', to: '/specialists' },
  ]
  if (!auth.isLoggedIn) return items

  // phụ huynh không cần trang tổng quan, chỉ quan tâm hồ sơ và lịch của con
  if (auth.role !== 'Parent') items.push({ title: 'Tổng quan', to: '/dashboard' })
  items.push({ title: 'Hồ sơ trẻ', to: '/children' })
  items.push({ title: 'Lịch hẹn', to: '/appointments' })
  if (auth.role === 'Admin') {
    items.push({ title: 'Tài khoản', to: '/users' })
  }
  return items
})

function logout() {
  auth.logout()
  router.push('/login')
}
</script>

<template>
  <v-app>
    <!-- trang đăng nhập, đăng ký đứng riêng -->
    <v-main v-if="$route.meta.blank">
      <RouterView :key="$route.path" />
    </v-main>

    <template v-else>
    <v-app-bar flat :height="mdAndUp ? 112 : 76" class="header">
      <div class="d-flex flex-column w-100">
      <div v-if="mdAndUp" class="topbar">
        <v-container>
          <span><v-icon icon="mdi-phone" size="15" />{{ center.hotline }}</span>
          <span><v-icon icon="mdi-map-marker" size="15" />{{ center.address }}</span>
          <v-spacer />
          <span><v-icon icon="mdi-clock-outline" size="15" />{{ center.hours }}</span>
        </v-container>
      </div>
      <v-container class="d-flex align-center py-0" style="height: 76px">
        <RouterLink to="/" class="logo mr-8">
          <span class="logo-mark"><v-icon icon="mdi-sprout" size="24" /></span>
          <span>
            <strong>Mầm Nói</strong>
            <small>Trung tâm can thiệp trẻ</small>
          </span>
        </RouterLink>

        <nav v-if="lgAndUp">
          <RouterLink v-for="item in menu" :key="item.to" :to="item.to" class="nav-link">
            {{ item.title }}
          </RouterLink>
        </nav>
        <v-spacer />

        <template v-if="auth.isLoggedIn">
          <v-btn variant="text" to="/profile" prepend-icon="mdi-account-circle" class="mr-2">
            <span v-if="mdAndUp">{{ roleNames[auth.role] }}</span>
          </v-btn>
          <v-btn variant="outlined" color="primary" size="small" @click="logout">Đăng xuất</v-btn>
        </template>
        <template v-else>
          <v-btn to="/login" variant="text" color="primary" class="mr-2">Đăng nhập</v-btn>
          <v-btn v-if="mdAndUp" to="/register" color="secondary">Đăng ký tư vấn</v-btn>
        </template>

        <v-menu v-if="!lgAndUp">
          <template #activator="{ props }">
            <v-btn v-bind="props" icon="mdi-menu" variant="text" />
          </template>
          <v-list>
            <v-list-item v-for="item in menu" :key="item.to" :to="item.to" :title="item.title" />
          </v-list>
        </v-menu>
      </v-container>
      </div>
    </v-app-bar>

    <v-main>
      <!-- trang chủ tràn viền, các trang khác nằm trong container -->
      <RouterView v-if="$route.path === '/'" />
      <v-container v-else class="py-8">
        <!-- đổi key theo đường dẫn để mỗi lần sang trang chạy lại hiệu ứng -->
        <div :key="$route.path" class="page-in">
          <RouterView />
        </div>
      </v-container>
    </v-main>

    <footer class="footer py-12">
      <v-container>
        <v-row>
          <v-col cols="12" md="6">
            <h3 class="mb-3">Trung tâm Mầm Nói</h3>
            <p class="text-body-2" style="max-width: 360px">
              Đánh giá, can thiệp và đồng hành cùng gia đình có trẻ chậm nói.
            </p>
            <p class="text-body-2 mt-4"><v-icon icon="mdi-map-marker" size="16" class="mr-2" />{{ center.address }}</p>
            <p class="text-body-2"><v-icon icon="mdi-phone" size="16" class="mr-2" />{{ center.hotline }}</p>
            <p class="text-body-2"><v-icon icon="mdi-email" size="16" class="mr-2" />{{ center.email }}</p>
          </v-col>
          <v-col cols="12" md="3">
            <p class="footer-title">Khám phá</p>
            <p v-for="item in menu" :key="item.to" class="text-body-2 mb-1">
              <RouterLink :to="item.to">{{ item.title }}</RouterLink>
            </p>
          </v-col>
          <v-col cols="12" md="3">
            <p class="footer-title">Thông tin</p>
            <p class="text-body-2">Bài tập lớn môn học.</p>
            <p class="text-body-2">Ảnh minh họa. <a href="/images/nguon.txt" target="_blank"><u>Nguồn ảnh</u></a></p>
          </v-col>
        </v-row>
      </v-container>
    </footer>

    <div class="floating">
      <v-btn icon="mdi-phone" color="primary" size="large" elevation="6" aria-label="Gọi hotline" :href="`tel:${center.hotline.replace(/\s/g, '')}`" />
      <v-btn icon="mdi-calendar-check" color="secondary" size="large" elevation="6" aria-label="Đặt lịch" :to="auth.isLoggedIn ? '/appointments' : '/login'" />
    </div>

    </template>

    <v-snackbar v-model="notify.show" color="success" timeout="2500" location="bottom right">
      {{ notify.message }}
    </v-snackbar>
  </v-app>
</template>

<style src="./App.css"></style>
