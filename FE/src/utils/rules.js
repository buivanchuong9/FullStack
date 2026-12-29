// luật kiểm tra ô nhập, trả về true hoặc câu báo lỗi
export const required = (value) => !!value?.trim() || 'Không được để trống'

export const email = (value) => /^\S+@\S+\.\S+$/.test(value) || 'Email chưa đúng định dạng'

export const password = (value) => value.length >= 6 || 'Mật khẩu ít nhất 6 ký tự'

// không bắt buộc, có nhập thì phải đúng 10 số
export const phone = (value) => !value || /^0\d{9}$/.test(value) || 'Số điện thoại gồm 10 số, bắt đầu bằng 0'
