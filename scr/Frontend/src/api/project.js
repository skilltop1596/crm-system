import service from './axios'

export const getProjects = (params) => {
  return service.get('/project', { params })
}

export const getProjectById = (id) => {
  return service.get(`/project/${id}`)
}

export const createProject = (data) => {
  return service.post('/project', data)
}

export const updateProject = (data) => {
  return service.put('/project', data)
}

export const deleteProject = (id) => {
  return service.delete(`/project/${id}`)
}

export const archiveProject = (id) => {
  return service.put(`/project/${id}/archive`)
}