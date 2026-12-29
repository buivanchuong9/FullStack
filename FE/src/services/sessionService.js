import api from './api'

export const getSessions = (childId) => api.get('/sessions', { params: { childId } })
export const addSession = (session) => api.post('/sessions', session)
export const updateSession = (id, session) => api.put(`/sessions/${id}`, session)
export const deleteSession = (id) => api.delete(`/sessions/${id}`)
