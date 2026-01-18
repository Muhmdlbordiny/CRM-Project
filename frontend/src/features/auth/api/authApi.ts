import api from '../../../utils/axiosInstance'
import { LoginResponse, ApiResponse } from '../../../types'

export interface RegisterRequest {
  userName: string
  email: string
  password: string
  confirmPassword: string
  firstName?: string
  lastName?: string
  phoneNumber?: string
}

export const register = async (data: RegisterRequest): Promise<ApiResponse<LoginResponse>> => {
  const response = await api.post<ApiResponse<LoginResponse>>('/auth/register', data)
  return response.data
}

export const login = async (email: string, password: string): Promise<ApiResponse<LoginResponse>> => {
  const response = await api.post<ApiResponse<LoginResponse>>('/auth/login', { email, password })
  return response.data
}

export const refreshToken = async (refreshToken: string): Promise<ApiResponse<LoginResponse>> => {
  const response = await api.post<ApiResponse<LoginResponse>>('/auth/refresh-token', { refreshToken })
  return response.data
}

export const logout = async (refreshToken: string): Promise<void> => {
  await api.post('/auth/logout', { refreshToken })
}
