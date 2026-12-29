<script setup>
import { computed, onMounted, ref } from 'vue'
import { useAuthStore } from '@/stores/auth'
import { useNotifyStore } from '@/stores/notify'
import * as appointmentService from '@/services/appointmentService'
import { getChildren } from '@/services/childService'
import { getUsers } from '@/services/userService'
import { getError } from '@/services/api'
import { formatTime, statusColors } from '@/utils/format'
import { usePagination } from '@/utils/usePagination'
import PageCard from '@/components/PageCard/PageCard.vue'
import StatRow from '@/components/StatRow/StatRow.vue'
import DoctorSchedule from '@/components/DoctorSchedule/DoctorSchedule.vue'
import BookingForm from '@/components/BookingForm/BookingForm.vue'
import ConfirmDialog from '@/components/ConfirmDialog/ConfirmDialog.vue'

const auth = useAuthStore()
const notify = useNotifyStore()
const appointments = ref([])
const children = ref([])
const specialists = ref([])
const statuses = Object.keys(statusColors)
const tab = ref('Tất cả')
const error = ref('')
const loading = ref(true)
const dialog = ref(false)

const countBy = (status) => appointments.value.filter((a) => a.status === status).length
const stats = computed(() => statuses.map((s) => ({ label: s, value: countBy(s) })))

// lịch chờ duyệt xếp lên đầu để admin xử lý trước
const filtered = computed(() =>
  appointments.value
    .filter((a) => tab.value === 'Tất cả' || a.status === tab.value)
    .sort((a, b) => (b.status === 'Chờ xác nhận') - (a.status === 'Chờ xác nhận')),
)

// bác sĩ đã được duyệt lịch khác cùng giờ thì không cho chọn
function doctorOptions(item) {
  return specialists.value.map((doctor) => {
    const busy = appointments.value.some(
      (a) => a.id !== item.id && a.specialistId === doctor.id && a.time === item.time && a.status === 'Đã xác nhận',
    )
    return { ...doctor, props: { disabled: busy, subtitle: busy ? 'Đã có lịch giờ này' : 'Còn trống' } }
  })
}
const { page, pageCount, pageItems } = usePagination(filtered)

async function run(action, message) {
  error.value = ''
  try {
    await action()
    if (message) notify.success(message)
  } catch (e) {
    error.value = getError(e)
  }
  // luôn tải lại để danh sách đúng với dữ liệu trên server
  try {
    appointments.value = (await appointmentService.getAppointments()).data
  } catch (e) {
    error.value = getError(e)
  }
  loading.value = false
}

onMounted(() => {
  if (auth.role === 'Specialist') return // bảng Kanban tự tải dữ liệu
  run(async () => {
    if (auth.role === 'Parent') children.value = (await getChildren()).data
    if (auth.role === 'Admin') specialists.value = (await getUsers('Specialist')).data
  })
})

function openForm() {
  error.value = ''
  dialog.value = true
}

function book(data) {
  run(async () => {
    await appointmentService.addAppointment(data)
    dialog.value = false
  }, 'Đã gửi yêu cầu đặt lịch')
}

// mọi thay đổi đều hỏi lại: lưu việc cần làm vào pending, bấm Đồng ý mới chạy
const pending = ref(null)

function ask(message, action, done) {
  pending.value = { message, action, done }
}

function accept() {
  const { action, done } = pending.value
  pending.value = null
  run(action, done)
}

// admin đổi trạng thái hoặc bác sĩ của một lịch
function update(item, changes, question) {
  const data = { status: item.status, specialistId: item.specialistId, ...changes }
  ask(question, () => appointmentService.updateAppointment(item.id, data), 'Đã cập nhật lịch hẹn')
}

function changeStatus(item, status) {
  if (status === item.status) return
  update(item, { status }, `Chuyển lịch của ${item.childName} từ "${item.status}" sang "${status}"?`)
}

function changeSpecialist(item, specialistId) {
  if ((specialistId ?? null) === (item.specialistId ?? null)) return
  const name = specialists.value.find((s) => s.id === specialistId)?.fullName
  const question = name
    ? `Phân công ${name} cho lịch của ${item.childName}?`
    : `Bỏ phân công bác sĩ khỏi lịch của ${item.childName}?`
  update(item, { specialistId }, question)
}

function cancel(item) {
  ask(
    `Hủy lịch ${item.type.toLowerCase()} của ${item.childName}?`,
    () => appointmentService.cancelAppointment(item.id),
    'Đã hủy lịch',
  )
}

// lịch đã kết thúc thì khóa
const isClosed = (item) => ['Hoàn thành', 'Đã hủy'].includes(item.status)

const day = (time) => new Date(time).getDate()
const month = (time) => `Th ${new Date(time).getMonth() + 1}/${new Date(time).getFullYear()}`
</script>

<template>
  <!-- bác sĩ dùng bảng Kanban, phụ huynh và admin dùng danh sách -->
  <DoctorSchedule v-if="auth.role === 'Specialist'" />

  <template v-else>
    <StatRow :items="stats" />

    <PageCard title="Lịch đánh giá / tư vấn" subtitle="Lịch mới đặt sẽ chờ trung tâm xác nhận" :error="error">
    <template #actions>
      <v-btn v-if="auth.role === 'Parent'" color="primary" prepend-icon="mdi-calendar-plus" @click="openForm">
        Đặt lịch
      </v-btn>
    </template>

    <v-tabs v-model="tab" color="primary" class="mb-2">
      <v-tab v-for="name in ['Tất cả', ...statuses]" :key="name" :value="name">{{ name }}</v-tab>
    </v-tabs>

    <v-progress-linear v-if="loading" indeterminate color="primary" />

    <v-row v-for="item in pageItems" :key="item.id" class="row-item ma-0" align="center">
      <v-col cols="12" md="5" class="d-flex ga-4 px-0">
        <div class="date-box">
          <span>{{ month(item.time) }}</span>
          <strong>{{ day(item.time) }}</strong>
        </div>
        <div>
          <p class="font-weight-bold">{{ item.type }} · {{ formatTime(item.time) }}</p>
          <p class="text-body-2">Bé {{ item.childName.replace('Bé ', '') }} — PH {{ item.parentName }} {{ item.parentPhone }}</p>
          <p v-if="item.note" class="text-body-2 muted">Ghi chú: {{ item.note }}</p>
        </div>
      </v-col>

      <template v-if="auth.role === 'Admin'">
        <v-col cols="12" sm="6" md="3">
          <v-select
            :model-value="item.specialistId" :items="doctorOptions(item)" item-title="fullName" item-value="id" item-props="props"
            label="Bác sĩ" density="compact" hide-details clearable
            :disabled="isClosed(item)"
            @update:model-value="(value) => changeSpecialist(item, value)"
          />
        </v-col>
        <v-col cols="12" sm="6" md="2">
          <v-select
            :model-value="item.status" :items="statuses" label="Trạng thái" density="compact" hide-details
            :disabled="isClosed(item)"
            @update:model-value="(value) => changeStatus(item, value)"
          />
        </v-col>
        <v-col cols="12" md="2" class="text-md-right">
          <v-btn v-if="item.status === 'Chờ xác nhận'" color="primary" size="small" @click="changeStatus(item, 'Đã xác nhận')">
            Phê duyệt
          </v-btn>
        </v-col>
      </template>

      <template v-else>
        <v-col cols="12" sm="6" md="4">
          <p class="text-caption muted">Bác sĩ</p>
          <p>{{ item.specialistName || 'Trung tâm sắp xếp' }}</p>
          <p v-if="item.status === 'Chờ xác nhận'" class="text-caption muted">Đề nghị, chờ trung tâm duyệt</p>
        </v-col>
        <v-col cols="12" sm="6" md="3" class="text-md-right">
          <v-chip size="small" :color="statusColors[item.status]">{{ item.status }}</v-chip>
          <v-btn
            v-if="auth.role === 'Parent' && ['Chờ xác nhận', 'Đã xác nhận'].includes(item.status)"
            size="small" variant="text" color="error" class="ml-2" @click="cancel(item)"
          >
            Hủy lịch
          </v-btn>
        </v-col>
      </template>
    </v-row>

    <v-pagination v-if="pageCount > 1" v-model="page" :length="pageCount" :total-visible="7" class="mt-4" />
    <p v-if="!loading && filtered.length === 0" class="muted text-center py-6">Không có lịch hẹn nào.</p>
  </PageCard>
  </template>

  <ConfirmDialog :message="pending?.message" @confirm="accept" @cancel="pending = null" />

  <v-dialog v-model="dialog" max-width="560">
    <BookingForm :children="children" :error="error" @submit="book" @close="dialog = false" />
  </v-dialog>
</template>

<style src="./AppointmentsView.css"></style>
