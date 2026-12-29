<!-- Hộp thoại hỏi lại trước khi thay đổi. Cha đưa vào message, nhận confirm hoặc cancel -->
<script setup>
defineProps({
  message: String, // có nội dung thì hộp thoại hiện ra
})
defineEmits(['confirm', 'cancel'])
</script>

<template>
  <v-dialog :model-value="!!message" max-width="440" @update:model-value="$emit('cancel')">
    <v-card class="pa-6">
      <h3 class="text-h6 mb-2">Xác nhận thay đổi</h3>
      <p class="mb-6">{{ message }}</p>
      <div class="d-flex justify-end ga-2">
        <v-btn variant="text" @click="$emit('cancel')">Không</v-btn>
        <v-btn color="primary" @click="$emit('confirm')">Đồng ý</v-btn>
      </div>
    </v-card>
  </v-dialog>
</template>

<style src="./ConfirmDialog.css"></style>
