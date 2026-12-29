<!-- Form sửa hồ sơ bác sĩ, dùng ở trang tài khoản (bác sĩ) và quản lý tài khoản (admin) -->
<script setup>
import { onMounted, ref } from 'vue'
import { getSpecialistById, updateSpecialist } from '@/services/specialistService'
import { useNotifyStore } from '@/stores/notify'
import { getError } from '@/services/api'

const props = defineProps({
  id: Number,
})
const emit = defineEmits(['saved'])

const notify = useNotifyStore()
const form = ref(null)
const error = ref('')

onMounted(async () => {
  try {
    form.value = (await getSpecialistById(props.id)).data
  } catch (e) {
    error.value = getError(e)
  }
})

async function save() {
  error.value = ''
  try {
    await updateSpecialist(props.id, form.value)
    notify.success('Đã lưu hồ sơ bác sĩ')
    emit('saved')
  } catch (e) {
    error.value = getError(e)
  }
}
</script>

<template>
  <v-alert v-if="error" type="error" variant="tonal" class="mb-4">{{ error }}</v-alert>
  <form v-if="form" @submit.prevent="save">
    <v-text-field v-model="form.title" label="Chức danh" />
    <v-text-field v-model="form.specialty" label="Chuyên môn chính" />
    <v-text-field v-model.number="form.experience" label="Số năm kinh nghiệm" type="number" min="0" max="60" />
    <v-textarea v-model="form.degree" label="Bằng cấp, chứng chỉ (mỗi dòng một ý)" rows="3" />
    <v-textarea v-model="form.bio" label="Lời giới thiệu" rows="3" />
    <v-text-field v-model="form.photoUrl" label="Đường dẫn ảnh chân dung" placeholder="/images/ten-anh.jpg" />
    <v-btn type="submit" color="primary">Lưu hồ sơ</v-btn>
  </form>
</template>

<style src="./SpecialistForm.css"></style>
