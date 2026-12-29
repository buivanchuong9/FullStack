<script setup>
import { onMounted, reactive, ref } from 'vue'
import { useAuthStore } from '@/stores/auth'
import { useNotifyStore } from '@/stores/notify'
import * as accountService from '@/services/accountService'
import { getError } from '@/services/api'
import PageCard from '@/components/PageCard/PageCard.vue'
import SpecialistForm from '@/components/SpecialistForm/SpecialistForm.vue'

const auth = useAuthStore()
const notify = useNotifyStore()

const profile = ref({ fullName: '', email: '', phone: '' })
const passwords = reactive({ oldPassword: '', newPassword: '', confirm: '' })
const profileError = ref('')
const passwordError = ref('')

onMounted(async () => {
  try {
    profile.value = (await accountService.getAccount()).data
  } catch (e) {
    profileError.value = getError(e)
  }
})

async function saveProfile() {
  profileError.value = ''
  try {
    await accountService.updateAccount(profile.value)
    auth.setName(profile.value.fullName)
    notify.success('Đã cập nhật thông tin')
  } catch (e) {
    profileError.value = getError(e)
  }
}

async function savePassword() {
  passwordError.value = ''
  if (passwords.newPassword !== passwords.confirm) {
    passwordError.value = 'Mật khẩu nhập lại không khớp'
    return
  }
  try {
    await accountService.changePassword(passwords)
    Object.assign(passwords, { oldPassword: '', newPassword: '', confirm: '' })
    notify.success('Đã đổi mật khẩu')
  } catch (e) {
    passwordError.value = getError(e)
  }
}
</script>

<template>
  <v-row>
    <v-col cols="12" md="6">
      <PageCard title="Thông tin cá nhân" :error="profileError">
        <form @submit.prevent="saveProfile">
          <v-text-field v-model="profile.email" label="Email" disabled />
          <v-text-field v-model="profile.fullName" label="Họ tên" required />
          <v-text-field v-model="profile.phone" label="Số điện thoại" />
          <v-btn type="submit" color="primary">Lưu thay đổi</v-btn>
        </form>
      </PageCard>
    </v-col>
    <v-col cols="12" md="6">
      <PageCard title="Đổi mật khẩu" :error="passwordError">
        <form @submit.prevent="savePassword">
          <v-text-field v-model="passwords.oldPassword" label="Mật khẩu cũ" type="password" required />
          <v-text-field v-model="passwords.newPassword" label="Mật khẩu mới" type="password" minlength="6" required />
          <v-text-field v-model="passwords.confirm" label="Nhập lại mật khẩu mới" type="password" required />
          <v-btn type="submit" color="primary">Đổi mật khẩu</v-btn>
        </form>
      </PageCard>
    </v-col>
    <v-col v-if="auth.role === 'Specialist'" cols="12">
      <PageCard title="Hồ sơ giới thiệu" subtitle="Hiển thị công khai ở trang Bác sĩ">
        <SpecialistForm :id="auth.user.id" />
      </PageCard>
    </v-col>
  </v-row>
</template>

<style src="./ProfileView.css"></style>
