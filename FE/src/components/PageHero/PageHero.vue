<!-- Khối đầu trang màu xanh, tràn hết chiều ngang -->
<script setup>
defineProps({
  title: String,
  subtitle: String,
  backTo: String,
  backText: String,
})
</script>

<template>
  <header class="page-hero">
    <v-container>
      <RouterLink v-if="backTo" :to="backTo" class="back-link">
        <v-icon icon="mdi-arrow-left" size="18" /> {{ backText }}
      </RouterLink>
      <div class="d-flex align-center flex-wrap ga-8">
        <slot name="media"></slot>
        <div class="flex-grow-1" style="flex-basis: 320px">
          <h1>{{ title }}</h1>
          <p v-if="subtitle" class="lead">{{ subtitle }}</p>
          <slot></slot>
        </div>
      </div>
    </v-container>
  </header>
</template>

<style src="./PageHero.css"></style>
