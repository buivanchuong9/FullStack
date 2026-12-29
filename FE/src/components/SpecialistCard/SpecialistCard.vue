<!-- Thẻ giới thiệu một bác sĩ, dùng ở trang chủ và trang đội ngũ -->
<script setup>
import SpecialistPortrait from '@/components/SpecialistPortrait/SpecialistPortrait.vue'

defineProps({
  specialist: Object,
})
</script>

<template>
  <RouterLink :to="`/specialists/${specialist.id}`" class="doctor-card">
    <SpecialistPortrait :specialist="specialist" />
    <div class="doctor-body">
      <p class="eyebrow">{{ specialist.title || 'Bác sĩ' }}</p>
      <h3>{{ specialist.fullName }}</h3>
      <p class="muted text-body-2 mb-4">{{ specialist.specialty || 'Đang cập nhật chuyên môn' }}</p>
      <div class="doctor-foot">
        <span>{{ specialist.experience }} năm kinh nghiệm</span>
        <span class="more">Xem hồ sơ <v-icon icon="mdi-arrow-right" size="16" /></span>
      </div>
    </div>
  </RouterLink>
</template>

<style src="./SpecialistCard.css"></style>
