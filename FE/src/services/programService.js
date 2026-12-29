import api from './api'

export const getPrograms = () => api.get('/programs')
export const getProgramById = (id) => api.get(`/programs/${id}`)
export const addProgram = (program) => api.post('/programs', program)
export const updateProgram = (id, program) => api.put(`/programs/${id}`, program)
export const deleteProgram = (id) => api.delete(`/programs/${id}`)
