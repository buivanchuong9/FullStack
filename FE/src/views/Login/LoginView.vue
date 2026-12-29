<script setup>
import { reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { getError } from '@/services/api'
import * as rules from '@/utils/rules'
import AuthLayout from '@/components/AuthLayout/AuthLayout.vue'

const auth = useAuthStore()
const router = useRouter()

const form = reactive({ email: '', password: '' })
const error = ref('')
const loading = ref(false)
const showPassword = ref(false)

// tài khoản mẫu, bấm để điền nhanh khi demo
const demos = [
  { title: 'Phụ huynh', icon: 'mdi-account-child', email: 'phuhuynh@gmail.com' },
  { title: 'Bác sĩ', icon: 'mdi-stethoscope', email: 'chuyengia@gmail.com' },
  { title: 'Admin', icon: 'mdi-shield-account', email: 'admin@gmail.com' },
]

function fill(email) {
  form.email = email
  form.password = '123456'
}

async function submit(event) {
  const { valid } = await event // kết quả kiểm tra của v-form
  if (!valid) return

  error.value = ''
  loading.value = true
  try {
    await auth.login(form)
    router.push(auth.role === 'Parent' ? '/children' : '/dashboard')
  } catch (e) {
    error.value = getError(e)
  }
  loading.value = false
}
</script>

<template>
  <AuthLayout
    image="/images/dang-nhap.jpg"
    heading="Đồng hành cùng con từng ngày"
    :points="['Xem tiến bộ của con sau mỗi buổi', 'Đặt lịch đánh giá, tư vấn', 'Nhận bài tập luyện cùng con ở nhà']"
  >
    <h1>Chào mừng trở lại</h1>
    <p class="muted mb-6">Đăng nhập để tiếp tục.</p>
    <v-alert v-if="error" type="error" variant="tonal" class="mb-4">{{ error }}</v-alert>

    <v-form @submit.prevent="submit">
      <v-text-field v-model="form.email" label="Email" prepend-inner-icon="mdi-email-outline" :rules="[rules.required, rules.email]" />
      <v-text-field
        v-model="form.password" label="Mật khẩu" prepend-inner-icon="mdi-lock-outline" :rules="[rules.required]"
        :type="showPassword ? 'text' : 'password'"
        :append-inner-icon="showPassword ? 'mdi-eye-off' : 'mdi-eye'"
        @click:append-inner="showPassword = !showPassword"
      />
      <v-btn type="submit" color="primary" size="x-large" block :loading="loading">Đăng nhập</v-btn>
    </v-form>

    <p class="mt-5 text-center">Chưa có tài khoản? <RouterLink to="/register" class="auth-link">Đăng ký ngay</RouterLink></p>

    <div class="divider">hoặc dùng tài khoản mẫu</div>
    <div class="demo-row">
      <button v-for="demo in demos" :key="demo.email" type="button" @click="fill(demo.email)">
        <v-icon :icon="demo.icon" color="primary" />
        {{ demo.title }}
      </button>
    </div>
  </AuthLayout>
</template>

<style src="./LoginView.css"></style>
