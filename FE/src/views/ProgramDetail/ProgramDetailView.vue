<script setup>
import { computed, onMounted, ref } from 'vue'
import { useRoute } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { getProgramById } from '@/services/programService'
import { getSpecialists } from '@/services/specialistService'
import { getError } from '@/services/api'
import { toLines } from '@/utils/format'
import PageHero from '@/components/PageHero/PageHero.vue'
import PageCard from '@/components/PageCard/PageCard.vue'
import SpecialistCard from '@/components/SpecialistCard/SpecialistCard.vue'

const auth = useAuthStore()
const route = useRoute()
const program = ref(null)
const specialists = ref([])
const error = ref('')

// mỗi dòng lộ trình có dạng "Tên giai đoạn: mô tả"
const stages = computed(() =>
  toLines(program.value?.stages).map((line) => {
    const [title, ...rest] = line.split(':')
    return { title, text: rest.join(':').trim() }
  }),
)

// các mục dạng danh sách, mục nào chưa có nội dung thì ẩn
const sections = computed(() =>
  [
    { title: 'Trẻ nào nên tham gia', items: toLines(program.value?.signs) },
    { title: 'Mục tiêu sau khóa học', items: toLines(program.value?.goals) },
    { title: 'Hoạt động trong một buổi', items: toLines(program.value?.activities) },
    { title: 'Gia đình cần phối hợp', items: toLines(program.value?.parentRole) },
  ].filter((section) => section.items.length > 0),
)

onMounted(async () => {
  try {
    program.value = (await getProgramById(route.params.id)).data
    specialists.value = (await getSpecialists()).data
  } catch (e) {
    error.value = getError(e)
  }
})
</script>

<template>
  <v-alert v-if="error" type="error" variant="tonal">{{ error }}</v-alert>

  <template v-if="program">
    <PageHero :title="program.name" :subtitle="program.description" back-to="/services" back-text="Tất cả chương trình" />
    <v-row>
      <v-col cols="12" md="8">
        <PageCard v-if="stages.length" title="Lộ trình thực hiện" class="mb-4">
          <div v-for="(stage, index) in stages" :key="index" class="d-flex ga-4 mb-4">
            <v-avatar color="primary" size="34">{{ index + 1 }}</v-avatar>
            <div>
              <p class="font-weight-bold">{{ stage.title }}</p>
              <p class="text-body-2 muted">{{ stage.text }}</p>
            </div>
          </div>
        </PageCard>

        <PageCard v-for="section in sections" :key="section.title" :title="section.title" class="mb-4">
          <ul class="pl-5">
            <li v-for="item in section.items" :key="item" class="mb-1">{{ item }}</li>
          </ul>
        </PageCard>

        <p class="text-body-2 muted">
          Thông tin trên chỉ để tham khảo, không thay cho chẩn đoán. Nếu lo lắng về con, hãy đưa con đi đánh giá trực tiếp.
        </p>
      </v-col>

      <v-col cols="12" md="4">
        <PageCard title="Thông tin khóa">
          <p class="text-caption muted">Độ tuổi</p>
          <p class="mb-3">{{ program.ageRange || 'Đang cập nhật' }}</p>
          <p class="text-caption muted">Thời lượng</p>
          <p class="mb-3">{{ program.duration || 'Đang cập nhật' }}</p>
          <p class="text-caption muted">Lịch học</p>
          <p class="mb-5">{{ program.schedule || 'Đang cập nhật' }}</p>
          <v-btn color="secondary" block :to="auth.isLoggedIn ? '/appointments' : '/login'">Đặt lịch đánh giá</v-btn>
        </PageCard>
      </v-col>
    </v-row>

    <h2 class="text-h6 mt-6 mb-3">Bác sĩ của trung tâm</h2>
    <v-row>
      <v-col v-for="item in specialists" :key="item.id" cols="12" sm="6" md="4">
        <SpecialistCard :specialist="item" />
      </v-col>
    </v-row>
  </template>
</template>

<style src="./ProgramDetailView.css"></style>
