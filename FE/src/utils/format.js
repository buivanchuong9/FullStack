// các hàm định dạng dùng chung
export const formatDate = (value) => new Date(value).toLocaleDateString('vi-VN')

export const formatTime = (value) =>
  new Date(value).toLocaleTimeString('vi-VN', { hour: '2-digit', minute: '2-digit' })

// tính tuổi từ ngày sinh: dưới 3 tuổi thì ghi theo tháng
export function getAge(birthDate) {
  const birth = new Date(birthDate)
  const now = new Date()
  const months = (now.getFullYear() - birth.getFullYear()) * 12 + now.getMonth() - birth.getMonth()
  if (months < 36) return `${months} tháng`
  return `${Math.floor(months / 12)} tuổi`
}

// chữ cái đầu của tên để làm ảnh đại diện
export const getInitial = (name = '') => name.trim().split(' ').pop().charAt(0).toUpperCase()

export const statusColors = {
  'Chờ xác nhận': 'secondary',
  'Đã xác nhận': 'primary',
  'Hoàn thành': 'success',
  'Đã hủy': 'grey',
}

// nội dung nhiều dòng -> mảng, mỗi dòng một ý
export const toLines = (text) => (text || '').split('\n').filter((line) => line.trim())

// "Phạm Thu Hà" -> "TH"
export const getMonogram = (name = '') =>
  name.trim().split(' ').slice(-2).map((word) => word.charAt(0).toUpperCase()).join('')
