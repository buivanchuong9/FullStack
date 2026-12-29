<!-- Form đặt lịch. Cha đưa danh sách trẻ, nhận lại sự kiện submit kèm dữ liệu -->
<script setup>
import { computed, ref } from 'vue'
import PageCard from '@/components/PageCard/PageCard.vue'

const props = defineProps({
  children: Array,
  error: String,
})
const emit = defineEmits(['submit', 'close'])

const hours = ['08:00', '09:00', '10:00', '14:00', '15:00', '16:00', '17:00']
const form = ref({ childId: props.children[0]?.id, type: 'Đánh giá', date: '', hour: null, note: '' })

// chỉ đặt từ ngày mai
const tomorrow = new Date(Date.now() + 24 * 60 * 60 * 1000).toLocaleDateString('sv')
const isSunday = computed(() => !!form.value.date && new Date(form.value.date).getDay() === 0)

function submit() {
  const { childId, type, date, hour, note } = form.value
  if (!date || !hour || isSunday.value) return
  emit('submit', { childId, type, note, time: `${date}T${hour}` })
}
</script>

<template>
  <PageCard title="Đặt lịch" :error="error">
    <p v-if="children.length === 0">
      Bạn cần <RouterLink to="/children">tạo hồ sơ trẻ</RouterLink> trước khi đặt lịch.
    </p>

    <form v-else @submit.prevent="submit">
      <v-select v-model="form.childId" :items="children" item-title="fullName" item-value="id" label="Trẻ" />
      <v-radio-group v-model="form.type" inline color="primary" label="Loại lịch">
        <v-radio label="Đánh giá" value="Đánh giá" />
        <v-radio label="Tư vấn" value="Tư vấn" />
      </v-radio-group>
      <v-row dense>
        <v-col cols="12" sm="7">
          <v-text-field
            v-model="form.date" label="Ngày" type="date" :min="tomorrow" required
            :error-messages="isSunday ? 'Trung tâm nghỉ chủ nhật' : ''"
          />
        </v-col>
        <v-col cols="12" sm="5">
          <v-select v-model="form.hour" :items="hours" label="Giờ" />
        </v-col>
      </v-row>
      <v-textarea v-model="form.note" label="Ghi chú cho trung tâm" rows="3" />
      <div class="d-flex justify-end ga-2">
        <v-btn variant="text" @click="emit('close')">Đóng</v-btn>
        <v-btn type="submit" color="primary" :disabled="!form.date || !form.hour || isSunday">Đặt lịch</v-btn>
      </div>
    </form>
  </PageCard>
</template>

<style src="./BookingForm.css"></style>
