<!-- Trang giới thiệu tất cả chương trình khám và can thiệp -->
<script setup>
import { onMounted, ref } from 'vue'
import { useAuthStore } from '@/stores/auth'
import { getPrograms } from '@/services/programService'
import { getError } from '@/services/api'
import { toLines } from '@/utils/format'
import PageHero from '@/components/PageHero/PageHero.vue'

const auth = useAuthStore()
const programs = ref([])
const error = ref('')

onMounted(async () => {
  try {
    programs.value = (await getPrograms()).data
  } catch (e) {
    error.value = getError(e)
  }
})
</script>

<template>
  <PageHero title="Chương trình khám và can thiệp" subtitle="Bắt đầu bằng buổi đánh giá, sau đó chọn chương trình phù hợp với con.">
    <v-btn v-if="auth.role === 'Admin'" color="secondary" to="/programs" prepend-icon="mdi-pencil" class="mt-4">
      Quản lý chương trình
    </v-btn>
  </PageHero>
  <v-alert v-if="error" type="error" variant="tonal">{{ error }}</v-alert>

  <v-card v-for="program in programs" :key="program.id" border flat class="pa-6 mb-4">
    <v-row>
      <v-col cols="12" md="7">
        <h2 class="text-h6 mb-2">{{ program.name }}</h2>
        <p class="mb-3">{{ program.description }}</p>
        <p class="text-body-2 muted mb-4">
          {{ program.ageRange }} · {{ program.duration || 'Đang cập nhật' }} · {{ program.schedule || 'Đang cập nhật' }}
        </p>
        <v-btn color="primary" :to="`/programs/${program.id}`">Xem chi tiết</v-btn>
      </v-col>
      <v-col cols="12" md="5">
        <p class="font-weight-bold mb-2">Phù hợp khi</p>
        <ul class="pl-5 text-body-2">
          <li v-for="sign in toLines(program.signs)" :key="sign" class="mb-1">{{ sign }}</li>
        </ul>
      </v-col>
    </v-row>
  </v-card>
</template>

<style src="./ServicesView.css"></style>
