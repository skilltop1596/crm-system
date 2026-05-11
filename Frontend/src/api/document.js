import service from './axios'

export const getDocuments = (params) => {
  return service.get('/document', { params })
}

export const getDocumentById = (id) => {
  return service.get(`/document/${id}`)
}

export const createDocument = (data) => {
  return service.post('/document', data)
}

export const updateDocument = (data) => {
  return service.put('/document', data)
}

export const deleteDocument = (id) => {
  return service.delete(`/document/${id}`)
}

export const searchDocuments = (keyword) => {
  return service.get('/document/search', { params: { keyword } })
}

export const getDocumentVersions = (id) => {
  return service.get(`/document/${id}/versions`)
}