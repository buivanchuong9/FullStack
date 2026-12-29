<!-- Ảnh chân dung bác sĩ, chưa có ảnh thì hiện 2 chữ cái của tên -->
<script setup>
import { getMonogram } from '@/utils/format'
import { getFileUrl } from '@/services/api'

defineProps({
  specialist: Object,
})
</script>

<template>
  <div class="portrait">
    <img v-if="specialist.photoUrl" :src="getFileUrl(specialist.photoUrl)" :alt="specialist.fullName" />
    <span v-else>{{ getMonogram(specialist.fullName) }}</span>
  </div>
</template>

<style src="./SpecialistPortrait.css"></style>
