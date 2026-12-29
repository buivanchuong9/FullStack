<script setup>
import { computed, onMounted, ref } from 'vue'
import { useNotifyStore } from '@/stores/notify'
import * as programService from '@/services/programService'
import { getError } from '@/services/api'
import PageCard from '@/components/PageCard/PageCard.vue'

const notify = useNotifyStore()
const programs = ref([])
const keyword = ref('')
const error = ref('')
const dialog = ref(false)
const form = ref({})

const filtered = computed(() =>
  programs.value.filter((p) => p.name.toLowerCase().includes((keyword.value || '').toLowerCase())),
)

async function run(action, message) {
  error.value = ''
  try {
    await action?.()
    if (message) notify.success(message)
    programs.value = (await programService.getPrograms()).data
  } catch (e) {
    error.value = getError(e)
  }
}

onMounted(() => run())

function openForm(program) {
  form.value = program ? { ...program } : { name: '', ageRange: '', description: '', duration: '', schedule: '', goals: '', signs: '', stages: '', activities: '', parentRole: '' }
  error.value = ''
  dialog.value = true
}

function save() {
  run(async () => {
    if (form.value.id) await programService.updateProgram(form.value.id, form.value)
    else await programService.addProgram(form.value)
    dialog.value = false
  }, 'Đã lưu chương trình')
}

function remove(program) {
  if (!confirm(`Xóa chương trình "${program.name}"?`)) return
  run(() => programService.deleteProgram(program.id), 'Đã xóa chương trình')
}
</script>

<template>
  <PageCard
    title="Quản lý chương trình can thiệp"
    :subtitle="`${programs.length} chương trình đang hiển thị ở trang chủ`"
    :error="error"
  >
    <template #actions>
      <v-btn color="primary" prepend-icon="mdi-plus" @click="openForm()">Thêm chương trình</v-btn>
    </template>

    <v-text-field v-model="keyword" label="Tìm theo tên" prepend-inner-icon="mdi-magnify" hide-details clearable class="mb-4" />

    <v-row>
      <v-col v-for="program in filtered" :key="program.id" cols="12" md="6">
        <v-card border flat class="pa-4 d-flex flex-column" height="100%">
          <h3 class="text-subtitle-1 font-weight-bold">{{ program.name }}</h3>
          <p class="text-body-2 muted mb-2">Độ tuổi: {{ program.ageRange || 'Chưa ghi' }}</p>
          <p class="text-body-2 mb-2">{{ program.description }}</p>
          <p class="text-body-2 muted mb-4">{{ program.duration || 'Chưa ghi thời lượng' }} · {{ program.schedule || 'Chưa có lịch' }}</p>
          <div class="d-flex ga-2 mt-auto">
            <v-btn size="small" variant="outlined" color="primary" prepend-icon="mdi-pencil" @click="openForm(program)">Sửa</v-btn>
            <v-btn size="small" variant="text" color="error" prepend-icon="mdi-delete" @click="remove(program)">Xóa</v-btn>
          </div>
        </v-card>
      </v-col>
    </v-row>
    <p v-if="filtered.length === 0" class="muted text-center py-6">Không có chương trình nào.</p>
  </PageCard>

  <v-dialog v-model="dialog" max-width="560">
    <PageCard :title="form.id ? 'Sửa chương trình' : 'Thêm chương trình'" :error="error">
      <form @submit.prevent="save">
        <v-text-field v-model="form.name" label="Tên chương trình" required />
        <v-text-field v-model="form.ageRange" label="Độ tuổi" placeholder="Ví dụ: 3 - 6 tuổi" />
        <v-textarea v-model="form.description" label="Mô tả" rows="3" />
        <v-text-field v-model="form.duration" label="Thời lượng khóa" placeholder="Ví dụ: 3 tháng" />
        <v-text-field v-model="form.schedule" label="Lịch học" placeholder="Ví dụ: 2 buổi/tuần" />
        <v-textarea v-model="form.goals" label="Mục tiêu (mỗi dòng một ý)" rows="3" />
        <v-textarea v-model="form.signs" label="Trẻ nào nên tham gia (mỗi dòng một ý)" rows="3" />
        <v-textarea v-model="form.stages" label="Lộ trình (mỗi dòng: Tên giai đoạn: mô tả)" rows="3" />
        <v-textarea v-model="form.activities" label="Hoạt động trong buổi (mỗi dòng một ý)" rows="3" />
        <v-textarea v-model="form.parentRole" label="Gia đình phối hợp (mỗi dòng một ý)" rows="3" />
        <div class="d-flex justify-end ga-2">
          <v-btn variant="text" @click="dialog = false">Đóng</v-btn>
          <v-btn type="submit" color="primary">Lưu</v-btn>
        </div>
      </form>
    </PageCard>
  </v-dialog>
</template>

<style src="./ProgramsView.css"></style>
