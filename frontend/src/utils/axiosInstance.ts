import axios from 'axios'

const api = axios.create({
  baseURL:  'https://localhost:44398/api/v1',
  withCredentials: false,
})

api.interceptors.request.use((config) => {
  const token = localStorage.getItem('access_token')
  if (token && config.headers) {
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

api.interceptors.response.use(
  (response) => response,
  async (error) => {
    const originalRequest = error.config

    if (
      error.response?.status === 401 &&
      !originalRequest._retry &&
      localStorage.getItem('refresh_token')
    ) {
      originalRequest._retry = true

      try {
        const refreshToken = localStorage.getItem('refresh_token')
        const res = await axios.post(
          `${ 'https://localhost:44398/api/v1'}/auth/refresh-token`,
          { refreshToken }
        )

        localStorage.setItem('access_token', res.data.data.accessToken)
        localStorage.setItem('refresh_token', res.data.data.refreshToken)

        originalRequest.headers.Authorization = `Bearer ${res.data.data.accessToken}`
        return api(originalRequest)
      } catch {
        localStorage.clear()
        window.location.href = '/login'
      }
    }

    return Promise.reject(error)
  }
)

export default api
