import service from './axios'

export const getFeedbacks = (params) => {
  return service.get('/feedback', { params })
}

export const getFeedbackById = (id) => {
  return service.get(`/feedback/${id}`)
}

export const createFeedback = (data) => {
  return service.post('/feedback', data)
}

export const updateFeedback = (data) => {
  return service.put('/feedback', data)
}

export const deleteFeedback = (id) => {
  return service.delete(`/feedback/${id}`)
}