import api from './api'

export const getUsers = (role) => api.get('/users', { params: { role } })
export const addUser = (user) => api.post('/users', user)
export const updateUser = (id, user) => api.put(`/users/${id}`, user)
