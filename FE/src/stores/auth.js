import { defineStore } from 'pinia'
import { computed, ref } from 'vue'
import * as authService from '@/services/authService'

// lưu thông tin người đăng nhập
export const useAuthStore = defineStore('auth', () => {
  const user = ref(JSON.parse(localStorage.getItem('user')))

  const isLoggedIn = computed(() => user.value !== null)
  const role = computed(() => user.value?.role)

  function save(data) {
    user.value = data.user
    localStorage.setItem('token', data.token)
    localStorage.setItem('user', JSON.stringify(data.user))
  }

  async function login(form) {
    const response = await authService.login(form)
    save(response.data)
  }

  async function register(form) {
    const response = await authService.register(form)
    save(response.data)
  }

  // cập nhật tên hiển thị sau khi sửa tài khoản
  function setName(fullName) {
    user.value = { ...user.value, fullName }
    localStorage.setItem('user', JSON.stringify(user.value))
  }

  function logout() {
    user.value = null
    localStorage.removeItem('token')
    localStorage.removeItem('user')
  }

  return { user, isLoggedIn, role, login, register, logout, setName }
})
