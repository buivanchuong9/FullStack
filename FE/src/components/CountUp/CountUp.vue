<!-- Số chạy từ 0 đến giá trị cần hiện: <CountUp :value="12" /> -->
<script setup>
import { onBeforeUnmount, ref, watch } from 'vue'

const props = defineProps({ value: { type: Number, default: 0 } })
const shown = ref(0)
let timer = null

watch(
  () => props.value,
  (target) => {
    clearInterval(timer)
    timer = setInterval(() => {
      if (shown.value >= target) return clearInterval(timer)
      shown.value++
    }, 120)
  },
  { immediate: true },
)

onBeforeUnmount(() => clearInterval(timer))
</script>

<template>
  <span>{{ shown }}</span>
</template>

<style src="./CountUp.css"></style>
