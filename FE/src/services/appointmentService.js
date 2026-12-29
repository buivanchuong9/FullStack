import api from './api'

export const getAppointments = () => api.get('/appointments')
export const addAppointment = (appointment) => api.post('/appointments', appointment)
export const updateAppointment = (id, data) => api.put(`/appointments/${id}`, data)
export const cancelAppointment = (id) => api.put(`/appointments/${id}/cancel`)

// bác sĩ đổi trạng thái lịch của mình
export const changeAppointmentStatus = (id, status) =>
  api.put(`/appointments/${id}/status`, { status })
