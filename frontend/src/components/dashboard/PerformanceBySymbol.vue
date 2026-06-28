<template>
  <Card class="performance-symbol-card">
    <template #header>
      <div class="section-header">
        <h3>
          <i class="pi pi-chart-bar"></i>
          Performance by Symbol
        </h3>
      </div>
    </template>
    
    <template #content>
      <div class="symbol-content">
        <div v-if="loading" class="loading-state">
          <ProgressSpinner />
        </div>
        
        <div v-else-if="symbolPerformance.length === 0" class="empty-state">
          <i class="pi pi-chart-bar"></i>
          <p>No symbol data available</p>
        </div>
        
        <div v-else class="symbols-list">
          <!-- Table des symboles -->
          <div class="symbols-table">
            <div class="table-header">
              <div class="col-symbol">Symbol</div>
              <div class="col-signals">Signals</div>
              <div class="col-winrate">Win Rate</div>
              <div class="col-rr">Avg R:R</div>
              <div class="col-pl">P/L</div>
            </div>
            
            <div
              v-for="symbol in symbolPerformance"
              :key="symbol.symbol"
              class="table-row"
            >
              <div class="col-symbol">
                <Tag :value="symbol.symbol" severity="info" />
              </div>
              <div class="col-signals">
                {{ symbol.totalSignals }}
              </div>
              <div class="col-winrate">
                <div class="winrate-cell">
                  <span :class="getWinRateClass(symbol.winRate)">
                    {{ symbol.winRate }}%
                  </span>
                  <i
                    v-if="symbol.winRate >= 70"
                    class="pi pi-fire"
                    style="color: #f59e0b; margin-left: 0.5rem;"
                  ></i>
                  <i
                    v-else-if="symbol.winRate < 50"
                    class="pi pi-exclamation-triangle"
                    style="color: #ef4444; margin-left: 0.5rem;"
                  ></i>
                </div>
              </div>
              <div class="col-rr">
                1:{{ symbol.avgRiskReward }}
              </div>
              <div class="col-pl">
                <span :class="symbol.profitLoss >= 0 ? 'positive' : 'negative'">
                  {{ symbol.profitLoss >= 0 ? '+' : '' }}{{ symbol.profitLoss }}
                </span>
              </div>
            </div>
          </div>
          
          <!-- Barres visuelles -->
          <div class="visual-bars">
            <div
              v-for="symbol in symbolPerformance"
              :key="`bar-${symbol.symbol}`"
              class="bar-row"
            >
              <div class="bar-label">
                {{ symbol.symbol }}
              </div>
              <div class="bar-container">
                <div
                  class="bar-fill"
                  :style="{
                    width: `${symbol.winRate}%`,
                    backgroundColor: getBarColor(symbol.winRate)
                  }"
                >
                  <span class="bar-value">{{ symbol.winRate }}%</span>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </template>
  </Card>
</template>

<script setup lang="ts">
import Card from 'primevue/card'
import Tag from 'primevue/tag'
import ProgressSpinner from 'primevue/progressspinner'
import type { SymbolPerformance } from '../../services/analyticsService'

interface Props {
  symbolPerformance: SymbolPerformance[]
  loading?: boolean
}

const props = defineProps<Props>()

// Classes CSS pour le win rate
function getWinRateClass(winRate: number): string {
  if (winRate >= 70) return 'excellent'
  if (winRate >= 60) return 'good'
  if (winRate >= 50) return 'average'
  return 'poor'
}

// Couleur de la barre selon le win rate
function getBarColor(winRate: number): string {
  if (winRate >= 70) return '#10b981' // Green
  if (winRate >= 60) return '#3b82f6' // Blue
  if (winRate >= 50) return '#f59e0b' // Orange
  return '#ef4444' // Red
}
</script>

<style scoped>
.performance-symbol-card {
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

.symbol-content {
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

.symbols-list {
  display: flex;
  flex-direction: column;
  gap: 2rem;
}

/* Table */
.symbols-table {
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
}

.table-header,
.table-row {
  display: grid;
  grid-template-columns: 1.5fr 1fr 1.2fr 1fr 1fr;
  gap: 1rem;
  align-items: center;
  padding: 0.75rem 1rem;
}

.table-header {
  background: #0a0a0a;
  border-radius: 8px;
  font-size: 0.875rem;
  font-weight: 600;
  color: #9ca3af;
  text-transform: uppercase;
  letter-spacing: 0.05em;
}

.table-row {
  background: #0a0a0a;
  border: 1px solid #2a2a2a;
  border-radius: 8px;
  transition: all 0.2s ease;
}

.table-row:hover {
  border-color: #667eea;
  transform: translateX(4px);
}

.col-symbol {
  font-weight: 600;
}

.col-signals,
.col-winrate,
.col-rr,
.col-pl {
  text-align: center;
  font-family: 'Courier New', monospace;
  font-weight: 600;
}

.winrate-cell {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 0.5rem;
}

.excellent {
  color: #10b981;
  font-weight: 700;
}

.good {
  color: #3b82f6;
  font-weight: 700;
}

.average {
  color: #f59e0b;
  font-weight: 600;
}

.poor {
  color: #ef4444;
  font-weight: 600;
}

.positive {
  color: #10b981;
}

.negative {
  color: #ef4444;
}

/* Visual Bars */
.visual-bars {
  display: flex;
  flex-direction: column;
  gap: 1rem;
  padding-top: 1rem;
  border-top: 1px solid #2a2a2a;
}

.bar-row {
  display: flex;
  align-items: center;
  gap: 1rem;
}

.bar-label {
  min-width: 80px;
  font-weight: 600;
  color: #fff;
  font-size: 0.875rem;
}

.bar-container {
  flex: 1;
  height: 32px;
  background: #0a0a0a;
  border-radius: 6px;
  border: 1px solid #2a2a2a;
  overflow: hidden;
  position: relative;
}

.bar-fill {
  height: 100%;
  display: flex;
  align-items: center;
  justify-content: flex-end;
  padding-right: 0.75rem;
  transition: width 0.8s ease;
  position: relative;
}

.bar-value {
  color: #fff;
  font-size: 0.875rem;
  font-weight: 700;
  text-shadow: 0 1px 2px rgba(0, 0, 0, 0.5);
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
@media (max-width: 768px) {
  .table-header,
  .table-row {
    grid-template-columns: 1fr;
    gap: 0.5rem;
  }
  
  .table-header > div,
  .table-row > div {
    text-align: left !important;
  }
  
  .table-header > div::before,
  .table-row > div::before {
    content: attr(data-label);
    font-weight: 600;
    color: #9ca3af;
    margin-right: 0.5rem;
  }
  
  .bar-label {
    min-width: 60px;
    font-size: 0.75rem;
  }
}
</style>