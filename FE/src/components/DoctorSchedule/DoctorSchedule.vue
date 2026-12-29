<!-- Lịch hẹn của bác sĩ: tải dữ liệu, đổi trạng thái, lỗi thì rollback -->
<script setup>
import { onMounted, ref } from 'vue'
import { useAuthStore } from '@/stores/auth'
import { useNotifyStore } from '@/stores/notify'
import { changeAppointmentStatus, getAppointments } from '@/services/appointmentService'
import { getError } from '@/services/api'
import { formatDate, formatTime, statusColors } from '@/utils/format'
import KanbanBoard from '@/components/KanbanBoard/KanbanBoard.vue'
import ConfirmDialog from '@/components/ConfirmDialog/ConfirmDialog.vue'

const auth = useAuthStore()
const notify = useNotifyStore()
const appointments = ref([])
const error = ref('')
const pending = ref(null) // thay đổi đang chờ bấm Đồng ý

// lịch chờ duyệt do admin xử lý, bác sĩ chỉ thấy lịch đã duyệt
const columns = Object.keys(statusColors).filter((status) => status !== 'Chờ xác nhận')

async function load() {
  appointments.value = (await getAppointments()).data
}

// được chuyển từ trạng thái nào sang trạng thái nào (BE cũng kiểm tra giống vậy)
const rules = {
  'Đã xác nhận': ['Hoàn thành', 'Đã hủy'],
}
const canMove = (item, status) => !!rules[item.status]?.includes(status)

async function move({ item, status }) {
  pending.value = null
  error.value = ''

  const oldStatus = item.status
  item.status = status // đổi ngay trên màn hình cho nhanh

  try {
    await changeAppointmentStatus(item.id, status)
    notify.success('Đã cập nhật lịch hẹn')
  } catch (e) {
    item.status = oldStatus // rollback: trả thẻ về cột cũ
    error.value = `${getError(e)}. Đã trả thẻ về "${oldStatus}".`
  }
}

onMounted(async () => {
  try {
    await load()
  } catch (e) {
    error.value = getError(e)
  }
})
</script>

<template>
  <h1 class="text-h5 mb-4">Lịch hẹn của tôi</h1>
  <v-alert v-if="error" type="error" variant="tonal" closable class="mb-4" @click:close="error = ''">{{ error }}</v-alert>

  <KanbanBoard
    :columns="columns" :items="appointments" :can-move="canMove"
    @move="(item, status) => (pending = { item, status })"
  >
    <template #card="{ item }">
      <strong>{{ item.childName }}</strong>
      <p>{{ item.type }}, {{ formatTime(item.time) }} {{ formatDate(item.time) }}</p>
      <p class="muted">PH {{ item.parentName }} {{ item.parentPhone }}</p>
      <p v-if="item.note" class="muted">Ghi chú: {{ item.note }}</p>
      <RouterLink v-if="item.childSpecialistId === auth.user.id" :to="`/children/${item.childId}`" draggable="false">
        Hồ sơ
      </RouterLink>

      <!-- cho màn hình cảm ứng, không kéo thả được -->
      <div v-if="rules[item.status]" class="mt-1">
        <v-btn
          v-for="status in rules[item.status]" :key="status" size="x-small" variant="text" color="primary"
          @click="pending = { item, status }"
        >
          {{ status === 'Đã hủy' ? 'Hủy' : 'Hoàn thành' }}
        </v-btn>
      </div>
    </template>
  </KanbanBoard>

  <ConfirmDialog
    :message="pending && `Chuyển lịch của ${pending.item.childName} sang &quot;${pending.status}&quot;?`"
    @confirm="move(pending)" @cancel="pending = null"
  />
</template>

<style src="./DoctorSchedule.css"></style>
