<template>
  <Card class="goals-progress-card">
    <template #header>
      <div class="section-header">
        <h3>
          <i class="pi pi-flag"></i>
          Monthly Goals
        </h3>
        <Button
          icon="pi pi-cog"
          text
          rounded
          size="small"
          @click="emit('editGoals')"
        />
      </div>
    </template>
    
    <template #content>
      <div class="goals-content">
        <div v-if="loading" class="loading-state">
          <ProgressSpinner />
        </div>
        
        <div v-else-if="!stats" class="empty-state">
          <i class="pi pi-flag"></i>
          <p>No stats available</p>
        </div>
        
        <div v-else class="goals-list">
          <!-- Win Rate Goal -->
          <div class="goal-card" :class="getGoalStatusClass(winRateProgress)">
            <div class="goal-header">
              <div class="goal-title">
                <i class="pi pi-percentage"></i>
                <span>Win Rate Target</span>
              </div>
              <div class="goal-status">
                <Tag
                  :value="getGoalStatusLabel(winRateProgress)"
                  :severity="getGoalStatusSeverity(winRateProgress)"
                />
              </div>
            </div>
            
            <div class="goal-body">
              <div class="goal-numbers">
                <span class="current">{{ stats.winRate.toFixed(1) }}%</span>
                <span class="separator">/</span>
                <span class="target">{{ goals.winRateTarget }}%</span>
              </div>
              
              <div class="progress-bar-container">
                <div
                  class="progress-bar-fill"
                  :style="{
                    width: `${Math.min(winRateProgress, 100)}%`,
                    backgroundColor: getProgressColor(winRateProgress)
                  }"
                >
                  <span v-if="winRateProgress >= 15" class="progress-text">
                    {{ winRateProgress.toFixed(0) }}%
                  </span>
                </div>
              </div>
              
              <div class="goal-footer">
                <span class="remaining">
                  {{ winRateRemaining > 0 ? `${winRateRemaining.toFixed(1)}% to go` : 'Goal achieved!' }}
                </span>
                <i v-if="winRateProgress >= 100" class="pi pi-check-circle achievement-icon"></i>
              </div>
            </div>
          </div>
          
          <!-- Monthly Signals Goal -->
          <div class="goal-card" :class="getGoalStatusClass(signalsProgress)">
            <div class="goal-header">
              <div class="goal-title">
                <i class="pi pi-chart-line"></i>
                <span>Monthly Signals</span>
              </div>
              <div class="goal-status">
                <Tag
                  :value="getGoalStatusLabel(signalsProgress)"
                  :severity="getGoalStatusSeverity(signalsProgress)"
                />
              </div>
            </div>
            
            <div class="goal-body">
              <div class="goal-numbers">
                <span class="current">{{ stats.totalSignals }}</span>
                <span class="separator">/</span>
                <span class="target">{{ goals.monthlySignalsTarget }}</span>
              </div>
              
              <div class="progress-bar-container">
                <div
                  class="progress-bar-fill"
                  :style="{
                    width: `${Math.min(signalsProgress, 100)}%`,
                    backgroundColor: getProgressColor(signalsProgress)
                  }"
                >
                  <span v-if="signalsProgress >= 15" class="progress-text">
                    {{ signalsProgress.toFixed(0) }}%
                  </span>
                </div>
              </div>
              
              <div class="goal-footer">
                <span class="remaining">
                  {{ signalsRemaining > 0 ? `${signalsRemaining} more signals` : 'Goal achieved!' }}
                </span>
                <i v-if="signalsProgress >= 100" class="pi pi-check-circle achievement-icon"></i>
              </div>
            </div>
          </div>
          
          <!-- Profit Target Goal -->
          <div class="goal-card" :class="getGoalStatusClass(profitProgress)">
            <div class="goal-header">
              <div class="goal-title">
                <i class="pi pi-dollar"></i>
                <span>Profit Target</span>
              </div>
              <div class="goal-status">
                <Tag
                  :value="getGoalStatusLabel(profitProgress)"
                  :severity="getGoalStatusSeverity(profitProgress)"
                />
              </div>
            </div>
            
            <div class="goal-body">
              <div class="goal-numbers">
                <span class="current" :class="stats.totalProfitLoss >= 0 ? 'positive' : 'negative'">
                  {{ stats.totalProfitLoss >= 0 ? '+' : '' }}{{ stats.totalProfitLoss.toFixed(2) }}
                </span>
                <span class="separator">/</span>
                <span class="target">+{{ goals.profitTarget }}</span>
              </div>
              
              <div class="progress-bar-container">
                <div
                  class="progress-bar-fill"
                  :style="{
                    width: `${Math.min(profitProgress, 100)}%`,
                    backgroundColor: getProgressColor(profitProgress)
                  }"
                >
                  <span v-if="profitProgress >= 15" class="progress-text">
                    {{ profitProgress.toFixed(0) }}%
                  </span>
                </div>
              </div>
              
              <div class="goal-footer">
                <span class="remaining">
                  {{ profitRemaining > 0 ? `${profitRemaining.toFixed(2)} pts to go` : 'Goal achieved!' }}
                </span>
                <i v-if="profitProgress >= 100" class="pi pi-trophy achievement-icon trophy"></i>
              </div>
            </div>
          </div>
          
          <!-- Overall Progress Summary -->
          <div class="summary-card">
            <div class="summary-header">
              <i class="pi pi-chart-pie"></i>
              <span>Overall Progress</span>
            </div>
            <div class="summary-body">
              <div class="summary-circle">
                <svg width="150" height="150" viewBox="0 0 150 150">
                  <circle
                    cx="75"
                    cy="75"
                    r="65"
                    fill="none"
                    stroke="#2a2a2a"
                    stroke-width="12"
                  />
                  <circle
                    cx="75"
                    cy="75"
                    r="65"
                    fill="none"
                    :stroke="overallProgressColor"
                    stroke-width="12"
                    :stroke-dasharray="circleCircumference"
                    :stroke-dashoffset="overallCircleOffset"
                    stroke-linecap="round"
                    transform="rotate(-90 75 75)"
                    class="progress-circle-animated"
                  />
                </svg>
                <div class="circle-content">
                  <span class="circle-percentage">{{ overallProgress.toFixed(0) }}%</span>
                  <span class="circle-label">Complete</span>
                </div>
              </div>
              
              <div class="summary-stats">
                <div class="summary-stat">
                  <i class="pi pi-check-circle" style="color: #10b981;"></i>
                  <span>{{ achievedGoals }}/3 Goals Achieved</span>
                </div>
                <div class="summary-stat">
                  <i class="pi pi-calendar" style="color: #667eea;"></i>
                  <span>{{ daysLeftInMonth }} days left in month</span>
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
import { computed } from 'vue'
import Card from 'primevue/card'
import Button from 'primevue/button'
import Tag from 'primevue/tag'
import ProgressSpinner from 'primevue/progressspinner'
import type { UserStats } from '../../types'

interface Props {
  stats: UserStats | null
  loading?: boolean
  goals?: {
    winRateTarget: number
    monthlySignalsTarget: number
    profitTarget: number
  }
}

const props = withDefaults(defineProps<Props>(), {
  goals: () => ({
    winRateTarget: 75,
    monthlySignalsTarget: 100,
    profitTarget: 500
  })
})

const emit = defineEmits<{
  editGoals: []
}>()

// Win Rate Progress
const winRateProgress = computed(() => {
  if (!props.stats) return 0
  return (props.stats.winRate / props.goals.winRateTarget) * 100
})

const winRateRemaining = computed(() => {
  if (!props.stats) return props.goals.winRateTarget
  return Math.max(0, props.goals.winRateTarget - props.stats.winRate)
})

// Signals Progress
const signalsProgress = computed(() => {
  if (!props.stats) return 0
  return (props.stats.totalSignals / props.goals.monthlySignalsTarget) * 100
})

const signalsRemaining = computed(() => {
  if (!props.stats) return props.goals.monthlySignalsTarget
  return Math.max(0, props.goals.monthlySignalsTarget - props.stats.totalSignals)
})

// Profit Progress
const profitProgress = computed(() => {
  if (!props.stats) return 0
  return (props.stats.totalProfitLoss / props.goals.profitTarget) * 100
})

const profitRemaining = computed(() => {
  if (!props.stats) return props.goals.profitTarget
  return Math.max(0, props.goals.profitTarget - props.stats.totalProfitLoss)
})

// Overall Progress
const overallProgress = computed(() => {
  return (winRateProgress.value + signalsProgress.value + profitProgress.value) / 3
})

const achievedGoals = computed(() => {
  let count = 0
  if (winRateProgress.value >= 100) count++
  if (signalsProgress.value >= 100) count++
  if (profitProgress.value >= 100) count++
  return count
})

const overallProgressColor = computed(() => {
  const progress = overallProgress.value
  if (progress >= 90) return '#10b981'
  if (progress >= 70) return '#3b82f6'
  if (progress >= 50) return '#f59e0b'
  return '#ef4444'
})

// Circle SVG
const circleCircumference = 2 * Math.PI * 65

const overallCircleOffset = computed(() => {
  const progress = overallProgress.value / 100
  return circleCircumference * (1 - progress)
})

// Days left in month
const daysLeftInMonth = computed(() => {
  const now = new Date()
  const lastDay = new Date(now.getFullYear(), now.getMonth() + 1, 0)
  return lastDay.getDate() - now.getDate()
})

// Helpers
function getGoalStatusClass(progress: number): string {
  if (progress >= 100) return 'achieved'
  if (progress >= 75) return 'on-track'
  if (progress >= 50) return 'behind'
  return 'needs-work'
}

function getGoalStatusLabel(progress: number): string {
  if (progress >= 100) return '✓ Achieved'
  if (progress >= 75) return 'On Track'
  if (progress >= 50) return 'Behind'
  return 'Needs Work'
}

function getGoalStatusSeverity(progress: number): 'success' | 'info' | 'warning' | 'danger' {
  if (progress >= 100) return 'success'
  if (progress >= 75) return 'info'
  if (progress >= 50) return 'warning'
  return 'danger'
}

function getProgressColor(progress: number): string {
  if (progress >= 100) return '#10b981'
  if (progress >= 75) return '#3b82f6'
  if (progress >= 50) return '#f59e0b'
  return '#ef4444'
}
</script>

<style scoped>
.goals-progress-card {
  background: #1a1a1a;
  border: 1px solid #2a2a2a;
}

.section-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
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

.goals-content {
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

.goals-list {
  display: flex;
  flex-direction: column;
  gap: 1.25rem;
}

/* Goal Card */
.goal-card {
  background: #0a0a0a;
  border: 2px solid #2a2a2a;
  border-radius: 12px;
  padding: 1.25rem;
  transition: all 0.3s ease;
}

.goal-card.achieved {
  border-color: rgba(16, 185, 129, 0.4);
  background: linear-gradient(135deg, rgba(16, 185, 129, 0.05) 0%, #0a0a0a 100%);
}

.goal-card.on-track {
  border-color: rgba(59, 130, 246, 0.3);
}

.goal-card.behind {
  border-color: rgba(245, 158, 11, 0.3);
}

.goal-card.needs-work {
  border-color: rgba(239, 68, 68, 0.3);
}

.goal-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 1rem;
}

.goal-title {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  font-size: 1rem;
  font-weight: 600;
  color: #fff;
}

.goal-title i {
  color: #667eea;
}

.goal-body {
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
}

.goal-numbers {
  display: flex;
  align-items: baseline;
  gap: 0.5rem;
  font-family: 'Courier New', monospace;
}

.goal-numbers .current {
  font-size: 2rem;
  font-weight: 700;
  color: #fff;
}

.goal-numbers .current.positive {
  color: #10b981;
}

.goal-numbers .current.negative {
  color: #ef4444;
}

.goal-numbers .separator {
  font-size: 1.5rem;
  color: #6b7280;
}

.goal-numbers .target {
  font-size: 1.25rem;
  color: #9ca3af;
}

.progress-bar-container {
  height: 32px;
  background: #1a1a1a;
  border-radius: 6px;
  border: 1px solid #2a2a2a;
  overflow: hidden;
  position: relative;
}

.progress-bar-fill {
  height: 100%;
  display: flex;
  align-items: center;
  justify-content: flex-end;
  padding-right: 0.75rem;
  transition: width 0.8s ease;
  position: relative;
}

.progress-text {
  color: #fff;
  font-size: 0.875rem;
  font-weight: 700;
  text-shadow: 0 1px 2px rgba(0, 0, 0, 0.5);
}

.goal-footer {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.remaining {
  color: #9ca3af;
  font-size: 0.875rem;
  font-weight: 500;
}

.achievement-icon {
  font-size: 1.5rem;
  color: #10b981;
  animation: celebrate 0.5s ease-in-out;
}

.achievement-icon.trophy {
  color: #fbbf24;
}

@keyframes celebrate {
  0%, 100% { transform: scale(1); }
  50% { transform: scale(1.2); }
}

/* Summary Card */
.summary-card {
  background: linear-gradient(135deg, rgba(102, 126, 234, 0.1) 0%, rgba(118, 75, 162, 0.05) 100%);
  border: 2px solid rgba(102, 126, 234, 0.2);
  border-radius: 12px;
  padding: 1.5rem;
  margin-top: 0.5rem;
}

.summary-header {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  margin-bottom: 1.5rem;
  font-size: 1.125rem;
  font-weight: 700;
  color: #667eea;
}

.summary-body {
  display: flex;
  gap: 2rem;
  align-items: center;
}

.summary-circle {
  position: relative;
  flex-shrink: 0;
}

.progress-circle-animated {
  transition: stroke-dashoffset 1s ease;
}

.circle-content {
  position: absolute;
  top: 50%;
  left: 50%;
  transform: translate(-50%, -50%);
  display: flex;
  flex-direction: column;
  align-items: center;
}

.circle-percentage {
  font-size: 2rem;
  font-weight: 700;
  color: #fff;
}

.circle-label {
  font-size: 0.875rem;
  color: #9ca3af;
}

.summary-stats {
  display: flex;
  flex-direction: column;
  gap: 1rem;
}

.summary-stat {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  color: #d1d5db;
  font-size: 0.875rem;
}

.summary-stat i {
  font-size: 1.25rem;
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
  .summary-body {
    flex-direction: column;
  }
  
  .goal-numbers .current {
    font-size: 1.5rem;
  }
  
  .goal-numbers .target {
    font-size: 1rem;
  }
}
</style>