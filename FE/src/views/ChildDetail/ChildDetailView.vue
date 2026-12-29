<script setup>
import { computed, onMounted, ref } from 'vue'
import { useRoute } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { useNotifyStore } from '@/stores/notify'
import { getChildById, updateAssessment } from '@/services/childService'
import { getAppointments } from '@/services/appointmentService'
import * as sessionService from '@/services/sessionService'
import { getError } from '@/services/api'
import { formatDate, formatTime, getAge, getInitial, statusColors } from '@/utils/format'
import PageCard from '@/components/PageCard/PageCard.vue'
import StatRow from '@/components/StatRow/StatRow.vue'
import SessionTimeline from '@/components/SessionTimeline/SessionTimeline.vue'
import AppChart from '@/components/AppChart/AppChart.vue'
import { lineChart, radarChart, skillKeys, skillNames } from '@/utils/charts'

const auth = useAuthStore()
const notify = useNotifyStore()
const route = useRoute()
const childId = Number(route.params.id)

const child = ref(null)
const sessions = ref([])
const appointments = ref([])
const error = ref('')
const dialog = ref(false)
const form = ref({})
const assessDialog = ref(false)
const assessment = ref({})

// API trả buổi mới nhất trước, biểu đồ cần cũ -> mới
const chartData = computed(() => [...sessions.value].reverse())

const stats = computed(() => {
  const list = chartData.value
  if (list.length === 0) return [{ label: 'Số buổi đã học', value: 0 }]

  const average = list.reduce((sum, s) => sum + s.score, 0) / list.length
  const change = list[list.length - 1].score - list[0].score
  return [
    { label: 'Số buổi đã học', value: list.length },
    { label: 'Điểm trung bình', value: average.toFixed(1) },
    { label: 'Điểm buổi gần nhất', value: `${list[list.length - 1].score}/10` },
    { label: 'So với buổi đầu', value: change > 0 ? `+${change}` : change },
  ]
})

// đường: điểm chung và từng kỹ năng qua các buổi
const progressOptions = computed(() =>
  lineChart(
    chartData.value.map((s) => formatDate(s.date).slice(0, -5)),
    [
      { name: 'Điểm chung', data: chartData.value.map((s) => s.score), lineWidth: 4 },
      ...skillKeys.map((key, i) => ({
        name: skillNames[i],
        data: chartData.value.map((s) => s[key]),
        dashStyle: 'ShortDash',
      })),
    ],
  ),
)

// radar: so sánh buổi đầu với buổi gần nhất
const skillOptions = computed(() => {
  const first = chartData.value[0]
  const last = chartData.value[chartData.value.length - 1]
  return radarChart([
    { name: 'Buổi đầu', data: skillKeys.map((k) => first[k]), color: '#C8651B' },
    { name: 'Gần nhất', data: skillKeys.map((k) => last[k]), color: '#0077C8' },
  ])
})

async function run(action, message) {
  error.value = ''
  try {
    await action()
    if (message) notify.success(message)
    sessions.value = (await sessionService.getSessions(childId)).data
  } catch (e) {
    error.value = getError(e)
  }
}

onMounted(() =>
  run(async () => {
    child.value = (await getChildById(childId)).data
    appointments.value = (await getAppointments()).data.filter((a) => a.childId === childId)
  }),
)

function openForm(session) {
  form.value = session
    ? { ...session }
    : { childId, date: new Date().toLocaleDateString('sv'), content: '', comment: '', homework: '', listening: 5, pronunciation: 5, vocabulary: 5, communication: 5 }
  error.value = ''
  dialog.value = true
}

function save() {
  run(async () => {
    if (form.value.id) await sessionService.updateSession(form.value.id, form.value)
    else await sessionService.addSession(form.value)
    dialog.value = false
  }, 'Đã lưu buổi học')
}

function remove(id) {
  if (!confirm('Xóa buổi học này?')) return
  run(() => sessionService.deleteSession(id), 'Đã xóa buổi học')
}

// bác sĩ / admin ghi đánh giá và mục tiêu
function openAssessment() {
  assessment.value = { diagnosis: child.value.diagnosis, goal: child.value.goal }
  error.value = ''
  assessDialog.value = true
}

function saveAssessment() {
  run(async () => {
    await updateAssessment(childId, assessment.value)
    child.value = (await getChildById(childId)).data
    assessDialog.value = false
  }, 'Đã lưu đánh giá')
}

const print = () => window.print()
</script>

<template>
  <v-btn variant="text" to="/children" prepend-icon="mdi-arrow-left" class="mb-3 no-print">Danh sách hồ sơ</v-btn>
  <v-alert v-if="error && !dialog && !assessDialog" type="error" variant="tonal" class="mb-4">{{ error }}</v-alert>

  <template v-if="child">
    <v-card border flat class="pa-6 mb-4">
      <div class="d-flex align-center flex-wrap ga-4 mb-4">
        <v-avatar color="primary" size="64" class="text-h5">{{ getInitial(child.fullName) }}</v-avatar>
        <div class="mr-auto">
          <h2 class="text-h5">{{ child.fullName }}</h2>
          <p class="muted">{{ child.gender }} · {{ getAge(child.birthDate) }} · sinh {{ formatDate(child.birthDate) }}</p>
        </div>
        <v-btn variant="outlined" color="primary" prepend-icon="mdi-printer" class="no-print" @click="print">
          In báo cáo
        </v-btn>
      </div>
      <v-row dense>
        <v-col cols="12" md="4">
          <p class="text-caption muted">Tình trạng ngôn ngữ</p>
          <p>{{ child.note || 'Chưa ghi' }}</p>
        </v-col>
        <v-col cols="12" md="4">
          <p class="text-caption muted">Phụ huynh</p>
          <p>{{ child.parentName }} {{ child.parentPhone && `· ${child.parentPhone}` }}</p>
        </v-col>
        <v-col cols="12" md="4">
          <p class="text-caption muted">Bác sĩ phụ trách</p>
          <p>{{ child.specialistName || 'Chưa phân công' }}</p>
        </v-col>
      </v-row>
    </v-card>

    <v-row class="mb-1">
      <v-col cols="12" md="6">
        <PageCard title="Đánh giá ban đầu" class="h-100">
          <template #actions>
            <v-btn
              v-if="auth.role !== 'Parent'" size="small" variant="tonal" color="primary" prepend-icon="mdi-pencil"
              class="no-print" @click="openAssessment"
            >
              {{ child.diagnosis ? 'Sửa đánh giá' : 'Ghi đánh giá' }}
            </v-btn>
          </template>
          <p v-if="child.diagnosis">{{ child.diagnosis }}</p>
          <template v-else>
            <p class="muted">Chưa đánh giá. Bác sĩ sẽ ghi sau buổi khám đầu tiên.</p>
            <v-btn
              v-if="auth.role === 'Parent'" to="/appointments" color="primary" size="small" class="mt-2 no-print"
              prepend-icon="mdi-calendar-plus"
            >
              Đặt lịch đánh giá
            </v-btn>
          </template>
          <p class="text-caption muted mt-3">Địa chỉ</p>
          <p>{{ child.address || 'Chưa ghi' }}</p>
        </PageCard>
      </v-col>
      <v-col cols="12" md="6">
        <PageCard title="Mục tiêu can thiệp" class="h-100">
          <p v-if="child.goal">{{ child.goal }}</p>
          <p v-else class="muted">Sẽ có sau khi trẻ được đánh giá.</p>
        </PageCard>
      </v-col>
    </v-row>

    <StatRow :items="stats" />

    <v-row>
      <v-col cols="12" md="8">
        <PageCard title="Tiến bộ qua từng buổi" subtitle="Bấm vào tên kỹ năng để ẩn / hiện" class="mb-4">
          <p v-if="chartData.length === 0" class="muted">Chưa có buổi học nào.</p>
          <AppChart v-else :options="progressOptions" :height="320" />
        </PageCard>

        <PageCard title="Nhật ký buổi học">
          <template #actions>
            <v-btn v-if="auth.role === 'Specialist'" color="primary" prepend-icon="mdi-plus" class="no-print" @click="openForm()">
              Thêm buổi học
            </v-btn>
          </template>

          <SessionTimeline :sessions="sessions" :can-edit="auth.role === 'Specialist'" @edit="openForm" @remove="remove" />
        </PageCard>
      </v-col>

      <v-col cols="12" md="4">
        <PageCard title="Kỹ năng" subtitle="Buổi đầu so với gần nhất" class="mb-4">
          <p v-if="chartData.length === 0" class="muted">Chưa có dữ liệu.</p>
          <AppChart v-else :options="skillOptions" :height="300" />
        </PageCard>

        <PageCard title="Lịch hẹn của bé">
          <p v-if="appointments.length === 0" class="muted">Chưa có lịch hẹn.</p>
          <div v-for="item in appointments" :key="item.id" class="row-item">
            <p class="font-weight-bold">{{ item.type }}</p>
            <p class="text-body-2 muted mb-2">{{ formatTime(item.time) }} ngày {{ formatDate(item.time) }}</p>
            <v-chip size="small" :color="statusColors[item.status]">{{ item.status }}</v-chip>
          </div>
        </PageCard>
      </v-col>
    </v-row>
  </template>

  <v-dialog v-model="assessDialog" max-width="560">
    <PageCard title="Đánh giá và mục tiêu" :error="error">
      <form @submit.prevent="saveAssessment">
        <v-textarea v-model="assessment.diagnosis" label="Đánh giá ban đầu" rows="3" required />
        <v-textarea v-model="assessment.goal" label="Mục tiêu can thiệp" rows="3" required />
        <div class="d-flex justify-end ga-2">
          <v-btn variant="text" @click="assessDialog = false">Đóng</v-btn>
          <v-btn type="submit" color="primary">Lưu</v-btn>
        </div>
      </form>
    </PageCard>
  </v-dialog>

  <v-dialog v-model="dialog" max-width="560">
    <PageCard :title="form.id ? 'Sửa buổi học' : 'Thêm buổi học'" :error="error">
      <form @submit.prevent="save">
        <v-text-field v-model="form.date" label="Ngày học" type="date" required />
        <v-textarea v-model="form.content" label="Nội dung" rows="2" required />
        <v-textarea v-model="form.comment" label="Nhận xét" rows="2" />
        <v-textarea v-model="form.homework" label="Bài tập về nhà" rows="2" />
        <p class="text-body-2 font-weight-bold mb-1">Điểm từng kỹ năng (1 - 10)</p>
        <div v-for="(key, i) in skillKeys" :key="key">
          <p class="text-body-2">{{ skillNames[i] }}: <strong>{{ form[key] }}</strong></p>
          <v-slider v-model="form[key]" min="1" max="10" step="1" color="primary" density="compact" hide-details />
        </div>
        <div class="d-flex justify-end ga-2">
          <v-btn variant="text" @click="dialog = false">Đóng</v-btn>
          <v-btn type="submit" color="primary">Lưu</v-btn>
        </div>
      </form>
    </PageCard>
  </v-dialog>
</template>

<style src="./ChildDetailView.css"></style>
