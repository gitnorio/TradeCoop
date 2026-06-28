// ============================================
// ENUMS (remplacés par const objects)
// ============================================

export const Symbol = {
  EURUSD: 'EURUSD',
  BTCUSD: 'BTCUSD'
} as const

export type Symbol = typeof Symbol[keyof typeof Symbol]

export const SignalType = {
  BUY: 'BUY',
  SELL: 'SELL'
} as const

export type SignalType = typeof SignalType[keyof typeof SignalType]

export const SignalStatus = {
  PENDING: 'PENDING',
  ACTIVE: 'ACTIVE',
  TP_HIT: 'TP_HIT',
  SL_HIT: 'SL_HIT'
} as const

export type SignalStatus = typeof SignalStatus[keyof typeof SignalStatus]

// ============================================
// USER TYPES
// ============================================

export interface User {
  id: string
  username: string
  email: string
  joinedDate: string
  isActive: boolean
}

export interface UserStats {
  id: string
  userId: string
  year: number
  month: number
  
  // Stats de base
  totalSignals: number
  closedSignals: number
  winningSignals: number
  losingSignals: number
  winRate: number
  
  // Stats avancées
  buySignals: number
  sellSignals: number
  buyWinRate: number
  sellWinRate: number
  
  currentStreak: number
  bestWinStreak: number
  worstLossStreak: number
  
  totalProfitLoss: number
  averageRiskReward: number
  largestWin: number
  largestLoss: number
  
  averageHoldTimeMinutes: number
}


export interface UserProfile {
  id: string
  username: string
  email: string
  joinedDate: string
  isActive: boolean
  totalSignals: number
  winRate: number
}

export interface PublicProfile {
  id: string
  username: string
  joinedDate: string
  totalSignals: number
  winRate: number
}



// ============================================
// SIGNAL TYPES
// ============================================

export interface Signal {
  id: string
  userId: string
  username?: string
  symbol: string
  type: 'BUY' | 'SELL'
  entryPrice: string
  takeProfit: string
  stopLoss: string
  
  activationPrice?: string
  closePrice?: string
  profitLossPoints?: number
  holdTimeMinutes?: number
  
  status: 'PENDING' | 'ACTIVE' | 'TP_HIT' | 'SL_HIT'
  createdAt: string
  activatedAt?: string
  closedAt?: string
  isSuccessful?: boolean
}

export interface CreateSignalDto {
  symbol: Symbol
  type: SignalType
  entryPrice: string
  takeProfit: string
  stopLoss: string
}

export interface UpdateSignalDto {
  entryPrice?: string
  takeProfit?: string
  stopLoss?: string
}

// ============================================
// AUTH TYPES
// ============================================

export interface LoginRequest {
  email: string
  password: string
}

export interface RegisterRequest {
  username: string
  email: string
  password: string
}

export interface AuthResponse {
  token: string
  user: UserProfile
}

// ============================================
// BACKEND RESPONSE WRAPPER
// ============================================

export interface BackendResponse<T> {
  success: boolean
  message: string
  data: T
  errors?: string[]
}

// ============================================
// API RESPONSE TYPES (legacy - peut être supprimé)
// ============================================

export interface ApiResponse<T> {
  success: boolean
  data: T
  message?: string
}

export interface PaginatedResponse<T> {
  data: T[]
  total: number
  page: number
  pageSize: number
}

export interface ErrorResponse {
  message: string
  errors?: Record<string, string[]>
}

// ============================================
// FILTER/QUERY TYPES
// ============================================

export interface SignalFilters {
  symbol?: Symbol
  status?: SignalStatus
  userId?: string
}

export interface PaginationParams {
  page?: number
  pageSize?: number
}

// ============================================
// COMPONENT PROP TYPES
// ============================================

export interface SignalCardProps {
  signal: Signal
  showActions?: boolean
}

export interface UserStatsProps {
  stats: UserStats
  compact?: boolean
}

// ============================================
// FORM TYPES
// ============================================

export interface SignalFormData {
  symbol: Symbol
  type: SignalType
  entryPrice: string
  takeProfit: string
  stopLoss: string
}

export interface LoginFormData {
  email: string
  password: string
}

export interface RegisterFormData {
  username: string
  email: string
  password: string
  confirmPassword: string
}