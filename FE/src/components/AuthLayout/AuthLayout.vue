<!-- Khung trang đăng nhập / đăng ký toàn màn hình: một bên ảnh, một bên form -->
<script setup>
defineProps({
  image: String,
  heading: String,
  points: Array, // các dòng giới thiệu trên ảnh
  reverse: Boolean, // true: ảnh nằm bên phải
})
</script>

<template>
  <div class="auth" :class="{ reverse }">
    <aside class="auth-photo">
      <img :src="image" alt="" />
      <RouterLink to="/" class="auth-logo">
        <img src="/images/logo.svg" alt="" /> LittleVoice
      </RouterLink>
      <div>
        <h2>{{ heading }}</h2>
        <p v-for="point in points" :key="point"><v-icon icon="mdi-check-circle" size="20" /> {{ point }}</p>
      </div>
    </aside>

    <section class="auth-form">
      <RouterLink to="/" class="auth-back"><v-icon icon="mdi-arrow-left" size="18" /> Về trang chủ</RouterLink>
      <div class="auth-box">
        <slot></slot>
      </div>
    </section>
  </div>
</template>

<style src="./AuthLayout.css"></style>
