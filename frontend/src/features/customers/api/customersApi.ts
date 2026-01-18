import api from '../../../utils/axiosInstance'
import { Customer, PagedResult, ApiResponse } from '../../../types'

export interface CustomerFilter {
  page?: number
  pageSize?: number
  status?: number
  source?: string
  search?: string
  sortBy?: string
  sortOrder?: string
}

export const getCustomers = async (filter: CustomerFilter = {}): Promise<ApiResponse<PagedResult<Customer>>> => {
  const response = await api.get<ApiResponse<PagedResult<Customer>>>('/customers', { params: filter })
  return response.data
}

export const getCustomerById = async (id: string): Promise<ApiResponse<Customer>> => {
  const response = await api.get<ApiResponse<Customer>>(`/customers/${id}`)
  return response.data
}

export const createCustomer = async (customer: Partial<Customer>): Promise<void> => {
  await api.post('/customers', customer)
}

export const updateCustomer = async (id: string, customer: Partial<Customer>): Promise<void> => {
  await api.put(`/customers/${id}`, customer)
}

export const deleteCustomer = async (id: string): Promise<void> => {
  await api.delete(`/customers/${id}`)
}
