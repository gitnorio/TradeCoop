import api from './api'
import type { LoginRequest, RegisterRequest, AuthResponse, BackendResponse } from '../types/'

export const authService = {
  async login(credentials: LoginRequest): Promise<AuthResponse> {
    const response = await api.post<BackendResponse<AuthResponse>>('/user/login', credentials)
    
    if (!response.data.success) {
      throw new Error(response.data.message || 'Login failed')
    }
    
    return response.data.data
  },

  async register(data: RegisterRequest): Promise<AuthResponse> {
    const response = await api.post<BackendResponse<AuthResponse>>('/user/register', data)
    
    if (!response.data.success) {
      throw new Error(response.data.message || 'Registration failed')
    }
    
    return response.data.data
  },

  logout() {
    localStorage.removeItem('token')
    localStorage.removeItem('user')
  }
}