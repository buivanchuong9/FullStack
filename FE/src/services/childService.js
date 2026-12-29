import api from './api'

export const getChildren = () => api.get('/children')
export const getChildById = (id) => api.get(`/children/${id}`)
export const addChild = (child) => api.post('/children', child)
export const updateChild = (id, child) => api.put(`/children/${id}`, child)
export const updateAssessment = (id, assessment) => api.put(`/children/${id}/assessment`, assessment)
export const deleteChild = (id) => api.delete(`/children/${id}`)
export const assignSpecialist = (id, specialistId) =>
  api.put(`/children/${id}/specialist`, { specialistId })
