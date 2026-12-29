<!-- Phụ huynh chọn độ tuổi và đánh dấu dấu hiệu nhìn thấy ở con -->
<script setup>
import { computed, ref } from 'vue'
import { ageChecks } from '@/utils/homeContent'

defineProps({ bookingLink: String })

const age = ref(0) // vị trí độ tuổi đang chọn
const checked = ref([])

const current = computed(() => ageChecks[age.value])

function chooseAge(index) {
  age.value = index
  checked.value = []
}
</script>

<template>
  <div class="check-box">
    <div class="age-tabs">
      <button
        v-for="(item, index) in ageChecks"
        :key="item.age"
        type="button"
        :class="{ active: index === age }"
        @click="chooseAge(index)"
      >
        {{ item.age }}
      </button>
    </div>

    <v-row class="pa-6 pa-md-10">
      <v-col cols="12" md="7">
        <p class="font-weight-bold mb-3">Con đang có biểu hiện nào dưới đây?</p>
        <label v-for="sign in current.signs" :key="sign" class="sign-option" :class="{ on: checked.includes(sign) }">
          <input v-model="checked" type="checkbox" :value="sign" />
          {{ sign }}
        </label>
      </v-col>

      <v-col cols="12" md="5">
        <div class="result" :class="{ warn: checked.length }">
          <strong>{{ checked.length }}/{{ current.signs.length }}</strong>
          <h3>{{ checked.length ? 'Nên đưa con đi đánh giá' : 'Hãy đánh dấu điều bạn thấy' }}</h3>
          <p>
            {{ checked.length
              ? 'Bác sĩ sẽ xem trực tiếp để biết con có cần hỗ trợ hay không.'
              : 'Không đánh dấu mục nào không có nghĩa là loại trừ. Nếu vẫn lo, bạn cứ đưa con đi đánh giá.' }}
          </p>
          <v-btn color="secondary" size="large" block :to="bookingLink">Đặt lịch đánh giá</v-btn>
          <small>Chỉ để tham khảo, không phải chẩn đoán.</small>
        </div>
      </v-col>
    </v-row>
  </div>
</template>

<style src="./QuickCheck.css"></style>
