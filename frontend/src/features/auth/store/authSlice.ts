import { createSlice, PayloadAction } from '@reduxjs/toolkit'
import { User } from '../../../types'

interface AuthState {
  isAuthenticated: boolean
  user?: User
}

const initialState: AuthState = {
  isAuthenticated: !!localStorage.getItem('access_token'),
  user: undefined,
}

const authSlice = createSlice({
  name: 'auth',
  initialState,
  reducers: {
    setCredentials: (
      state,
      action: PayloadAction<{
        accessToken: string
        refreshToken: string
        user: User
      }>
    ) => {
      const { accessToken, refreshToken, user } = action.payload
      localStorage.setItem('access_token', accessToken)
      localStorage.setItem('refresh_token', refreshToken)
      state.isAuthenticated = true
      state.user = user
    },
    logout: (state) => {
      localStorage.clear()
      state.isAuthenticated = false
      state.user = undefined
    },
  },
})

export const { setCredentials, logout } = authSlice.actions
export const selectIsAuthenticated = (state: { auth: AuthState }) => state.auth.isAuthenticated
export const selectUser = (state: { auth: AuthState }) => state.auth.user
export default authSlice.reducer
