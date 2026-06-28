import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { authService } from '../services/authService'
import type { LoginRequest, RegisterRequest, UserProfile } from '../types/'

export const useAuthStore = defineStore('auth', () => {
  // ============ STATE ============
  const user = ref<UserProfile | null>(null)
  const token = ref<string | null>(null)
  const loading = ref(false)
  const error = ref<string | null>(null)

  // ============ GETTERS ============
  const isAuthenticated = computed(() => !!token.value)
  const currentUser = computed(() => user.value)
  const username = computed(() => user.value?.username || 'Invité')

  // ============ ACTIONS ============
  async function login(credentials: LoginRequest) {
    loading.value = true
    error.value = null
    
    try {
      const response = await authService.login(credentials)
      
      // Sauvegarder dans le state
      token.value = response.token
      user.value = response.user
      
      // Persister dans localStorage
      localStorage.setItem('token', response.token)
      localStorage.setItem('user', JSON.stringify(response.user))
      
      console.log('✅ Login réussi:', user.value?.username ?? 'Utilisateur')
      return response
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Erreur de connexion'
      console.error('❌ Erreur login:', error.value)
      throw err
    } finally {
      loading.value = false
    }
  }

  async function register(data: RegisterRequest) {
    loading.value = true
    error.value = null
    
    try {
      const response = await authService.register(data)
      
      // Sauvegarder dans le state
      token.value = response.token
      user.value = response.user
      
      // Persister dans localStorage
      localStorage.setItem('token', response.token)
      localStorage.setItem('user', JSON.stringify(response.user))
      
      console.log('✅ Inscription réussie:', user.value?.username ?? 'Utilisateur')
      return response
    } catch (err: any) {
      error.value = err.response?.data?.message || "Erreur d'inscription"
      console.error('❌ Erreur register:', error.value)
      throw err
    } finally {
      loading.value = false
    }
  }

  function logout() {
    // Nettoyer le state
    user.value = null
    token.value = null
    error.value = null
    
    // Nettoyer localStorage
    localStorage.removeItem('token')
    localStorage.removeItem('user')
    
    console.log('👋 Déconnexion')
  }

  function initializeAuth() {
    // Charger depuis localStorage au démarrage de l'app
    const savedToken = localStorage.getItem('token')
    const savedUser = localStorage.getItem('user')
    
    if (savedToken && savedUser) {
      try {
        token.value = savedToken
        user.value = JSON.parse(savedUser)
        console.log('🔄 Session restaurée:', user.value?.username ?? 'Utilisateur')
      } catch (err) {
        console.error('❌ Erreur restauration session:', err)
        // Si erreur de parsing, nettoyer
        logout()
      }
    }
  }

  return {
    // State
    user,
    token,
    loading,
    error,
    
    // Getters
    isAuthenticated,
    currentUser,
    username,
    
    // Actions
    login,
    register,
    logout,
    initializeAuth
  }
})