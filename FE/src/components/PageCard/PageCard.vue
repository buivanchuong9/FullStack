<!-- Khung trang dùng chung, dùng slot như bài vue-slot -->
<script setup>
defineProps({
  title: String,
  subtitle: String,
  error: String,
})
</script>

<template>
  <v-card border flat class="pa-6">
    <div class="page-head d-flex align-center justify-space-between flex-wrap ga-3">
      <div>
        <h2 class="text-h6">{{ title }}</h2>
        <p v-if="subtitle" class="text-body-2 muted">{{ subtitle }}</p>
      </div>
      <slot name="actions"></slot>
    </div>
    <v-alert v-if="error" type="error" variant="tonal" class="mb-4">{{ error }}</v-alert>
    <slot></slot>
  </v-card>
</template>

<style src="./PageCard.css"></style>
