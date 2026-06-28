import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { signalService } from '../services/signalService'
import type { Signal, CreateSignalDto, Symbol as SymbolType, SignalStatus } from '../types/'

export const useSignalsStore = defineStore('signals', () => {
  // ============ STATE ============
  const signals = ref<Signal[]>([])
  const mySignals = ref<Signal[]>([])
  const loading = ref(false)
  const error = ref<string | null>(null)

  // ============ GETTERS ============
  const allSignals = computed(() => signals.value)
  
  const activeSignals = computed(() => 
    signals.value.filter(s => s.status === 'ACTIVE' || s.status === 'PENDING')
  )

  const closedSignals = computed(() => 
    signals.value.filter(s => s.status === 'TP_HIT' || s.status === 'SL_HIT')
  )

  const winningSignals = computed(() =>
    signals.value.filter(s => s.status === 'TP_HIT')
  )

  const losingSignals = computed(() =>
    signals.value.filter(s => s.status === 'SL_HIT')
  )

  const signalsBySymbol = computed(() => (symbol: SymbolType) => 
    signals.value.filter(s => s.symbol === symbol)
  )

  const signalsByStatus = computed(() => (status: SignalStatus) =>
    signals.value.filter(s => s.status === status)
  )

  // ============ ACTIONS ============
  
  // Récupérer tous les signaux
  async function fetchAllSignals() {
    loading.value = true
    error.value = null
    
    try {
      signals.value = await signalService.getAll()
      console.log(`✅ ${signals.value.length} signaux chargés`)
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Erreur de chargement'
      console.error('❌ Erreur fetchAllSignals:', error.value)
      throw err
    } finally {
      loading.value = false
    }
  }

  // Récupérer MES signaux
  async function fetchMySignals() {
    loading.value = true
    error.value = null
    
    try {
      mySignals.value = await signalService.getMine()
      console.log(`✅ ${mySignals.value.length} de mes signaux chargés`)
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Erreur de chargement'
      console.error('❌ Erreur fetchMySignals:', error.value)
      throw err
    } finally {
      loading.value = false
    }
  }

  // Récupérer signaux par symbole
  async function fetchSignalsBySymbol(symbol: SymbolType) {
    loading.value = true
    error.value = null
    
    try {
      const result = await signalService.getBySymbol(symbol)
      
      // Remplacer les signaux de ce symbole dans la liste
      signals.value = [
        ...signals.value.filter(s => s.symbol !== symbol),
        ...result
      ]
      
      console.log(`✅ ${result.length} signaux ${symbol} chargés`)
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Erreur de chargement'
      console.error('❌ Erreur fetchSignalsBySymbol:', error.value)
      throw err
    } finally {
      loading.value = false
    }
  }

  // Récupérer signaux actifs par symbole
  async function fetchActiveSignalsBySymbol(symbol: SymbolType) {
    loading.value = true
    error.value = null
    
    try {
      const result = await signalService.getActiveBySymbol(symbol)
      console.log(`✅ ${result.length} signaux actifs ${symbol} chargés`)
      return result
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Erreur de chargement'
      console.error('❌ Erreur fetchActiveSignalsBySymbol:', error.value)
      throw err
    } finally {
      loading.value = false
    }
  }

  // Récupérer signaux pending par symbole
  async function fetchPendingSignalsBySymbol(symbol: SymbolType) {
    loading.value = true
    error.value = null
    
    try {
      const result = await signalService.getPendingBySymbol(symbol)
      console.log(`✅ ${result.length} signaux pending ${symbol} chargés`)
      return result
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Erreur de chargement'
      console.error('❌ Erreur fetchPendingSignalsBySymbol:', error.value)
      throw err
    } finally {
      loading.value = false
    }
  }

  // Créer un signal
  async function createSignal(data: CreateSignalDto) {
    loading.value = true
    error.value = null
    
    try {
      const newSignal = await signalService.create(data)
      
      // Ajouter au début des listes
      signals.value.unshift(newSignal)
      mySignals.value.unshift(newSignal)
      
      console.log('✅ Signal créé:', newSignal.id)
      return newSignal
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Erreur de création'
      console.error('❌ Erreur createSignal:', error.value)
      throw err
    } finally {
      loading.value = false
    }
  }

  // Supprimer un signal
  async function deleteSignal(id: string) {
    loading.value = true
    error.value = null
    
    try {
      await signalService.delete(id)
      
      // Retirer des listes
      signals.value = signals.value.filter(s => s.id !== id)
      mySignals.value = mySignals.value.filter(s => s.id !== id)
      
      console.log('✅ Signal supprimé:', id)
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Erreur de suppression'
      console.error('❌ Erreur deleteSignal:', error.value)
      throw err
    } finally {
      loading.value = false
    }
  }

  // Rafraîchir un signal spécifique
  async function refreshSignal(id: string) {
    try {
      const updatedSignal = await signalService.getById(id)
      
      // Mettre à jour dans la liste
      const index = signals.value.findIndex(s => s.id === id)
      if (index !== -1) {
        signals.value[index] = updatedSignal
      }
      
      // Mettre à jour dans mes signaux
      const myIndex = mySignals.value.findIndex(s => s.id === id)
      if (myIndex !== -1) {
        mySignals.value[myIndex] = updatedSignal
      }
      
      console.log('✅ Signal rafraîchi:', id)
      return updatedSignal
    } catch (err: any) {
      console.error('❌ Erreur refreshSignal:', err)
      throw err
    }
  }

  // Nettoyer le store
  function clearSignals() {
    signals.value = []
    mySignals.value = []
    error.value = null
  }

  return {
    // State
    signals,
    mySignals,
    loading,
    error,
    
    // Getters
    allSignals,
    activeSignals,
    closedSignals,
    winningSignals,
    losingSignals,
    signalsBySymbol,
    signalsByStatus,
    
    // Actions
    fetchAllSignals,
    fetchMySignals,
    fetchSignalsBySymbol,
    fetchActiveSignalsBySymbol,
    fetchPendingSignalsBySymbol,
    createSignal,
    deleteSignal,
    refreshSignal,
    clearSignals
  }
})