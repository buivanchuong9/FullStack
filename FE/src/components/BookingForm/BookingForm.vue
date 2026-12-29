<!-- Form đặt lịch. Cha đưa danh sách trẻ, nhận lại sự kiện submit kèm dữ liệu -->
<script setup>
import { computed, onMounted, ref, watch } from 'vue'
import { getSpecialists } from '@/services/specialistService'
import { getError } from '@/services/api'
import PageCard from '@/components/PageCard/PageCard.vue'

const props = defineProps({
  children: Array,
  error: String,
})
const emit = defineEmits(['submit', 'close'])

const hours = ['08:00', '09:00', '10:00', '14:00', '15:00', '16:00', '17:00']
const form = ref({ childId: props.children[0]?.id, type: 'Đánh giá', date: '', hour: null, note: '', specialistId: null })

const specialists = ref([])
const loadError = ref('')
onMounted(async () => {
  try {
    specialists.value = (await getSpecialists()).data
  } catch (e) {
    loadError.value = getError(e)
  }
})

const child = computed(() => props.children.find((c) => c.id === form.value.childId))

// bé đã được đánh giá thì mới đặt tư vấn được
const assessed = computed(() => !!child.value?.diagnosis)
watch(assessed, (value) => (form.value.type = value ? 'Tư vấn' : 'Đánh giá'), { immediate: true })

// chỉ đặt từ ngày mai
const tomorrow = new Date(Date.now() + 24 * 60 * 60 * 1000).toLocaleDateString('sv')
const isSunday = computed(() => !!form.value.date && new Date(form.value.date).getDay() === 0)

function submit() {
  const { childId, type, date, hour, note, specialistId } = form.value
  if (!date || !hour || isSunday.value) return
  emit('submit', { childId, type, note, specialistId, time: `${date}T${hour}` })
}
</script>

<template>
  <PageCard title="Đặt lịch" :error="error || loadError">
    <p v-if="children.length === 0">
      Bạn cần <RouterLink to="/children">tạo hồ sơ trẻ</RouterLink> trước khi đặt lịch.
    </p>

    <form v-else @submit.prevent="submit">
      <v-select v-model="form.childId" :items="children" item-title="fullName" item-value="id" label="Trẻ" />
      <v-radio-group v-model="form.type" inline color="primary" label="Loại lịch">
        <v-radio label="Đánh giá" value="Đánh giá" />
        <v-radio label="Tư vấn" value="Tư vấn" :disabled="!assessed" />
      </v-radio-group>
      <p class="text-body-2 muted mb-4">
        {{ !assessed
          ? 'Bé chưa được đánh giá nên cần đặt buổi Đánh giá trước. Sau đó mới đặt được Tư vấn.'
          : form.type === 'Tư vấn'
            ? 'Trao đổi với bác sĩ về việc luyện tập và tiến bộ của con.'
            : 'Đánh giá lại khả năng ngôn ngữ của con.' }}
      </p>
      <v-text-field
        v-if="child?.specialistId" :model-value="child.specialistName" label="Bác sĩ phụ trách" readonly
        hint="Bác sĩ đang theo bé, trung tâm sẽ phê duyệt" persistent-hint class="mb-3"
      />
      <v-select
        v-else v-model="form.specialistId" :items="specialists" item-title="fullName" item-value="id"
        label="Bác sĩ mong muốn" placeholder="Để trung tâm sắp xếp" persistent-placeholder clearable
        hint="Trung tâm sẽ xem lịch và phê duyệt bác sĩ khám" persistent-hint class="mb-3"
      />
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
      <p class="text-body-2 muted mb-3">
        Lịch ở trạng thái chờ cho đến khi trung tâm phê duyệt. Nhận lịch từ thứ 2 đến thứ 7.
      </p>
      <div class="d-flex justify-end ga-2">
        <v-btn variant="text" @click="emit('close')">Đóng</v-btn>
        <v-btn type="submit" color="primary" :disabled="!form.date || !form.hour || isSunday">Đặt lịch</v-btn>
      </div>
    </form>
  </PageCard>
</template>

<style src="./BookingForm.css"></style>
