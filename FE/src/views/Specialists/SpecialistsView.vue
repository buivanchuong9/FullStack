<script setup>
import { computed, onMounted, ref } from 'vue'
import { getSpecialists } from '@/services/specialistService'
import { getError } from '@/services/api'
import PageHero from '@/components/PageHero/PageHero.vue'
import SpecialistCard from '@/components/SpecialistCard/SpecialistCard.vue'

const specialists = ref([])
const error = ref('')
const loading = ref(true)
const keyword = ref('')

// tìm theo tên hoặc chuyên môn
const filtered = computed(() => {
  const text = (keyword.value || '').trim().toLowerCase()
  return specialists.value.filter((s) => `${s.fullName} ${s.specialty || ''}`.toLowerCase().includes(text))
})

onMounted(async () => {
  try {
    specialists.value = (await getSpecialists()).data
  } catch (e) {
    error.value = getError(e)
  } finally {
    loading.value = false
  }
})
</script>

<template>
  <PageHero title="Đội ngũ bác sĩ" subtitle="Những người trực tiếp đánh giá và đồng hành cùng con trong từng buổi học." />

  <v-text-field
    v-model="keyword"
    label="Tìm theo tên hoặc chuyên môn"
    prepend-inner-icon="mdi-magnify"
    hide-details
    clearable
    max-width="420"
    class="mb-8"
  />
  <v-alert v-if="error" type="error" variant="tonal" class="mb-6">{{ error }}</v-alert>

  <v-row>
    <template v-if="loading">
      <v-col v-for="n in 3" :key="n" cols="12" sm="6" md="4">
        <v-skeleton-loader type="image, article" />
      </v-col>
    </template>
    <v-col v-for="item in filtered" :key="item.id" cols="12" sm="6" md="4">
      <SpecialistCard :specialist="item" />
    </v-col>
  </v-row>
  <p v-if="!loading && !error && filtered.length === 0" class="muted">Không tìm thấy bác sĩ phù hợp.</p>
</template>

<style src="./SpecialistsView.css"></style>
