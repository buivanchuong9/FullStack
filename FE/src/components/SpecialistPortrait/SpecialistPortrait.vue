<!-- Ảnh chân dung bác sĩ, chưa có ảnh thì hiện 2 chữ cái của tên -->
<script setup>
import { getMonogram } from '@/utils/format'

defineProps({
  specialist: Object,
})
</script>

<template>
  <div class="portrait">
    <img v-if="specialist.photoUrl" :src="specialist.photoUrl" :alt="specialist.fullName" />
    <span v-else>{{ getMonogram(specialist.fullName) }}</span>
  </div>
</template>

<style src="./SpecialistPortrait.css"></style>
