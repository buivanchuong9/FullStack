import api from './api'

export const getSpecialists = () => api.get('/specialists')
export const getSpecialistById = (id) => api.get(`/specialists/${id}`)
export const updateSpecialist = (id, profile) => api.put(`/specialists/${id}`, profile)
export const uploadPhoto = (file) => {
  const data = new FormData()
  data.append('file', file)
  return api.post('/specialists/photo', data)
}
