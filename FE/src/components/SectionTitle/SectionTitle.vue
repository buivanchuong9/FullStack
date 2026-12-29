<!-- Tiêu đề căn giữa của từng khối trên trang chủ -->
<script setup>
defineProps({
  eyebrow: String,
  title: String,
  text: String,
})
</script>

<template>
  <div class="section-head">
    <p class="eyebrow">{{ eyebrow }}</p>
    <h2>{{ title }}</h2>
    <p v-if="text" class="muted">{{ text }}</p>
  </div>
</template>

<style src="./SectionTitle.css"></style>
