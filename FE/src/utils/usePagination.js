// Phân trang phía FE: đưa danh sách đã lọc vào, lấy ra đúng trang đang xem
import { computed, ref, watch } from 'vue'

export function usePagination(list, size = 20) {
  const page = ref(1)
  const pageCount = computed(() => Math.ceil(list.value.length / size))
  const pageItems = computed(() => list.value.slice((page.value - 1) * size, page.value * size))

  // lọc làm danh sách ngắn lại thì không đứng ở trang trống
  watch(pageCount, (count) => (page.value = Math.min(page.value, Math.max(count, 1))))

  return { page, pageCount, pageItems }
}
