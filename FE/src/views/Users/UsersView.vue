<script setup>
import { computed, onMounted, ref } from 'vue'
import { useNotifyStore } from '@/stores/notify'
import * as userService from '@/services/userService'
import { getError, getFileUrl } from '@/services/api'
import { getInitial } from '@/utils/format'
import { usePagination } from '@/utils/usePagination'
import PageCard from '@/components/PageCard/PageCard.vue'
import StatRow from '@/components/StatRow/StatRow.vue'
import SpecialistForm from '@/components/SpecialistForm/SpecialistForm.vue'

const notify = useNotifyStore()
const users = ref([])
const keyword = ref('')
const tab = ref('')
const error = ref('')
const dialog = ref(false)
const form = ref({})
const profileId = ref(null) // bác sĩ đang sửa hồ sơ
// tách riêng việc đóng mở: đóng hộp thoại thì vẫn giữ id, tránh form tải lại với id rỗng
const profileDialog = ref(false)

function openProfile(id) {
  profileId.value = id
  profileDialog.value = true
}

// lưu xong thì tải lại bảng để thấy ảnh mới
async function onProfileSaved() {
  profileDialog.value = false
  await loadUsers()
}

const roles = [
  { title: 'Phụ huynh', value: 'Parent', color: 'primary' },
  { title: 'Bác sĩ', value: 'Specialist', color: 'secondary' },
  { title: 'Admin', value: 'Admin', color: 'grey' },
]
const roleOf = (value) => roles.find((r) => r.value === value)

const stats = computed(() => [
  { label: 'Tổng tài khoản', value: users.value.length },
  ...roles.map((r) => ({ label: r.title, value: users.value.filter((u) => u.role === r.value).length })),
])

const filtered = computed(() => {
  const text = (keyword.value || '').toLowerCase()
  return users.value.filter(
    (u) =>
      (!tab.value || u.role === tab.value) &&
      `${u.fullName} ${u.email} ${u.phone}`.toLowerCase().includes(text),
  )
})
const { page, pageCount, pageItems } = usePagination(filtered)

async function loadUsers() {
  try {
    users.value = (await userService.getUsers()).data
  } catch (e) {
    error.value = getError(e)
  }
}

onMounted(loadUsers)

// không truyền gì là thêm mới, truyền user là sửa
function openForm(user) {
  form.value = user
    ? { ...user, newPassword: '' }
    : { fullName: '', email: '', phone: '', password: '', role: 'Specialist' }
  error.value = ''
  dialog.value = true
}

async function save() {
  error.value = ''
  try {
    if (form.value.id) await userService.updateUser(form.value.id, form.value)
    else await userService.addUser(form.value)
    dialog.value = false
    notify.success('Đã lưu tài khoản')
    await loadUsers()
  } catch (e) {
    error.value = getError(e)
  }
}
</script>

<template>
  <StatRow :items="stats" />

  <PageCard title="Quản lý tài khoản" subtitle="Tài khoản bác sĩ do Admin tạo">
    <template #actions>
      <v-btn color="primary" prepend-icon="mdi-account-plus" @click="openForm()">Thêm tài khoản</v-btn>
    </template>

    <v-tabs v-model="tab" color="primary" class="mb-3">
      <v-tab value="">Tất cả</v-tab>
      <v-tab v-for="role in roles" :key="role.value" :value="role.value">{{ role.title }}</v-tab>
    </v-tabs>
    <v-text-field v-model="keyword" label="Tìm theo tên, email, số điện thoại" prepend-inner-icon="mdi-magnify" hide-details clearable class="mb-3" />

    <v-table>
      <thead>
        <tr>
          <th>Họ tên</th>
          <th>Email</th>
          <th>Điện thoại</th>
          <th>Vai trò</th>
          <th>Thao tác</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="user in pageItems" :key="user.id">
          <td class="text-no-wrap">
            <v-avatar :color="roleOf(user.role).color" size="32" class="mr-3">
              <v-img v-if="user.photoUrl" :src="getFileUrl(user.photoUrl)" :alt="user.fullName" cover />
              <template v-else>{{ getInitial(user.fullName) }}</template>
            </v-avatar>
            {{ user.fullName }}
          </td>
          <td>{{ user.email }}</td>
          <td>{{ user.phone || '—' }}</td>
          <td><v-chip size="small" :color="roleOf(user.role).color">{{ roleOf(user.role).title }}</v-chip></td>
          <td class="text-no-wrap"><v-btn size="small" variant="text" icon="mdi-pencil" title="Sửa tài khoản" @click="openForm(user)" />
            <v-btn
              v-if="user.role === 'Specialist'" size="small" variant="text" icon="mdi-card-account-details"
              title="Sửa hồ sơ giới thiệu" @click="openProfile(user.id)"
            /></td>
        </tr>
      </tbody>
    </v-table>
    <v-pagination v-if="pageCount > 1" v-model="page" :length="pageCount" :total-visible="7" class="mt-4" />
    <p v-if="filtered.length === 0" class="muted text-center py-6">Không tìm thấy tài khoản.</p>
  </PageCard>

  <v-dialog v-model="dialog" max-width="520">
    <PageCard :title="form.id ? 'Sửa tài khoản' : 'Thêm tài khoản'" :error="error">
      <form @submit.prevent="save">
        <v-select v-if="!form.id" v-model="form.role" :items="roles" label="Vai trò" />
        <v-text-field v-model="form.fullName" label="Họ tên" required />
        <v-text-field v-model="form.email" label="Email" type="email" :disabled="!!form.id" required />
        <v-text-field v-model="form.phone" label="Số điện thoại" />
        <v-text-field v-if="form.id" v-model="form.newPassword" label="Đặt lại mật khẩu (để trống nếu giữ nguyên)" type="password" />
        <v-text-field v-else v-model="form.password" label="Mật khẩu (ít nhất 6 ký tự)" type="password" minlength="6" required />
        <div class="d-flex justify-end ga-2">
          <v-btn variant="text" @click="dialog = false">Đóng</v-btn>
          <v-btn type="submit" color="primary">Lưu</v-btn>
        </div>
      </form>
    </PageCard>
  </v-dialog>

  <v-dialog v-model="profileDialog" max-width="680">
    <PageCard title="Hồ sơ giới thiệu bác sĩ">
      <SpecialistForm
        v-if="profileId !== null"
        :id="profileId" :key="profileId" closable
        @saved="onProfileSaved" @close="profileDialog = false"
      />
    </PageCard>
  </v-dialog>
</template>

<style src="./UsersView.css"></style>
