<script setup>
import { computed, onMounted, ref } from 'vue'
import { useAuthStore } from '@/stores/auth'
import { getDashboard } from '@/services/dashboardService'
import { getError } from '@/services/api'
import { formatDate, formatTime, statusColors } from '@/utils/format'
import { columnChart, donutChart, skillKeys, skillNames } from '@/utils/charts'
import AppChart from '@/components/AppChart/AppChart.vue'
import PageCard from '@/components/PageCard/PageCard.vue'
import StatRow from '@/components/StatRow/StatRow.vue'

const auth = useAuthStore()
const data = ref(null)
const error = ref('')

onMounted(async () => {
  try {
    data.value = (await getDashboard()).data
  } catch (e) {
    error.value = getError(e)
  }
})

const stats = computed(() => [
  { label: auth.role === 'Parent' ? 'Con của bạn' : 'Số trẻ đang theo dõi', value: data.value.childCount },
  { label: 'Tổng số buổi học', value: data.value.sessionCount },
  { label: 'Lịch hẹn sắp tới', value: data.value.upcomingCount },
  { label: 'Điểm trung bình', value: data.value.averageScore },
])

const monthOptions = computed(() =>
  columnChart(
    data.value.sessionsByMonth.map((m) => m.label),
    [{ name: 'Số buổi', data: data.value.sessionsByMonth.map((m) => m.count) }],
  ),
)

// màu theo trạng thái, giống màu chip
const colorOf = { 'Chờ xác nhận': '#C8651B', 'Đã xác nhận': '#0077C8', 'Hoàn thành': '#2E7D32', 'Đã hủy': '#9AA39F' }
const statusOptions = computed(() =>
  donutChart(
    'Số lịch',
    data.value.appointmentsByStatus.map((s) => ({ name: s.label, y: s.count, color: colorOf[s.label] })),
  ),
)

const ageOptions = computed(() =>
  donutChart('Số trẻ', data.value.childrenByAge.map((a) => ({ name: a.label, y: a.count }))),
)

// mỗi kỹ năng là một màu cột, mỗi bé là một nhóm
const skillOptions = computed(() =>
  columnChart(
    data.value.childSkills.map((c) => c.name),
    skillKeys.map((key, i) => ({ name: skillNames[i], data: data.value.childSkills.map((c) => c[key]) })),
    10,
  ),
)
</script>

<template>
  <v-alert v-if="error" type="error" variant="tonal">{{ error }}</v-alert>
  <v-progress-linear v-else-if="!data" indeterminate color="primary" />

  <template v-else>
    <h2 class="text-h5 mb-1">Xin chào, {{ auth.user.fullName }}</h2>
    <p class="muted mb-4">Số liệu tính đến ngày {{ formatDate(new Date()) }}</p>

    <StatRow :items="stats" />

    <v-row>
      <v-col cols="12" md="8">
        <PageCard title="Số buổi học 6 tháng gần đây" class="h-100">
          <AppChart :options="monthOptions" />
        </PageCard>
      </v-col>
      <v-col cols="12" md="4">
        <PageCard title="Lịch hẹn theo trạng thái" class="h-100">
          <AppChart :options="statusOptions" />
        </PageCard>
      </v-col>

      <v-col cols="12" md="8">
        <PageCard title="Kỹ năng trung bình của từng bé" class="h-100">
          <p v-if="data.childSkills.length === 0" class="muted">Chưa có buổi học nào.</p>
          <AppChart v-else :options="skillOptions" />
        </PageCard>
      </v-col>
      <v-col cols="12" md="4">
        <PageCard title="Độ tuổi của trẻ" class="h-100">
          <AppChart :options="ageOptions" />
        </PageCard>
      </v-col>

      <v-col cols="12">
        <PageCard title="Lịch hẹn sắp tới">
          <template #actions>
            <v-btn variant="outlined" color="primary" to="/appointments">Xem tất cả</v-btn>
          </template>
          <p v-if="data.upcoming.length === 0" class="muted">Không có lịch hẹn sắp tới.</p>
          <div v-for="item in data.upcoming" :key="item.id" class="row-item d-flex align-center flex-wrap ga-3">
            <strong style="min-width: 170px">{{ formatTime(item.time) }} · {{ formatDate(item.time) }}</strong>
            <span class="mr-auto">{{ item.type }} — {{ item.childName }}</span>
            <v-chip size="small" :color="statusColors[item.status]">{{ item.status }}</v-chip>
          </div>
        </PageCard>
      </v-col>
    </v-row>
  </template>
</template>

<style src="./DashboardView.css"></style>
