<!--
  Bảng Kanban dùng chung. Cách gọi:
  <KanbanBoard :columns="['A', 'B']" :items="list" :can-move="fn" @move="fn">
    <template #card="{ item }">...</template>
  </KanbanBoard>
  Mỗi item cần có id và status (status trùng tên cột).
-->
<script setup>
import { ref } from 'vue'

const props = defineProps({
  columns: Array,
  items: Array,
  canMove: Function, // (item, cột) => được thả hay không
})
const emit = defineEmits(['move'])

const dragging = ref(null)
const over = ref('')

const itemsOf = (column) => props.items.filter((item) => item.status === column)

function dragStart(event, item) {
  dragging.value = item
  event.dataTransfer.setData('text/plain', item.id) // Firefox cần dòng này
}

// phải preventDefault thì trình duyệt mới cho thả
function dragOver(event, column) {
  if (!dragging.value || !props.canMove(dragging.value, column)) return
  event.preventDefault()
  over.value = column
}

function drop(column) {
  if (dragging.value && props.canMove(dragging.value, column)) emit('move', dragging.value, column)
  dragEnd()
}

function dragEnd() {
  dragging.value = null
  over.value = ''
}
</script>

<template>
  <div class="kanban">
    <section
      v-for="column in columns"
      :key="column"
      class="kanban-column"
      :class="{ over: over === column }"
      @dragover="dragOver($event, column)"
      @drop.prevent="drop(column)"
    >
      <h3>{{ column }} ({{ itemsOf(column).length }})</h3>
      <article
        v-for="item in itemsOf(column)"
        :key="item.id"
        class="kanban-card"
        :draggable="columns.some((c) => canMove(item, c))"
        @dragstart="dragStart($event, item)"
        @dragend="dragEnd"
      >
        <slot name="card" :item="item"></slot>
      </article>
    </section>
  </div>
</template>

<style src="./KanbanBoard.css"></style>
