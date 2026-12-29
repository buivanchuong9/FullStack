<!-- Dòng thời gian các buổi học, mới nhất ở trên -->
<script setup>
import { formatDate } from '@/utils/format'
import { skillKeys, skillNames } from '@/utils/charts'

const props = defineProps({
  sessions: Array, // buổi mới nhất đứng đầu
  canEdit: Boolean,
})
defineEmits(['edit', 'remove'])

const scoreColor = (score) => (score >= 7 ? 'success' : score >= 5 ? 'primary' : 'secondary')

// chênh lệch điểm so với buổi liền trước
function change(index) {
  const previous = props.sessions[index + 1]
  return previous ? props.sessions[index].score - previous.score : 0
}
</script>

<template>
  <p v-if="sessions.length === 0" class="muted">Chưa có buổi học nào.</p>

  <v-timeline v-else class="session-timeline" side="end" align="start" density="compact" truncate-line="both">
    <v-timeline-item v-for="(session, index) in sessions" :key="session.id" :dot-color="scoreColor(session.score)" size="44" fill-dot>
      <template #icon>
        <strong class="text-white">{{ session.score }}</strong>
      </template>

      <div v-reveal class="session-card">
        <div class="d-flex align-center ga-2">
          <p class="eyebrow mr-auto">Buổi {{ sessions.length - index }} · {{ formatDate(session.date) }}</p>
          <span v-if="change(index)" class="trend" :class="{ down: change(index) < 0 }">
            <v-icon :icon="change(index) > 0 ? 'mdi-arrow-up' : 'mdi-arrow-down'" size="14" />{{ Math.abs(change(index)) }} điểm
          </span>
          <template v-if="canEdit">
            <v-btn size="small" variant="text" icon="mdi-pencil" title="Sửa" class="no-print" @click="$emit('edit', session)" />
            <v-btn size="small" variant="text" icon="mdi-delete" title="Xóa" color="error" class="no-print" @click="$emit('remove', session.id)" />
          </template>
        </div>
        <h3>{{ session.content }}</h3>
        <p class="text-caption muted mb-3">{{ session.specialistName }}</p>

        <div class="skill-grid">
          <div v-for="(key, i) in skillKeys" :key="key" class="bar-row">
            <span>{{ skillNames[i] }}</span>
            <div class="bar"><i :style="{ width: session[key] * 10 + '%' }"></i></div>
            <b>{{ session[key] }}</b>
          </div>
        </div>

        <p v-if="session.comment" class="note"><v-icon icon="mdi-comment-text-outline" size="18" /> {{ session.comment }}</p>
        <p v-if="session.homework" class="note homework"><v-icon icon="mdi-home-heart" size="18" /> {{ session.homework }}</p>
      </div>
    </v-timeline-item>
  </v-timeline>
</template>

<style src="./SessionTimeline.css"></style>
