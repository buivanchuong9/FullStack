<script setup>
import { reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { getError } from '@/services/api'
import * as rules from '@/utils/rules'
import AuthLayout from '@/components/AuthLayout/AuthLayout.vue'

const auth = useAuthStore()
const router = useRouter()

const form = reactive({ fullName: '', email: '', phone: '', password: '' })
const confirmPassword = ref('')
const showPassword = ref(false)
const error = ref('')
const loading = ref(false)

const samePassword = (value) => value === form.password || 'Mật khẩu nhập lại không khớp'

async function submit(event) {
  const { valid } = await event
  if (!valid) return

  error.value = ''
  loading.value = true
  try {
    await auth.register(form)
    router.push('/children')
  } catch (e) {
    error.value = getError(e)
  }
  loading.value = false
}
</script>

<template>
  <AuthLayout
    reverse
    image="/images/dang-ky.jpg"
    heading="Bắt đầu hành trình cùng con"
    :points="['Tạo hồ sơ cho con', 'Chọn lịch đánh giá phù hợp', 'Theo dõi kế hoạch can thiệp']"
  >
    <h1>Tạo tài khoản phụ huynh</h1>
    <p class="muted mb-6">Chỉ mất khoảng một phút.</p>
    <v-alert v-if="error" type="error" variant="tonal" class="mb-4">{{ error }}</v-alert>

    <v-form @submit.prevent="submit">
      <v-text-field v-model="form.fullName" label="Họ và tên" prepend-inner-icon="mdi-account-outline" :rules="[rules.required]" />
      <v-text-field v-model="form.email" label="Email" prepend-inner-icon="mdi-email-outline" :rules="[rules.required, rules.email]" />
      <v-text-field v-model="form.phone" label="Số điện thoại (không bắt buộc)" prepend-inner-icon="mdi-phone-outline" :rules="[rules.phone]" />
      <v-text-field
        v-model="form.password" label="Mật khẩu" prepend-inner-icon="mdi-lock-outline" :rules="[rules.password]"
        :type="showPassword ? 'text' : 'password'"
        :append-inner-icon="showPassword ? 'mdi-eye-off' : 'mdi-eye'"
        @click:append-inner="showPassword = !showPassword"
      />
      <v-text-field
        v-model="confirmPassword" label="Nhập lại mật khẩu" prepend-inner-icon="mdi-lock-check-outline"
        :type="showPassword ? 'text' : 'password'" :rules="[samePassword]"
      />
      <v-btn type="submit" color="primary" size="x-large" block :loading="loading">Đăng ký</v-btn>
    </v-form>

    <p class="mt-5 text-center">Đã có tài khoản? <RouterLink to="/login" class="auth-link">Đăng nhập</RouterLink></p>
  </AuthLayout>
</template>

<style src="./RegisterView.css"></style>
