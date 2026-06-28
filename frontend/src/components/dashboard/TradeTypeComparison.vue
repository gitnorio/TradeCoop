<template>
  <Card class="trade-type-card">
    <template #header>
      <div class="section-header">
        <h3>
          <i class="pi pi-arrows-h"></i>
          BUY vs SELL Performance
        </h3>
      </div>
    </template>
    
    <template #content>
      <div class="comparison-content">
        <div v-if="loading" class="loading-state">
          <ProgressSpinner />
        </div>
        
        <div v-else-if="!stats" class="empty-state">
          <i class="pi pi-chart-bar"></i>
          <p>No data available</p>
        </div>
        
        <div v-else class="comparison-grid">
          <!-- BUY Card -->
          <div class="type-card buy">
            <div class="type-header">
              <i class="pi pi-arrow-up"></i>
              <h4>BUY Signals</h4>
            </div>
            
            <div class="type-stats">
              <div class="stat-row">
                <span class="stat-label">Total:</span>
                <span class="stat-value">{{ stats.buySignals }}</span>
              </div>
              
              <div class="stat-row highlight">
                <span class="stat-label">Win Rate:</span>
                <span class="stat-value win-rate">{{ formatWinRate(stats.buyWinRate) }}</span>
              </div>
              
              <div class="stat-row">
                <span class="stat-label">Wins:</span>
                <span class="stat-value positive">{{ buyWins }}</span>
              </div>
              
              <div class="stat-row">
                <span class="stat-label">Losses:</span>
                <span class="stat-value negative">{{ buyLosses }}</span>
              </div>
            </div>
            
            <!-- Win Rate Circle -->
            <div class="circle-progress">
              <svg width="120" height="120" viewBox="0 0 120 120">
                <circle
                  cx="60"
                  cy="60"
                  r="54"
                  fill="none"
                  stroke="#2a2a2a"
                  stroke-width="8"
                />
                <circle
                  cx="60"
                  cy="60"
                  r="54"
                  fill="none"
                  stroke="#10b981"
                  stroke-width="8"
                  :stroke-dasharray="circleCircumference"
                  :stroke-dashoffset="buyCircleOffset"
                  stroke-linecap="round"
                  transform="rotate(-90 60 60)"
                  class="progress-circle"
                />
              </svg>
              <div class="circle-text">
                <span class="circle-percent">{{ formatWinRate(stats.buyWinRate) }}</span>
              </div>
            </div>
          </div>
          
          <!-- VS Separator -->
          <div class="vs-separator">
            <div class="vs-circle">VS</div>
            <div class="comparison-bar">
              <div
                class="bar-buy"
                :style="{ width: `${buyPercentage}%` }"
              ></div>
              <div
                class="bar-sell"
                :style="{ width: `${sellPercentage}%` }"
              ></div>
            </div>
            <div class="comparison-label">
              {{ winner }} performing better
            </div>
          </div>
          
          <!-- SELL Card -->
          <div class="type-card sell">
            <div class="type-header">
              <i class="pi pi-arrow-down"></i>
              <h4>SELL Signals</h4>
            </div>
            
            <div class="type-stats">
              <div class="stat-row">
                <span class="stat-label">Total:</span>
                <span class="stat-value">{{ stats.sellSignals }}</span>
              </div>
              
              <div class="stat-row highlight">
                <span class="stat-label">Win Rate:</span>
                <span class="stat-value win-rate">{{ formatWinRate(stats.sellWinRate) }}</span>
              </div>
              
              <div class="stat-row">
                <span class="stat-label">Wins:</span>
                <span class="stat-value positive">{{ sellWins }}</span>
              </div>
              
              <div class="stat-row">
                <span class="stat-label">Losses:</span>
                <span class="stat-value negative">{{ sellLosses }}</span>
              </div>
            </div>
            
            <!-- Win Rate Circle -->
            <div class="circle-progress">
              <svg width="120" height="120" viewBox="0 0 120 120">
                <circle
                  cx="60"
                  cy="60"
                  r="54"
                  fill="none"
                  stroke="#2a2a2a"
                  stroke-width="8"
                />
                <circle
                  cx="60"
                  cy="60"
                  r="54"
                  fill="none"
                  stroke="#ef4444"
                  stroke-width="8"
                  :stroke-dasharray="circleCircumference"
                  :stroke-dashoffset="sellCircleOffset"
                  stroke-linecap="round"
                  transform="rotate(-90 60 60)"
                  class="progress-circle"
                />
              </svg>
              <div class="circle-text">
                <span class="circle-percent">{{ formatWinRate(stats.sellWinRate) }}</span>
              </div>
            </div>
          </div>
        </div>
      </div>
    </template>
  </Card>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import Card from 'primevue/card'
import ProgressSpinner from 'primevue/progressspinner'
import type { UserStats } from '../../types'

interface Props {
  stats: UserStats | null
  loading?: boolean
}

const props = defineProps<Props>()

// Calculs
const buyWins = computed(() => {
  if (!props.stats) return 0
  const buyTotal = props.stats.buySignals
  const buyWinRate = props.stats.buyWinRate
  return Math.round((buyTotal * buyWinRate) / 100)
})

const buyLosses = computed(() => {
  if (!props.stats) return 0
  return props.stats.buySignals - buyWins.value
})

const sellWins = computed(() => {
  if (!props.stats) return 0
  const sellTotal = props.stats.sellSignals
  const sellWinRate = props.stats.sellWinRate
  return Math.round((sellTotal * sellWinRate) / 100)
})

const sellLosses = computed(() => {
  if (!props.stats) return 0
  return props.stats.sellSignals - sellWins.value
})

// Comparaison
const buyPercentage = computed(() => {
  if (!props.stats) return 50
  const total = props.stats.buyWinRate + props.stats.sellWinRate
  if (total === 0) return 50
  return (props.stats.buyWinRate / total) * 100
})

const sellPercentage = computed(() => {
  return 100 - buyPercentage.value
})

const winner = computed(() => {
  if (!props.stats) return 'No data'
  if (props.stats.buyWinRate > props.stats.sellWinRate) return 'BUY'
  if (props.stats.sellWinRate > props.stats.buyWinRate) return 'SELL'
  return 'Equal'
})

// Circle progress
const circleCircumference = 2 * Math.PI * 54

const buyCircleOffset = computed(() => {
  if (!props.stats) return circleCircumference
  const progress = props.stats.buyWinRate / 100
  return circleCircumference * (1 - progress)
})

const sellCircleOffset = computed(() => {
  if (!props.stats) return circleCircumference
  const progress = props.stats.sellWinRate / 100
  return circleCircumference * (1 - progress)
})

// Format
function formatWinRate(rate: number): string {
  return `${rate.toFixed(1)}%`
}
</script>

<style scoped>
.trade-type-card {
  background: #1a1a1a;
  border: 1px solid #2a2a2a;
}

.section-header {
  padding: 1.5rem;
  border-bottom: 1px solid #2a2a2a;
}

.section-header h3 {
  font-size: 1.25rem;
  font-weight: 700;
  color: #fff;
  display: flex;
  align-items: center;
  gap: 0.75rem;
  margin: 0;
}

.section-header h3 i {
  color: #667eea;
}

.comparison-content {
  padding: 1.5rem;
}

.loading-state,
.empty-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 3rem;
  color: #9ca3af;
}

.empty-state i {
  font-size: 3rem;
  margin-bottom: 1rem;
  color: #6b7280;
}

.comparison-grid {
  display: grid;
  grid-template-columns: 1fr auto 1fr;
  gap: 2rem;
  align-items: start;
}

.type-card {
  background: #0a0a0a;
  border: 2px solid #2a2a2a;
  border-radius: 12px;
  padding: 1.5rem;
  display: flex;
  flex-direction: column;
  gap: 1.5rem;
}

.type-card.buy {
  border-color: rgba(16, 185, 129, 0.3);
}

.type-card.sell {
  border-color: rgba(239, 68, 68, 0.3);
}

.type-header {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  padding-bottom: 1rem;
  border-bottom: 1px solid #2a2a2a;
}

.type-header i {
  font-size: 1.5rem;
}

.type-card.buy .type-header i {
  color: #10b981;
}

.type-card.sell .type-header i {
  color: #ef4444;
}

.type-header h4 {
  font-size: 1.125rem;
  font-weight: 700;
  color: #fff;
  margin: 0;
}

.type-stats {
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
}

.stat-row {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 0.5rem 0;
}

.stat-row.highlight {
  background: rgba(102, 126, 234, 0.1);
  padding: 0.75rem;
  border-radius: 6px;
  margin: 0.5rem 0;
}

.stat-label {
  color: #9ca3af;
  font-size: 0.875rem;
  font-weight: 500;
}

.stat-value {
  color: #fff;
  font-size: 1.125rem;
  font-weight: 700;
  font-family: 'Courier New', monospace;
}

.stat-value.win-rate {
  color: #667eea;
  font-size: 1.5rem;
}

.stat-value.positive {
  color: #10b981;
}

.stat-value.negative {
  color: #ef4444;
}

.circle-progress {
  position: relative;
  display: flex;
  align-items: center;
  justify-content: center;
  margin: 1rem auto 0;
}

.progress-circle {
  transition: stroke-dashoffset 1s ease;
}

.circle-text {
  position: absolute;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
}

.circle-percent {
  font-size: 1.5rem;
  font-weight: 700;
  color: #fff;
}

/* VS Separator */
.vs-separator {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 1rem;
  padding: 2rem 0;
}

.vs-circle {
  width: 60px;
  height: 60px;
  border-radius: 50%;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 1.25rem;
  font-weight: 700;
  color: #fff;
  box-shadow: 0 4px 12px rgba(102, 126, 234, 0.4);
}

.comparison-bar {
  width: 100px;
  height: 200px;
  background: #0a0a0a;
  border: 2px solid #2a2a2a;
  border-radius: 8px;
  display: flex;
  flex-direction: column;
  overflow: hidden;
}

.bar-buy,
.bar-sell {
  transition: height 0.8s ease;
}

.bar-buy {
  background: linear-gradient(180deg, #10b981 0%, #059669 100%);
}

.bar-sell {
  background: linear-gradient(180deg, #ef4444 0%, #dc2626 100%);
}

.comparison-label {
  text-align: center;
  font-size: 0.875rem;
  font-weight: 600;
  color: #9ca3af;
}

:deep(.p-card-header) {
  padding: 0;
}

:deep(.p-card-body) {
  padding: 0;
}

:deep(.p-card-content) {
  padding: 0;
}

/* Responsive */
@media (max-width: 968px) {
  .comparison-grid {
    grid-template-columns: 1fr;
    gap: 1.5rem;
  }
  
  .vs-separator {
    flex-direction: row;
    padding: 1rem 0;
  }
  
  .comparison-bar {
    width: 200px;
    height: 60px;
    flex-direction: row;
  }
}
</style>