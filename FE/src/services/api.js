import axios from 'axios'

// axios dùng chung cho cả dự án
const api = axios.create({
  // địa chỉ BE khai báo trong file FE/.env
  baseURL: import.meta.env.VITE_API_URL || 'http://localhost:5090/api',
})

// tự gắn token JWT vào mỗi request
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token')
  if (token) config.headers.Authorization = `Bearer ${token}`
  return config
})

// token hết hạn thì quay về trang đăng nhập
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      localStorage.clear()
      window.location.href = '/login'
    }
    return Promise.reject(error)
  },
)

// câu báo lỗi mặc định theo mã, dùng khi BE không gửi message
const messages = {
  400: 'Dữ liệu gửi lên không hợp lệ',
  401: 'Phiên đăng nhập đã hết hạn',
  403: 'Bạn không có quyền xem hoặc sửa dữ liệu này',
  404: 'Không tìm thấy dữ liệu',
  409: 'Dữ liệu bị trùng hoặc đã được người khác thay đổi',
  500: 'Lỗi máy chủ, thử lại sau',
}

// đổi lỗi của axios thành câu hiển thị, kèm mã lỗi
export function getError(error) {
  // không có response nghĩa là không gọi tới được BE
  if (!error.response) return 'Không kết nối được máy chủ, hãy kiểm tra BE đã chạy chưa'

  const { status, data } = error.response
  const validation = data?.errors && Object.values(data.errors).flat().join(', ')
  const message = data?.message || validation || messages[status] || 'Có lỗi xảy ra'
  return `${message} (mã lỗi ${status})`
}

export default api
