import api from './api'

export const getAccount = () => api.get('/account')
export const updateAccount = (data) => api.put('/account', data)
export const changePassword = (data) => api.put('/account/password', data)
