import service from './axios'

export const login = (data) => {
  return service.post('/auth/login', data)
}