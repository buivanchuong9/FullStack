<!-- Form sửa hồ sơ bác sĩ, dùng ở trang tài khoản (bác sĩ) và quản lý tài khoản (admin) -->
<script setup>
import { computed, onMounted, ref } from 'vue'
import { getSpecialistById, updateSpecialist, uploadPhoto } from '@/services/specialistService'
import { useNotifyStore } from '@/stores/notify'
import { getError } from '@/services/api'
import SpecialistPortrait from '@/components/SpecialistPortrait/SpecialistPortrait.vue'

const props = defineProps({
  id: Number,
  closable: Boolean, // hiện nút Đóng khi form nằm trong hộp thoại
})
const emit = defineEmits(['saved', 'close'])

const notify = useNotifyStore()
const form = ref(null)
const error = ref('')
const saving = ref(false)
const uploading = ref(false)
const fileInput = ref(null)

// bằng cấp tách theo dòng để xem trước
const degrees = computed(() => (form.value?.degree || '').split('\n').filter((line) => line.trim()))

onMounted(async () => {
  try {
    form.value = (await getSpecialistById(props.id)).data
  } catch (e) {
    error.value = getError(e)
  }
})

function checkPhoto(file) {
  if (!/\.(jpe?g|png|webp)$/i.test(file.name)) return `"${file.name}" không phải ảnh JPG, PNG hoặc WEBP`
  if (file.size > 2 * 1024 * 1024) return `Ảnh tối đa 2 MB, "${file.name}" nặng ${(file.size / 1024 / 1024).toFixed(1)} MB`
  return ''
}

// chọn ảnh xong là tải lên ngay, bấm Lưu hồ sơ mới ghi vào hồ sơ
async function upload(event) {
  const file = event.target.files[0]
  event.target.value = '' // để chọn lại cùng một file vẫn nhận
  if (!file) return

  // báo ngay ở FE, khỏi phải gửi file lên rồi mới biết sai
  error.value = checkPhoto(file)
  if (error.value) return

  uploading.value = true
  try {
    form.value.photoUrl = (await uploadPhoto(file)).data.url
    notify.success('Đã tải ảnh lên, bấm Lưu hồ sơ để áp dụng')
  } catch (e) {
    error.value = getError(e)
  } finally {
    uploading.value = false
  }
}

async function save() {
  error.value = ''
  saving.value = true
  try {
    await updateSpecialist(props.id, form.value)
    notify.success('Đã lưu hồ sơ bác sĩ')
    emit('saved')
  } catch (e) {
    error.value = getError(e)
  } finally {
    saving.value = false
  }
}
</script>

<template>
  <div>
    <v-alert v-if="error && !form" type="error" variant="tonal" class="mb-4">{{ error }}</v-alert>
    <v-progress-linear v-if="!form && !error" indeterminate color="primary" />

    <form v-if="form" @submit.prevent="save">
    <!-- xem trước: thay đổi ngay khi đang gõ -->
    <div class="profile-preview">
      <SpecialistPortrait :specialist="form" class="profile-photo" />
      <div class="profile-info">
        <p class="eyebrow">{{ form.title || 'Chưa có chức danh' }}</p>
        <h3>{{ form.fullName }}</h3>
        <p class="muted">{{ form.specialty || 'Chưa có chuyên môn chính' }}</p>
        <div class="d-flex flex-wrap ga-2 mt-2">
          <v-chip size="small" color="primary" prepend-icon="mdi-briefcase-outline">
            {{ form.experience || 0 }} năm kinh nghiệm
          </v-chip>
          <v-chip size="small" color="secondary" prepend-icon="mdi-certificate-outline">
            {{ degrees.length }} bằng cấp, chứng chỉ
          </v-chip>
        </div>
      </div>
    </div>

    <h4 class="profile-heading">Thông tin chuyên môn</h4>
    <v-row dense>
      <v-col cols="12" sm="8">
        <v-text-field v-model="form.title" label="Chức danh" prepend-inner-icon="mdi-stethoscope" />
      </v-col>
      <v-col cols="12" sm="4">
        <v-text-field
          v-model.number="form.experience" label="Kinh nghiệm" suffix="năm" type="number" min="0" max="60"
          prepend-inner-icon="mdi-briefcase-outline"
        />
      </v-col>
      <v-col cols="12">
        <v-text-field v-model="form.specialty" label="Chuyên môn chính" prepend-inner-icon="mdi-star-outline" />
      </v-col>
    </v-row>

    <h4 class="profile-heading">Giới thiệu</h4>
    <v-textarea
      v-model="form.degree" label="Bằng cấp, chứng chỉ" hint="Mỗi dòng một ý" persistent-hint
      prepend-inner-icon="mdi-certificate-outline" rows="3" auto-grow class="mb-3"
    />
    <v-textarea v-model="form.bio" label="Lời giới thiệu" prepend-inner-icon="mdi-text" rows="3" auto-grow counter />

    <h4 class="profile-heading mt-4">Ảnh chân dung</h4>
    <div class="d-flex align-center flex-wrap ga-2">
      <input ref="fileInput" type="file" accept=".jpg,.jpeg,.png,.webp" hidden @change="upload" />
      <v-btn variant="outlined" color="primary" prepend-icon="mdi-upload" :loading="uploading" @click="fileInput.click()">
        Tải ảnh lên
      </v-btn>
      <v-btn v-if="form.photoUrl" variant="text" color="error" prepend-icon="mdi-delete-outline" @click="form.photoUrl = ''">
        Bỏ ảnh
      </v-btn>
      <span class="text-body-2 muted">JPG, PNG, WEBP, tối đa 2 MB</span>
    </div>

    <v-alert v-if="error" type="error" variant="tonal" class="mt-4">{{ error }}</v-alert>
    <div class="d-flex justify-end ga-2 mt-5">
      <v-btn v-if="closable" variant="text" @click="emit('close')">Đóng</v-btn>
      <v-btn type="submit" color="primary" prepend-icon="mdi-content-save-outline" :loading="saving">Lưu hồ sơ</v-btn>
    </div>
    </form>
  </div>
</template>

<style src="./SpecialistForm.css"></style>
