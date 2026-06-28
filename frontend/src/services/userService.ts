import api from './api'
import type { UserProfile, BackendResponse } from '../types/'

export const userService = {
  // Récupérer mon profil
  async getMyProfile(): Promise<UserProfile> {
    const response = await api.get<BackendResponse<UserProfile>>('/user/profile')
    return response.data.data
  },

  // Récupérer le profil public d'un utilisateur
  async getUserProfile(userId: string): Promise<UserProfile> {
    const response = await api.get<BackendResponse<UserProfile>>(`/user/profile/${userId}`)
    return response.data.data
  }
}