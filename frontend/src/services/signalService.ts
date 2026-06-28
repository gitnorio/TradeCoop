import api from './api'
import type { Signal, CreateSignalDto, UpdateSignalDto, BackendResponse } from '../types/'
import { Symbol } from '../types/'

export const signalService = {
  // Récupérer tous les signaux
  // GET /api/signal
  async getAll(): Promise<Signal[]> {
    const response = await api.get<BackendResponse<Signal[]>>('/signal')
    return response.data.data
  },

  // Récupérer un signal par ID
  // GET /api/signal/{signalId}
  async getById(id: string): Promise<Signal> {
    const response = await api.get<BackendResponse<Signal>>(`/signal/${id}`)
    return response.data.data
  },

  // Récupérer les signaux par symbole
  // GET /api/signal/symbol/{symbol}
  async getBySymbol(symbol: typeof Symbol[keyof typeof Symbol]): Promise<Signal[]> {
    const response = await api.get<BackendResponse<Signal[]>>(`/signal/symbol/${symbol}`)
    return response.data.data
  },

  // Récupérer les signaux PENDING par symbole
  // GET /api/signal/symbol/{symbol}/pending
  async getPendingBySymbol(symbol: typeof Symbol[keyof typeof Symbol]): Promise<Signal[]> {
    const response = await api.get<BackendResponse<Signal[]>>(`/signal/symbol/${symbol}/pending`)
    return response.data.data
  },

  // Récupérer les signaux ACTIVE par symbole
  // GET /api/signal/symbol/{symbol}/active
  async getActiveBySymbol(symbol: typeof Symbol[keyof typeof Symbol]): Promise<Signal[]> {
    const response = await api.get<BackendResponse<Signal[]>>(`/signal/symbol/${symbol}/active`)
    return response.data.data
  },

  // Récupérer les signaux d'un utilisateur
  // GET /api/signal/user/{userId}
  async getByUserId(userId: string): Promise<Signal[]> {
    const response = await api.get<BackendResponse<Signal[]>>(`/signal/user/${userId}`)
    return response.data.data
  },

  // Récupérer MES signaux (utilisateur connecté)
  async getMine(): Promise<Signal[]> {
    // On suppose que le backend a un endpoint pour "mes signaux"
    // Si non, utilise getByUserId avec ton propre userId du store auth
    const response = await api.get<BackendResponse<Signal[]>>('/signal/user/me')
    return response.data.data
  },

  // Créer un signal
  // POST /api/signal
  async create(data: CreateSignalDto): Promise<Signal> {
    const response = await api.post<BackendResponse<Signal>>('/signal', data)
    return response.data.data
  },

  // Mettre à jour un signal (si endpoint existe)
  // PUT /api/signal/{id}
  async update(id: string, data: UpdateSignalDto): Promise<Signal> {
    const response = await api.put<BackendResponse<Signal>>(`/signal/${id}`, data)
    return response.data.data
  },

  // Supprimer un signal (si endpoint existe)
  // DELETE /api/signal/{id}
  async delete(id: string): Promise<void> {
    await api.delete(`/signal/${id}`)
  }
}