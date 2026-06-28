import { defineStore } from 'pinia'
import { ref } from 'vue'
import { userStatsService } from '../services/userStatsService'
import { analyticsService } from '../services/analyticsService'
import type { UserStats } from '../types'
import type { SymbolPerformance, TimeSlotPerformance } from '../services/analyticsService'

export const useUserStatsStore = defineStore('userStats', () => {
  const currentMonthStats = ref<UserStats | null>(null)
  const statsHistory = ref<UserStats[]>([])
  const overallWinRate = ref<number>(0)
  const symbolPerformance = ref<SymbolPerformance[]>([])
  const timeAnalysis = ref<TimeSlotPerformance[]>([])
  const loading = ref(false)
  const error = ref<string | null>(null)

  async function fetchCurrentMonthStats() {
    loading.value = true
    error.value = null
    try {
      currentMonthStats.value = await userStatsService.getCurrentMonthStats()
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to fetch stats'
      console.error('Error fetching current month stats:', err)
    } finally {
      loading.value = false
    }
  }

  async function fetchStatsHistory() {
    loading.value = true
    error.value = null
    try {
      statsHistory.value = await userStatsService.getStatsHistory()
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to fetch history'
      console.error('Error fetching stats history:', err)
    } finally {
      loading.value = false
    }
  }

  async function fetchOverallWinRate() {
    try {
      overallWinRate.value = await userStatsService.getOverallWinRate()
    } catch (err: any) {
      console.error('Error fetching overall winrate:', err)
    }
  }
  
  // 🆕 Nouvelles méthodes analytics
  async function fetchSymbolPerformance(userId: string) {
    try {
      symbolPerformance.value = await analyticsService.getSymbolPerformance(userId)
    } catch (err: any) {
      console.error('Error fetching symbol performance:', err)
    }
  }
  
  async function fetchTimeAnalysis(userId: string) {
    try {
      timeAnalysis.value = await analyticsService.getTimeAnalysis(userId)
    } catch (err: any) {
      console.error('Error fetching time analysis:', err)
    }
  }

  return {
    currentMonthStats,
    statsHistory,
    overallWinRate,
    symbolPerformance,
    timeAnalysis,
    loading,
    error,
    fetchCurrentMonthStats,
    fetchStatsHistory,
    fetchOverallWinRate,
    fetchSymbolPerformance,
    fetchTimeAnalysis
  }
})