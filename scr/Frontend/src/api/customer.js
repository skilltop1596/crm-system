import service from './axios'

export const getCustomers = (params) => {
  return service.get('/customer', { params })
}

export const getCustomerById = (id) => {
  return service.get(`/customer/${id}`)
}

export const createCustomer = (data) => {
  return service.post('/customer', data)
}

export const updateCustomer = (data) => {
  return service.put('/customer', data)
}

export const deleteCustomer = (id) => {
  return service.delete(`/customer/${id}`)
}

export const getContacts = (params) => {
  return service.get('/contact', { params })
}

export const getContactById = (id) => {
  return service.get(`/contact/${id}`)
}

export const createContact = (data) => {
  return service.post('/contact', data)
}

export const updateContact = (data) => {
  return service.put('/contact', data)
}

export const deleteContact = (id) => {
  return service.delete(`/contact/${id}`)
}

export const getFollowRecords = (params) => {
  return service.get('/followrecord', { params })
}

export const getFollowRecordById = (id) => {
  return service.get(`/followrecord/${id}`)
}

export const createFollowRecord = (data) => {
  return service.post('/followrecord', data)
}

export const updateFollowRecord = (data) => {
  return service.put('/followrecord', data)
}

export const deleteFollowRecord = (id) => {
  return service.delete(`/followrecord/${id}`)
}