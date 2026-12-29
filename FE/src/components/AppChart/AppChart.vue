<!-- Component biểu đồ dùng chung: <AppChart :options="..." /> -->
<script setup>
import { onBeforeUnmount, onMounted, ref, watch } from 'vue'
import Highcharts from 'highcharts'
import 'highcharts/highcharts-more' // cần cho biểu đồ radar
import 'highcharts/modules/accessibility'

const props = defineProps({
  options: { type: Object, required: true },
  height: { type: Number, default: 300 },
})

const el = ref(null)
let chart = null

function draw() {
  chart?.destroy()
  chart = Highcharts.chart(el.value, {
    ...props.options,
    chart: {
      ...props.options.chart,
      height: props.height,
      style: { fontFamily: 'Be Vietnam Pro, sans-serif' },
    },
    colors: ['#0077C8', '#C8651B', '#1A9C8C', '#8A6FB0', '#9AA39F'],
    title: { text: undefined },
    accessibility: { enabled: true },
  })
}

onMounted(draw)
watch(() => props.options, draw) // dữ liệu đổi thì vẽ lại
onBeforeUnmount(() => chart?.destroy())
</script>

<template>
  <div ref="el"></div>
</template>

<style src="./AppChart.css"></style>
