<!-- Hàng ô thống kê. items: [{ label, value }] -->
<script setup>
defineProps({
  items: Array,
})
</script>

<template>
  <v-row dense class="mb-4">
    <v-col v-for="item in items" :key="item.label" cols="6" md="3">
      <div class="stat">
        <p class="stat-value">{{ item.value }}</p>
        <p class="text-body-2 muted">{{ item.label }}</p>
      </div>
    </v-col>
  </v-row>
</template>

<style src="./StatRow.css"></style>
