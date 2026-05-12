import service from './axios'

export const getUsers = (params) => {
  return service.get('/user', { params })
}

export const getUserById = (id) => {
  return service.get(`/user/${id}`)
}

export const createUser = (data) => {
  return service.post('/user', data)
}

export const updateUser = (data) => {
  return service.put('/user', data)
}

export const deleteUser = (id) => {
  return service.delete(`/user/${id}`)
}

export const getRoles = (params) => {
  return service.get('/role', { params })
}

export const getRoleById = (id) => {
  return service.get(`/role/${id}`)
}

export const createRole = (data) => {
  return service.post('/role', data)
}

export const updateRole = (data) => {
  return service.put('/role', data)
}

export const deleteRole = (id) => {
  return service.delete(`/role/${id}`)
}

export const getPermissions = (params) => {
  return service.get('/permission', { params })
}

export const getPermissionTree = () => {
  return service.get('/permission/tree')
}

export const createPermission = (data) => {
  return service.post('/permission', data)
}

export const updatePermission = (data) => {
  return service.put('/permission', data)
}

export const deletePermission = (id) => {
  return service.delete(`/permission/${id}`)
}

export const getModules = (params) => {
  return service.get('/module', { params })
}

export const getModuleTree = () => {
  return service.get('/module/tree')
}