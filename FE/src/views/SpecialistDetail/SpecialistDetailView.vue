<script setup>
import { computed, onMounted, ref } from 'vue'
import { useRoute } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { getSpecialists } from '@/services/specialistService'
import { getError } from '@/services/api'
import { toLines } from '@/utils/format'
import PageHero from '@/components/PageHero/PageHero.vue'
import SpecialistCard from '@/components/SpecialistCard/SpecialistCard.vue'
import SpecialistPortrait from '@/components/SpecialistPortrait/SpecialistPortrait.vue'

const auth = useAuthStore()
const route = useRoute()
const specialists = ref([])
const error = ref('')
const loading = ref(true)

const specialist = computed(() => specialists.value.find((s) => s.id === Number(route.params.id)))
const others = computed(() => specialists.value.filter((s) => s !== specialist.value).slice(0, 3))
const degrees = computed(() => toLines(specialist.value?.degree))
// "Trẻ chậm nói, rối loạn phát âm" -> 2 nhãn
const skills = computed(() =>
  (specialist.value?.specialty || '').split(',').map((s) => s.trim()).filter(Boolean),
)

const prepare = [
  'Sổ khám, kết quả đánh giá trước đây (nếu có)',
  'Vài video ngắn lúc con chơi và giao tiếp ở nhà',
  'Những từ, âm thanh con đang dùng được',
  'Câu hỏi bố mẹ muốn trao đổi',
]

onMounted(async () => {
  try {
    specialists.value = (await getSpecialists()).data
    if (!specialist.value) error.value = 'Không tìm thấy bác sĩ này.'
  } catch (e) {
    error.value = getError(e)
  } finally {
    loading.value = false
  }
})
</script>

<template>
  <v-skeleton-loader v-if="loading" type="image, article" />
  <v-alert v-if="error" type="error" variant="tonal" class="mb-4">{{ error }}</v-alert>
  <v-btn v-if="error" variant="outlined" color="primary" to="/specialists">Về danh sách bác sĩ</v-btn>

  <template v-if="specialist">
    <PageHero
      :title="specialist.fullName"
      :subtitle="specialist.title || 'Bác sĩ'"
      back-to="/specialists"
      back-text="Đội ngũ bác sĩ"
    >
      <template #media>
        <SpecialistPortrait :specialist="specialist" class="portrait-hero" />
      </template>
      <div class="d-flex flex-wrap ga-2 mt-4">
        <span v-for="skill in skills" :key="skill" class="tag">{{ skill }}</span>
      </div>
    </PageHero>

    <v-row>
      <v-col cols="12" md="8" class="pr-md-10">
        <section class="block">
          <h2>Giới thiệu</h2>
          <p class="quote">{{ specialist.bio || 'Đang cập nhật.' }}</p>
        </section>

        <section class="block">
          <h2>Chuyên môn</h2>
          <p v-if="skills.length === 0" class="muted">Đang cập nhật.</p>
          <div v-for="skill in skills" :key="skill" class="check-row">
            <v-icon icon="mdi-check-circle" color="primary" />
            <span class="text-capitalize-first">{{ skill }}</span>
          </div>
        </section>

        <section class="block">
          <h2>Bằng cấp, chứng chỉ</h2>
          <p v-if="degrees.length === 0" class="muted">Đang cập nhật.</p>
          <ol v-else class="timeline">
            <li v-for="item in degrees" :key="item">{{ item }}</li>
          </ol>
        </section>
      </v-col>

      <v-col cols="12" md="4">
        <aside class="side-card">
          <div class="d-flex align-baseline ga-2 mb-1">
            <span class="big-number">{{ specialist.experience }}</span>
            <span class="muted">năm kinh nghiệm</span>
          </div>
          <v-divider class="my-4" />
          <p class="font-weight-bold mb-3">Chuẩn bị cho buổi đầu</p>
          <div v-for="item in prepare" :key="item" class="check-row text-body-2">
            <v-icon icon="mdi-check" color="primary" size="18" />
            <span>{{ item }}</span>
          </div>
          <v-btn color="secondary" size="large" block class="mt-5" :to="auth.isLoggedIn ? '/appointments' : '/login'">
            Đặt lịch tư vấn
          </v-btn>
        </aside>
      </v-col>
    </v-row>

    <template v-if="others.length">
      <h2 class="section-title mt-12">Bác sĩ khác</h2>
      <v-row>
        <v-col v-for="item in others" :key="item.id" cols="12" sm="6" md="4">
          <SpecialistCard :specialist="item" />
        </v-col>
      </v-row>
    </template>
  </template>
</template>

<style src="./SpecialistDetailView.css"></style>
