import { defineStore } from 'pinia'
import { ref } from 'vue'

// thông báo nhỏ ở góc màn hình sau khi lưu, xóa...
export const useNotifyStore = defineStore('notify', () => {
  const show = ref(false)
  const message = ref('')

  function success(text) {
    message.value = text
    show.value = true
  }

  return { show, message, success }
})
