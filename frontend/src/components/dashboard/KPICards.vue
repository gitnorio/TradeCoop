<template>
  <div class="kpi-cards">
    <!-- Total Signals -->
    <Card class="kpi-card">
      <template #content>
        <div class="kpi-content">
          <div class="kpi-icon-wrapper primary">
            <i class="pi pi-chart-line"></i>
          </div>
          <div class="kpi-info">
            <p class="kpi-label">Total Signals</p>
            <p class="kpi-value">{{ stats?.totalSignals ?? 0 }}</p>
            <div class="kpi-trend" v-if="trend !== 0">
              <i :class="trend > 0 ? 'pi pi-arrow-up' : 'pi pi-arrow-down'"></i>
              <span :class="trend > 0 ? 'positive' : 'negative'">
                {{ Math.abs(trend) }} this month
              </span>
            </div>
            <p class="kpi-subtitle" v-else>This month</p>
          </div>
        </div>
      </template>
    </Card>

    <!-- Win Rate -->
    <Card class="kpi-card success">
      <template #content>
        <div class="kpi-content">
          <div class="kpi-icon-wrapper success">
            <i class="pi pi-percentage"></i>
          </div>
          <div class="kpi-info">
            <p class="kpi-label">Win Rate</p>
            <p class="kpi-value success">{{ formatWinRate }}</p>
            <p class="kpi-subtitle">
              {{ stats?.winningSignals ?? 0 }}W / {{ stats?.losingSignals ?? 0 }}L
            </p>
          </div>
        </div>
      </template>
    </Card>

    <!-- Average Risk/Reward -->
    <Card class="kpi-card info">
      <template #content>
        <div class="kpi-content">
          <div class="kpi-icon-wrapper info">
            <i class="pi pi-chart-bar"></i>
          </div>
          <div class="kpi-info">
            <p class="kpi-label">Avg Risk/Reward</p>
            <p class="kpi-value info">1:{{ formatRiskReward }}</p>
            <p class="kpi-subtitle">Average</p>
          </div>
        </div>
      </template>
    </Card>

    <!-- Best Streak -->
    <Card class="kpi-card warning">
      <template #content>
        <div class="kpi-content">
          <div class="kpi-icon-wrapper warning">
            <i class="pi pi-bolt"></i>
          </div>
          <div class="kpi-info">
            <p class="kpi-label">Best Streak</p>
            <p class="kpi-value warning">{{ stats?.bestWinStreak ?? 0 }}W</p>
            <p class="kpi-subtitle" v-if="stats?.currentStreak">
              Current: 
              <span :class="currentStreakClass">
                {{ Math.abs(stats.currentStreak) }}{{ stats.currentStreak > 0 ? 'W' : 'L' }}
              </span>
            </p>
            <p class="kpi-subtitle" v-else>All time</p>
          </div>
        </div>
      </template>
    </Card>

    <!-- Total P/L -->
    <Card class="kpi-card">
      <template #content>
        <div class="kpi-content">
          <div class="kpi-icon-wrapper" :class="plClass">
            <i class="pi pi-dollar"></i>
          </div>
          <div class="kpi-info">
            <p class="kpi-label">Total P/L</p>
            <p class="kpi-value" :class="plClass">
              {{ formatProfitLoss }}
            </p>
            <p class="kpi-subtitle">Points this month</p>
          </div>
        </div>
      </template>
    </Card>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import Card from 'primevue/card'
import type { UserStats } from '../../types'

interface Props {
  stats: UserStats | null
  previousMonthStats?: UserStats | null
}

const props = defineProps<Props>()

// Calcul du trend (différence avec le mois dernier)
const trend = computed(() => {
  if (!props.stats || !props.previousMonthStats) return 0
  return props.stats.totalSignals - props.previousMonthStats.totalSignals
})

// Format Win Rate
const formatWinRate = computed(() => {
  const wr = props.stats?.winRate
  if (wr === undefined || wr === null) return '0.0%'
  return `${wr.toFixed(1)}%`
})

// Format Risk/Reward
const formatRiskReward = computed(() => {
  const rr = props.stats?.averageRiskReward
  if (rr === undefined || rr === null) return '0.00'
  return rr.toFixed(2)
})

// Classe CSS pour le current streak
const currentStreakClass = computed(() => {
  if (!props.stats?.currentStreak) return ''
  return props.stats.currentStreak > 0 ? 'streak-positive' : 'streak-negative'
})

// Classe CSS pour le P/L
const plClass = computed(() => {
  const pl = props.stats?.totalProfitLoss
  if (pl === undefined || pl === null) return ''
  return pl >= 0 ? 'success' : 'danger'
})

// Format P/L
const formatProfitLoss = computed(() => {
  const pl = props.stats?.totalProfitLoss
  if (pl === undefined || pl === null) return '0.00'
  const value = pl.toFixed(2)
  return pl >= 0 ? `+${value}` : value
})
</script>

<style scoped>
.kpi-cards {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(240px, 1fr));
  gap: 1.5rem;
  margin-bottom: 2rem;
}

.kpi-card {
  background: #1a1a1a;
  border: 1px solid #2a2a2a;
  transition: all 0.3s ease;
}

.kpi-card:hover {
  border-color: #667eea;
  transform: translateY(-2px);
  box-shadow: 0 8px 16px rgba(102, 126, 234, 0.1);
}

.kpi-content {
  display: flex;
  align-items: center;
  gap: 1.25rem;
  padding: 1.25rem;
}

.kpi-icon-wrapper {
  width: 56px;
  height: 56px;
  display: flex;
  align-items: center;
  justify-content: center;
  border-radius: 12px;
  background: rgba(102, 126, 234, 0.1);
  flex-shrink: 0;
}

.kpi-icon-wrapper i {
  font-size: 1.75rem;
  color: #667eea;
}

.kpi-icon-wrapper.success {
  background: rgba(16, 185, 129, 0.1);
}

.kpi-icon-wrapper.success i {
  color: #10b981;
}

.kpi-icon-wrapper.info {
  background: rgba(59, 130, 246, 0.1);
}

.kpi-icon-wrapper.info i {
  color: #3b82f6;
}

.kpi-icon-wrapper.warning {
  background: rgba(251, 191, 36, 0.1);
}

.kpi-icon-wrapper.warning i {
  color: #fbbf24;
}

.kpi-icon-wrapper.danger {
  background: rgba(239, 68, 68, 0.1);
}

.kpi-icon-wrapper.danger i {
  color: #ef4444;
}

.kpi-info {
  flex: 1;
  min-width: 0;
}

.kpi-label {
  color: #9ca3af;
  font-size: 0.875rem;
  font-weight: 500;
  margin-bottom: 0.5rem;
  text-transform: uppercase;
  letter-spacing: 0.05em;
}

.kpi-value {
  font-size: 2rem;
  font-weight: 700;
  color: #fff;
  line-height: 1;
  margin-bottom: 0.5rem;
}

.kpi-value.success {
  color: #10b981;
}

.kpi-value.info {
  color: #3b82f6;
}

.kpi-value.warning {
  color: #fbbf24;
}

.kpi-value.danger {
  color: #ef4444;
}

.kpi-subtitle {
  color: #6b7280;
  font-size: 0.8rem;
  font-weight: 500;
}

.kpi-trend {
  display: flex;
  align-items: center;
  gap: 0.375rem;
  font-size: 0.8rem;
  font-weight: 600;
}

.kpi-trend i {
  font-size: 0.75rem;
}

.kpi-trend .positive {
  color: #10b981;
}

.kpi-trend .negative {
  color: #ef4444;
}

.streak-positive {
  color: #10b981;
  font-weight: 600;
}

.streak-negative {
  color: #ef4444;
  font-weight: 600;
}

:deep(.p-card-body) {
  padding: 0;
}

:deep(.p-card-content) {
  padding: 0;
}

/* Responsive */
@media (max-width: 768px) {
  .kpi-cards {
    grid-template-columns: 1fr;
  }
  
  .kpi-value {
    font-size: 1.75rem;
  }
}
</style>