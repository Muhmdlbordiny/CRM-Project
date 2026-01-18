export interface User {
  id: string
  userName: string
  email: string
  firstName?: string
  lastName?: string
  roles: string[]
}

export interface LoginResponse {
  accessToken: string
  refreshToken: string
  expiresIn: number
  user: User
}

export interface Customer {
  id: string
  name: string
  email?: string
  phone?: string
  company?: string
  address?: string
  source?: string
  status: CustomerStatus
  industry?: string
  website?: string
  notes?: string
  createdAt: string
  updatedAt?: string
}

export enum CustomerStatus {
  Lead = 0,
  Prospect = 1,
  Customer = 2,
}

export interface PagedResult<T> {
  items: T[]
  totalCount: number
  page: number
  pageSize: number
  totalPages: number
  hasPreviousPage: boolean
  hasNextPage: boolean
}

export interface ApiResponse<T> {
  success: boolean
  data?: T
  message?: string
  errors?: Record<string, string[]>
}
