import apiClient from './api'
import type { UserStats } from '../types'

export const userStatsService = {
  async getCurrentMonthStats(): Promise<UserStats> {
    const response = await apiClient.get('/userstats/current')
    return response.data.data
  },

  async getStatsHistory(): Promise<UserStats[]> {
    const response = await apiClient.get('/userstats/history')
    return response.data.data
  },

  async getOverallWinRate(): Promise<number> {
    const response = await apiClient.get('/userstats/overall')
    return response.data.data.winRate
  },

  async getUserStats(userId: string): Promise<UserStats> {
    const response = await apiClient.get(`/userstats/user/${userId}/current`)
    return response.data.data
  }
}