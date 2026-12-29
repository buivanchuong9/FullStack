// Nội dung chữ và ảnh của trang chủ

// ảnh trượt ở banner
export const slides = [
  { image: '/images/chuong-trinh-1.jpg', alt: 'Các bé ngồi chơi cùng nhau' },
  { image: '/images/hoat-dong-2.jpg', alt: 'Trao đổi cùng phụ huynh' },
  { image: '/images/gioi-thieu.jpg', alt: 'Phụ huynh và các bé' },
]

export const reasons = [
  { icon: 'mdi-clipboard-text-search-outline', title: 'Đánh giá trước khi học', text: 'Xác định khả năng hiện tại của con rồi mới chọn chương trình.' },
  { icon: 'mdi-account-heart-outline', title: 'Bác sĩ theo sát', text: 'Mỗi trẻ có bác sĩ phụ trách và mục tiêu riêng.' },
  { icon: 'mdi-chart-line', title: 'Đo bằng 4 kỹ năng', text: 'Nghe hiểu, phát âm, vốn từ, giao tiếp được ghi lại từng buổi.' },
  { icon: 'mdi-home-heart', title: 'Gia đình cùng tham gia', text: 'Phụ huynh có nhận xét và bài tập để luyện cùng con ở nhà.' },
]

// mục "Kiểm tra nhanh" theo độ tuổi (chỉ để tham khảo)
export const ageChecks = [
  { age: '12 tháng', signs: ['Chưa bập bẹ', 'Ít quay lại khi được gọi tên', 'Chưa biết chỉ tay hay vẫy chào'] },
  { age: '18 tháng', signs: ['Nói được rất ít từ', 'Ít bắt chước âm thanh, lời nói', 'Chưa làm theo yêu cầu đơn giản'] },
  { age: '2 tuổi', signs: ['Chưa ghép được 2 từ', 'Vốn từ tăng rất chậm', 'Ít chủ động giao tiếp'] },
  { age: '3 tuổi', signs: ['Người trong nhà cũng khó hiểu con nói', 'Chưa nói được câu ngắn', 'Khó trả lời câu hỏi đơn giản'] },
]

export const steps = [
  { title: 'Đặt lịch hẹn', text: 'Tạo hồ sơ cho con và chọn thời gian đến trung tâm.' },
  { title: 'Đánh giá', text: 'Bác sĩ trao đổi với gia đình và đánh giá ngôn ngữ của trẻ.' },
  { title: 'Học tại trung tâm', text: 'Trẻ học theo chương trình hợp độ tuổi và mức độ.' },
  { title: 'Theo dõi tại nhà', text: 'Xem nhận xét, bài tập sau mỗi buổi trên website.' },
]

export const questions = [
  { q: 'Bao nhiêu tuổi thì nên đưa con đi đánh giá?', a: 'Khi bố mẹ thấy lo lắng thì nên đi, không cần chờ đến một mốc tuổi. Đánh giá sớm giúp biết con có cần hỗ trợ hay không.' },
  { q: 'Trẻ chậm nói có tự hết không?', a: 'Một số trẻ tự bắt kịp, một số cần được hỗ trợ. Chỉ quan sát ở nhà thì khó phân biệt, nên để bác sĩ đánh giá trực tiếp.' },
  { q: 'Buổi đánh giá đầu tiên cần chuẩn bị gì?', a: 'Sổ khám và kết quả trước đây (nếu có), vài video ngắn lúc con chơi ở nhà, danh sách từ con đang nói được.' },
  { q: 'Phụ huynh theo dõi việc học của con ở đâu?', a: 'Đăng nhập website, vào Hồ sơ trẻ và chọn Tiến độ để xem điểm kỹ năng, nhận xét của từng buổi.' },
]

export const gallery = [
  { image: '/images/hoat-dong-1.jpg', title: 'Một trường mầm non ở Nghệ An' },
  { image: '/images/hoat-dong-3.jpg', title: 'Mẹ đưa con đi học' },
  { image: '/images/chuong-trinh-2.jpg', title: 'Cùng con làm quen' },
  { image: '/images/chuong-trinh-3.jpg', title: 'Giờ sinh hoạt ngoài trời' },
]

// số liệu ví dụ cho biểu đồ minh họa (không phải của trẻ thật)
export const sampleProgress = [
  { name: 'Buổi đầu', data: [4, 3, 3, 4] },
  { name: 'Sau một thời gian', data: [7, 6, 7, 8] },
]

// chương trình thêm mới sẽ lấy ảnh xoay vòng trong danh sách này
export const programImages = [
  '/images/gioi-thieu.jpg',
  '/images/chuong-trinh-1.jpg',
  '/images/chuong-trinh-2.jpg',
  '/images/chuong-trinh-3.jpg',
]
