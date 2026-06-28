import apiClient from './api'
import type { Signal } from '../types'

export interface SymbolPerformance {
  symbol: string
  totalSignals: number
  winRate: number
  avgRiskReward: number
  profitLoss: number
}

export interface TimeSlotPerformance {
  timeSlot: string
  signals: number
  winRate: number
  bestDay: string
}

export const analyticsService = {
  // Performance par symbole
  async getSymbolPerformance(userId: string): Promise<SymbolPerformance[]> {
    const response = await apiClient.get(`/signal/user/${userId}`)
    const signals: Signal[] = response.data.data || []
    
    // Filtrer les signaux valides
    const validSignals = signals.filter(s => s && s.symbol)
    
// Grouper par symbole
const symbolGroups = validSignals.reduce<Record<string, Signal[]>>((acc, signal) => {
  const symbolKey = signal.symbol
  const existing = acc[symbolKey] || []
  acc[symbolKey] = [...existing, signal]
  return acc
}, {})
    
    // Calculer les stats par symbole
    return Object.entries(symbolGroups).map(([symbol, sigs]) => {
      const closed = sigs.filter(s => s.status === 'TP_HIT' || s.status === 'SL_HIT')
      const wins = closed.filter(s => s.status === 'TP_HIT').length
      const winRate = closed.length > 0 ? (wins / closed.length) * 100 : 0
      
      // Calcul R:R moyen
      const rrRatios = closed.map(s => {
        const entry = parseFloat(s.entryPrice)
        const tp = parseFloat(s.takeProfit)
        const sl = parseFloat(s.stopLoss)
        const risk = Math.abs(entry - sl)
        const reward = Math.abs(tp - entry)
        return risk > 0 ? reward / risk : 0
      })
      const avgRR = rrRatios.length > 0 
        ? rrRatios.reduce((a, b) => a + b, 0) / rrRatios.length 
        : 0
      
      // P/L total
      const pl = closed.reduce((sum, s) => sum + (s.profitLossPoints || 0), 0)
      
      return {
        symbol,
        totalSignals: sigs.length,
        winRate: Math.round(winRate * 10) / 10,
        avgRiskReward: Math.round(avgRR * 100) / 100,
        profitLoss: Math.round(pl * 100) / 100
      }
    }).sort((a, b) => b.winRate - a.winRate)
  },
  
  // Analyse temporelle
  async getTimeAnalysis(userId: string): Promise<TimeSlotPerformance[]> {
    const response = await apiClient.get(`/signal/user/${userId}`)
    const signals: Signal[] = response.data.data || []
    
    const closedSignals = signals.filter(s => s && s.closedAt)
    
    // Grouper par tranche horaire
    const timeSlots = [
      '00:00-04:00',
      '04:00-08:00',
      '08:00-12:00',
      '12:00-16:00',
      '16:00-20:00',
      '20:00-00:00'
    ]
    
    return timeSlots.map(slot => {
      const startTime = slot.split('-')[0]
      if (!startTime) {
        return {
          timeSlot: slot,
          signals: 0,
          winRate: 0,
          bestDay: 'N/A'
        }
      }
      
      const hour = parseInt(startTime.split(':')[0] || '0')
      
      const slotSignals = closedSignals.filter(s => {
        if (!s.closedAt) return false
        const signalHour = new Date(s.closedAt).getUTCHours()
        return signalHour >= hour && signalHour < hour + 4
      })
      
      const wins = slotSignals.filter(s => s.status === 'TP_HIT').length
      const winRate = slotSignals.length > 0 
        ? (wins / slotSignals.length) * 100 
        : 0
      
      // Trouver le meilleur jour
      const dayGroups = slotSignals.reduce<Record<string, number>>((acc, s) => {
        if (s && s.closedAt) {
          const day = new Date(s.closedAt).toLocaleDateString('en-US', { weekday: 'short' })
          acc[day] = (acc[day] || 0) + 1
        }
        return acc
      }, {})
      
      const bestDayEntry = Object.entries(dayGroups).sort((a, b) => b[1] - a[1])[0]
      const bestDay = bestDayEntry ? bestDayEntry[0] : 'N/A'
      
      return {
        timeSlot: slot,
        signals: slotSignals.length,
        winRate: Math.round(winRate * 10) / 10,
        bestDay
      }
    })
  },
  
  // Activité récente (7 derniers jours)
  async getRecentActivity(userId: string): Promise<Signal[]> {
    const response = await apiClient.get(`/signal/user/${userId}`)
    const signals: Signal[] = response.data.data || []
    
    const sevenDaysAgo = new Date()
    sevenDaysAgo.setDate(sevenDaysAgo.getDate() - 7)
    
    return signals
      .filter(s => s && s.closedAt && new Date(s.closedAt) >= sevenDaysAgo)
      .sort((a, b) => {
        const dateA = a.closedAt ? new Date(a.closedAt).getTime() : 0
        const dateB = b.closedAt ? new Date(b.closedAt).getTime() : 0
        return dateB - dateA
      })
      .slice(0, 10)
  }
}