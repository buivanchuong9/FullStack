<script setup>
import { computed, onMounted, ref } from 'vue'
import { useAuthStore } from '@/stores/auth'
import { useNotifyStore } from '@/stores/notify'
import * as childService from '@/services/childService'
import { getUsers } from '@/services/userService'
import { getError } from '@/services/api'
import { formatDate, getAge, getInitial } from '@/utils/format'
import { usePagination } from '@/utils/usePagination'
import PageCard from '@/components/PageCard/PageCard.vue'
import StatRow from '@/components/StatRow/StatRow.vue'

const auth = useAuthStore()
const notify = useNotifyStore()
const children = ref([])
const specialists = ref([])
const error = ref('')
const loading = ref(true)

const keyword = ref('')
const gender = ref('Tất cả')

const dialog = ref(false)
const form = ref({})

// lọc theo tên trẻ / phụ huynh và giới tính
const filtered = computed(() => {
  const text = (keyword.value || '').toLowerCase()
  return children.value.filter(
    (c) =>
      (c.fullName.toLowerCase().includes(text) || c.parentName.toLowerCase().includes(text)) &&
      (gender.value === 'Tất cả' || c.gender === gender.value),
  )
})

const stats = computed(() => {
  const assigned = children.value.filter((c) => c.specialistId).length
  return [
    { label: 'Tổng số hồ sơ', value: children.value.length },
    { label: 'Đã phân công bác sĩ', value: assigned },
    { label: 'Chưa phân công', value: children.value.length - assigned },
    { label: 'Bé trai / bé gái', value: `${children.value.filter((c) => c.gender === 'Nam').length} / ${children.value.filter((c) => c.gender === 'Nữ').length}` },
  ]
})

// gọi API rồi tải lại danh sách, có lỗi thì hiện ra
async function run(action, message) {
  error.value = ''
  try {
    await action()
    if (message) notify.success(message)
  } catch (e) {
    error.value = getError(e)
  }
  try {
    children.value = (await childService.getChildren()).data
  } catch (e) {
    error.value = getError(e)
  }
  loading.value = false
}

onMounted(() =>
  run(async () => {
    if (auth.role === 'Admin') specialists.value = (await getUsers('Specialist')).data
  }),
)
const { page, pageCount, pageItems } = usePagination(filtered)

// mở form: không truyền gì là thêm mới, truyền child là sửa
function openForm(child) {
  form.value = child ? { ...child } : { fullName: '', birthDate: '', gender: 'Nam', note: '', address: '' }
  error.value = ''
  dialog.value = true
}

function save() {
  run(async () => {
    if (form.value.id) await childService.updateChild(form.value.id, form.value)
    else await childService.addChild(form.value)
    dialog.value = false
  }, 'Đã lưu hồ sơ')
}

function remove(child) {
  if (!confirm(`Xóa hồ sơ ${child.fullName}? Lịch hẹn và buổi học của trẻ cũng bị xóa.`)) return
  run(() => childService.deleteChild(child.id), 'Đã xóa hồ sơ')
}

function assign(id, specialistId) {
  run(() => childService.assignSpecialist(id, specialistId), 'Đã cập nhật phân công')
}
</script>

<template>
  <StatRow :items="stats" />

  <PageCard title="Hồ sơ trẻ" subtitle="Thông tin và tình trạng ngôn ngữ của từng bé" :error="error">
    <template #actions>
      <v-btn v-if="auth.role === 'Parent'" color="primary" prepend-icon="mdi-plus" @click="openForm()">
        Thêm hồ sơ
      </v-btn>
    </template>

    <v-row dense class="mb-2">
      <v-col cols="12" sm="8">
        <v-text-field v-model="keyword" label="Tìm theo tên trẻ hoặc phụ huynh" prepend-inner-icon="mdi-magnify" hide-details clearable />
      </v-col>
      <v-col cols="12" sm="4">
        <v-select v-model="gender" :items="['Tất cả', 'Nam', 'Nữ']" label="Giới tính" hide-details />
      </v-col>
    </v-row>

    <v-progress-linear v-if="loading" indeterminate color="primary" />
    <v-table v-else>
      <thead>
        <tr>
          <th>Trẻ</th>
          <th>Ngày sinh</th>
          <th>Tình trạng</th>
          <th>Phụ huynh</th>
          <th>Bác sĩ</th>
          <th>Thao tác</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="child in pageItems" :key="child.id">
          <td class="text-no-wrap">
            <div class="d-flex align-center ga-3">
              <v-avatar color="primary" size="36">{{ getInitial(child.fullName) }}</v-avatar>
              <div>
                <p class="font-weight-bold">{{ child.fullName }}</p>
                <p class="text-caption muted">{{ child.gender }} · {{ getAge(child.birthDate) }}</p>
              </div>
            </div>
          </td>
          <td class="text-no-wrap">{{ formatDate(child.birthDate) }}</td>
          <td style="min-width: 180px">{{ child.note }}</td>
          <td class="text-no-wrap">
            <p>{{ child.parentName }}</p>
            <p class="text-caption muted">{{ child.parentPhone }}</p>
          </td>
          <td>
            <v-select
              v-if="auth.role === 'Admin'"
              :model-value="child.specialistId"
              :items="specialists"
              item-title="fullName"
              item-value="id"
              placeholder="Chưa phân công"
              density="compact"
              min-width="210"
              hide-details
              clearable
              @update:model-value="(value) => assign(child.id, value)"
            />
            <span v-else>{{ child.specialistName || 'Chưa phân công' }}</span>
          </td>
          <td class="text-no-wrap">
            <v-btn size="small" variant="tonal" color="primary" :to="`/children/${child.id}`">Tiến độ</v-btn>
            <template v-if="auth.role !== 'Specialist'">
              <v-btn size="small" variant="text" icon="mdi-pencil" title="Sửa" @click="openForm(child)" />
              <v-btn size="small" variant="text" icon="mdi-delete" title="Xóa" color="error" @click="remove(child)" />
            </template>
          </td>
        </tr>
      </tbody>
    </v-table>
    <v-pagination v-if="pageCount > 1" v-model="page" :length="pageCount" :total-visible="7" class="mt-4" />
    <p v-if="!loading && filtered.length === 0" class="muted text-center py-6">Không có hồ sơ nào.</p>
  </PageCard>

  <v-dialog v-model="dialog" max-width="600">
    <PageCard :title="form.id ? 'Sửa hồ sơ' : 'Thêm hồ sơ'" :error="error">
      <form @submit.prevent="save">
        <v-text-field v-model="form.fullName" label="Họ tên trẻ" required />
        <v-row dense>
          <v-col cols="7"><v-text-field v-model="form.birthDate" label="Ngày sinh" type="date" required /></v-col>
          <v-col cols="5"><v-select v-model="form.gender" label="Giới tính" :items="['Nam', 'Nữ']" /></v-col>
        </v-row>
        <v-textarea v-model="form.note" label="Tình trạng ngôn ngữ" hint="Ví dụ: đã nói được những từ nào, khó khăn gì" persistent-hint rows="2" />
        <v-text-field v-model="form.address" label="Địa chỉ" class="mt-3" />
        <v-alert type="info" variant="tonal" density="compact">
          Đánh giá ban đầu và mục tiêu can thiệp sẽ do bác sĩ điền sau buổi khám. Phụ huynh chỉ cần ghi những gì mình thấy ở con.
        </v-alert>
        <div class="d-flex justify-end ga-2 mt-4">
          <v-btn variant="text" @click="dialog = false">Đóng</v-btn>
          <v-btn type="submit" color="primary">Lưu</v-btn>
        </div>
      </form>
    </PageCard>
  </v-dialog>
</template>

<style src="./ChildrenView.css"></style>
