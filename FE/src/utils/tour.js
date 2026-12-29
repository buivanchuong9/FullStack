// Hướng dẫn sử dụng cho người mới, dùng thư viện driver.js
import { driver } from 'driver.js'
import 'driver.js/dist/driver.css'

// mỗi bước: khoanh vào mục menu có data-tour tương ứng
const steps = {
  Parent: [
    ['/children', 'Hồ sơ trẻ', 'Bắt đầu ở đây: thêm hồ sơ cho con. Bấm vào tên con để xem tiến bộ và bài tập sau mỗi buổi.'],
    ['/appointments', 'Lịch hẹn', 'Có hồ sơ rồi thì đặt lịch, chọn bác sĩ mong muốn rồi chờ trung tâm duyệt; bạn cũng hủy lịch ở đây.'],
    ['/services', 'Chương trình', 'Xem các chương trình can thiệp để biết con hợp với chương trình nào.'],
    ['/specialists', 'Bác sĩ', 'Xem hồ sơ, bằng cấp và kinh nghiệm của từng bác sĩ.'],
  ],
  Specialist: [
    ['/dashboard', 'Tổng quan', 'Biểu đồ về các trẻ bạn đang phụ trách và lịch sắp tới.'],
    ['/children', 'Hồ sơ trẻ', 'Chọn một trẻ để ghi đánh giá, mục tiêu, rồi ghi từng buổi học: nội dung, điểm 4 kỹ năng, bài tập về nhà.'],
    ['/appointments', 'Lịch hẹn', 'Lịch trung tâm đã duyệt cho bạn. Mở "Hồ sơ" để đánh giá, khám xong kéo thẻ sang "Hoàn thành".'],
    ['profile', 'Tài khoản của tôi', 'Cập nhật ảnh, hồ sơ giới thiệu và đổi mật khẩu.'],
  ],
  Admin: [
    ['/users', 'Tài khoản', 'Bấm "Thêm tài khoản" để tạo bác sĩ. Biểu tượng thẻ bên cạnh bác sĩ dùng để sửa hồ sơ, tải ảnh.'],
    ['/children', 'Hồ sơ trẻ', 'Phân công bác sĩ phụ trách cho từng trẻ.'],
    ['/appointments', 'Lịch hẹn', 'Lịch chờ duyệt nằm trên cùng. Chọn bác sĩ còn trống rồi bấm "Phê duyệt".'],
    ['/dashboard', 'Tổng quan', 'Theo dõi số liệu của toàn trung tâm.'],
    ['profile', 'Tài khoản của tôi', 'Sửa thông tin cá nhân và đổi mật khẩu.'],
  ],
}

const find = (name) => document.querySelector(`[data-tour="${name}"]`)

export function startTour(user) {
  const list = (steps[user.role] || []).map(([target, title, description]) => ({
    // màn hình nhỏ không có menu ngang thì khoanh vào nút menu
    element: find(target) || find('menu'),
    popover: { title, description: find(target) ? description : `Mở menu này, chọn "${title}". ${description}` },
  }))

  list.unshift({
    popover: {
      title: `Chào ${user.fullName}!`,
      description: 'Mất khoảng 1 phút để làm quen. Bấm "Tiếp" để bắt đầu, hoặc bấm ✕ để bỏ qua.',
    },
  })
  list.push({
    element: find('help'),
    popover: { title: 'Xem lại hướng dẫn', description: 'Cần xem lại thì bấm nút này bất cứ lúc nào.' },
  })

  driver({
    steps: list,
    showProgress: true,
    progressText: '{{current}} / {{total}}',
    nextBtnText: 'Tiếp',
    prevBtnText: 'Quay lại',
    doneBtnText: 'Đã hiểu',
  }).drive()
}

// tự hiện một lần cho mỗi tài khoản trên trình duyệt này
export function startTourOnce(user) {
  const key = `tour-${user.id}`
  if (localStorage.getItem(key)) return
  localStorage.setItem(key, '1')
  startTour(user)
}
