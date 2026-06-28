<template>
  <Card class="risk-management-card">
    <template #header>
      <div class="section-header">
        <h3>
          <i class="pi pi-shield"></i>
          Risk Management
        </h3>
      </div>
    </template>
    
    <template #content>
      <div class="risk-content">
        <div v-if="loading" class="loading-state">
          <ProgressSpinner />
        </div>
        
        <div v-else-if="!stats" class="empty-state">
          <i class="pi pi-shield"></i>
          <p>No risk data available</p>
        </div>
        
        <div v-else class="risk-metrics">
          <!-- Key Metrics Grid -->
          <div class="metrics-grid">
            <!-- Largest Win -->
            <div class="metric-card win">
              <div class="metric-icon">
                <i class="pi pi-arrow-up"></i>
              </div>
              <div class="metric-info">
                <span class="metric-label">Largest Win</span>
                <span class="metric-value">+{{ stats.largestWin.toFixed(2) }}</span>
                <span class="metric-subtitle">Points</span>
              </div>
            </div>
            
            <!-- Largest Loss -->
            <div class="metric-card loss">
              <div class="metric-icon">
                <i class="pi pi-arrow-down"></i>
              </div>
              <div class="metric-info">
                <span class="metric-label">Largest Loss</span>
                <span class="metric-value">-{{ stats.largestLoss.toFixed(2) }}</span>
                <span class="metric-subtitle">Points</span>
              </div>
            </div>
            
            <!-- Win/Loss Ratio -->
            <div class="metric-card ratio">
              <div class="metric-icon">
                <i class="pi pi-chart-line"></i>
              </div>
              <div class="metric-info">
                <span class="metric-label">Win/Loss Ratio</span>
                <span class="metric-value">{{ winLossRatio }}</span>
                <span class="metric-subtitle">{{ ratioLabel }}</span>
              </div>
            </div>
            
            <!-- Average R:R -->
            <div class="metric-card rr">
              <div class="metric-icon">
                <i class="pi pi-percentage"></i>
              </div>
              <div class="metric-info">
                <span class="metric-label">Avg Risk/Reward</span>
                <span class="metric-value">1:{{ stats.averageRiskReward.toFixed(2) }}</span>
                <span class="metric-subtitle">{{ rrLabel }}</span>
              </div>
            </div>
          </div>
          
          <!-- Total P/L Bar -->
          <div class="pl-section">
            <div class="section-title">
              <i class="pi pi-dollar"></i>
              <span>Total Profit/Loss</span>
            </div>
            
            <div class="pl-bar-container">
              <div class="pl-bar">
                <div
                  class="pl-fill"
                  :class="stats.totalProfitLoss >= 0 ? 'positive' : 'negative'"
                  :style="{ width: `${plPercentage}%` }"
                >
                  <span class="pl-value">
                    {{ stats.totalProfitLoss >= 0 ? '+' : '' }}{{ stats.totalProfitLoss.toFixed(2) }} pts
                  </span>
                </div>
              </div>
              <div class="pl-info">
                <span>{{ stats.winningSignals }} Wins</span>
                <span>{{ stats.losingSignals }} Losses</span>
              </div>
            </div>
          </div>
          
          <!-- Streaks Section -->
          <div class="streaks-section">
            <div class="section-title">
              <i class="pi pi-bolt"></i>
              <span>Streaks</span>
            </div>
            
            <div class="streaks-grid">
              <div class="streak-card best">
                <i class="pi pi-star-fill"></i>
                <div class="streak-info">
                  <span class="streak-label">Best Win Streak</span>
                  <span class="streak-value">{{ stats.bestWinStreak }}W</span>
                </div>
              </div>
              
              <div class="streak-card current" :class="currentStreakClass">
                <i :class="currentStreakIcon"></i>
                <div class="streak-info">
                  <span class="streak-label">Current Streak</span>
                  <span class="streak-value">{{ currentStreakText }}</span>
                </div>
              </div>
              
              <div class="streak-card worst">
                <i class="pi pi-times-circle"></i>
                <div class="streak-info">
                  <span class="streak-label">Worst Loss Streak</span>
                  <span class="streak-value">{{ stats.worstLossStreak }}L</span>
                </div>
              </div>
            </div>
          </div>
          
          <!-- Risk Assessment -->
          <div class="assessment-box" :class="assessmentClass">
            <div class="assessment-header">
              <i :class="assessmentIcon"></i>
              <span>{{ assessmentTitle }}</span>
            </div>
            <div class="assessment-content">
              <p>{{ assessmentMessage }}</p>
              <ul>
                <li v-for="tip in riskTips" :key="tip">{{ tip }}</li>
              </ul>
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

// Win/Loss Ratio
const winLossRatio = computed(() => {
  if (!props.stats || props.stats.losingSignals === 0) return '∞'
  const ratio = props.stats.winningSignals / props.stats.losingSignals
  return ratio.toFixed(2) + ':1'
})

const ratioLabel = computed(() => {
  if (!props.stats || props.stats.losingSignals === 0) return 'Perfect'
  const ratio = props.stats.winningSignals / props.stats.losingSignals
  if (ratio >= 3) return 'Excellent'
  if (ratio >= 2) return 'Good'
  if (ratio >= 1) return 'Positive'
  return 'Needs Work'
})

// R:R Label
const rrLabel = computed(() => {
  if (!props.stats) return ''
  const rr = props.stats.averageRiskReward
  if (rr >= 3) return 'Excellent'
  if (rr >= 2) return 'Good'
  if (rr >= 1.5) return 'Decent'
  return 'Improve'
})

// P/L Percentage for bar
const plPercentage = computed(() => {
  if (!props.stats) return 50
  const max = Math.max(Math.abs(props.stats.largestWin), Math.abs(props.stats.largestLoss))
  if (max === 0) return 50
  const percentage = (Math.abs(props.stats.totalProfitLoss) / (max * 10)) * 100
  return Math.min(percentage, 100)
})

// Current Streak
const currentStreakText = computed(() => {
  if (!props.stats || props.stats.currentStreak === 0) return 'None'
  const abs = Math.abs(props.stats.currentStreak)
  return props.stats.currentStreak > 0 ? `${abs}W` : `${abs}L`
})

const currentStreakClass = computed(() => {
  if (!props.stats || props.stats.currentStreak === 0) return 'neutral'
  return props.stats.currentStreak > 0 ? 'winning' : 'losing'
})

const currentStreakIcon = computed(() => {
  if (!props.stats || props.stats.currentStreak === 0) return 'pi pi-minus'
  return props.stats.currentStreak > 0 ? 'pi pi-check-circle' : 'pi pi-times-circle'
})

// Risk Assessment
const assessmentClass = computed(() => {
  if (!props.stats) return 'neutral'
  
  const rr = props.stats.averageRiskReward
  const wr = props.stats.winRate
  
  if (rr >= 2 && wr >= 60) return 'excellent'
  if (rr >= 1.5 && wr >= 50) return 'good'
  if (wr < 40 || rr < 1) return 'warning'
  return 'neutral'
})

const assessmentIcon = computed(() => {
  const cls = assessmentClass.value
  if (cls === 'excellent') return 'pi pi-check-circle'
  if (cls === 'good') return 'pi pi-thumbs-up'
  if (cls === 'warning') return 'pi pi-exclamation-triangle'
  return 'pi pi-info-circle'
})

const assessmentTitle = computed(() => {
  const cls = assessmentClass.value
  if (cls === 'excellent') return 'Excellent Risk Management'
  if (cls === 'good') return 'Good Risk Management'
  if (cls === 'warning') return 'Risk Management Needs Attention'
  return 'Risk Management Assessment'
})

const assessmentMessage = computed(() => {
  if (!props.stats) return ''
  
  const cls = assessmentClass.value
  if (cls === 'excellent') {
    return 'Your risk/reward ratio and win rate indicate excellent risk management. Keep it up!'
  }
  if (cls === 'good') {
    return 'You have solid risk management practices. Consider improving your R:R ratio for even better results.'
  }
  if (cls === 'warning') {
    return 'Your current metrics suggest room for improvement in risk management.'
  }
  return 'Continue building your trading history for better insights.'
})

const riskTips = computed(() => {
  if (!props.stats) return []
  
  const tips: string[] = []
  const rr = props.stats.averageRiskReward
  const wr = props.stats.winRate
  
  if (rr < 2) {
    tips.push('Aim for at least 1:2 risk/reward ratio on your trades')
  }
  
  if (wr < 50) {
    tips.push('Focus on quality over quantity - be more selective with entries')
  }
  
  if (props.stats.currentStreak < -3) {
    tips.push('Take a break after 3+ consecutive losses to reset mentally')
  }
  
  if (props.stats.largestLoss > props.stats.largestWin) {
    tips.push('Your largest loss exceeds your largest win - review your exit strategy')
  }
  
  if (tips.length === 0) {
    tips.push('Maintain consistent position sizing across all trades')
    tips.push('Always use stop losses to protect your capital')
    tips.push('Never risk more than 1-2% of your account per trade')
  }
  
  return tips
})
</script>

<style scoped>
.risk-management-card {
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

.risk-content {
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

.risk-metrics {
  display: flex;
  flex-direction: column;
  gap: 1.5rem;
}

/* Metrics Grid */
.metrics-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 1rem;
}

.metric-card {
  background: #0a0a0a;
  border: 2px solid #2a2a2a;
  border-radius: 12px;
  padding: 1.25rem;
  display: flex;
  align-items: center;
  gap: 1rem;
}

.metric-card.win {
  border-color: rgba(16, 185, 129, 0.3);
}

.metric-card.loss {
  border-color: rgba(239, 68, 68, 0.3);
}

.metric-card.ratio {
  border-color: rgba(59, 130, 246, 0.3);
}

.metric-card.rr {
  border-color: rgba(245, 158, 11, 0.3);
}

.metric-icon {
  width: 48px;
  height: 48px;
  border-radius: 10px;
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
}

.metric-card.win .metric-icon {
  background: rgba(16, 185, 129, 0.1);
  color: #10b981;
}

.metric-card.loss .metric-icon {
  background: rgba(239, 68, 68, 0.1);
  color: #ef4444;
}

.metric-card.ratio .metric-icon {
  background: rgba(59, 130, 246, 0.1);
  color: #3b82f6;
}

.metric-card.rr .metric-icon {
  background: rgba(245, 158, 11, 0.1);
  color: #f59e0b;
}

.metric-icon i {
  font-size: 1.5rem;
}

.metric-info {
  display: flex;
  flex-direction: column;
  gap: 0.25rem;
}

.metric-label {
  color: #9ca3af;
  font-size: 0.75rem;
  font-weight: 500;
  text-transform: uppercase;
}

.metric-value {
  color: #fff;
  font-size: 1.5rem;
  font-weight: 700;
  font-family: 'Courier New', monospace;
}

.metric-card.win .metric-value {
  color: #10b981;
}

.metric-card.loss .metric-value {
  color: #ef4444;
}

.metric-subtitle {
  color: #6b7280;
  font-size: 0.75rem;
}

/* P/L Section */
.pl-section {
  background: #0a0a0a;
  border: 1px solid #2a2a2a;
  border-radius: 12px;
  padding: 1.25rem;
}

.section-title {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  margin-bottom: 1rem;
  font-size: 1rem;
  font-weight: 600;
  color: #fff;
}

.section-title i {
  color: #667eea;
}

.pl-bar-container {
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
}

.pl-bar {
  height: 48px;
  background: #1a1a1a;
  border-radius: 8px;
  overflow: hidden;
  position: relative;
}

.pl-fill {
  height: 100%;
  display: flex;
  align-items: center;
  justify-content: flex-end;
  padding-right: 1rem;
  transition: width 0.8s ease;
}

.pl-fill.positive {
  background: linear-gradient(90deg, rgba(16, 185, 129, 0.8) 0%, #10b981 100%);
}

.pl-fill.negative {
  background: linear-gradient(90deg, rgba(239, 68, 68, 0.8) 0%, #ef4444 100%);
}

.pl-value {
  color: #fff;
  font-size: 1.125rem;
  font-weight: 700;
  text-shadow: 0 1px 2px rgba(0, 0, 0, 0.5);
}

.pl-info {
  display: flex;
  justify-content: space-between;
  color: #9ca3af;
  font-size: 0.875rem;
}

/* Streaks Section */
.streaks-section {
  background: #0a0a0a;
  border: 1px solid #2a2a2a;
  border-radius: 12px;
  padding: 1.25rem;
}

.streaks-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(150px, 1fr));
  gap: 1rem;
}

.streak-card {
  background: #1a1a1a;
  border: 2px solid #2a2a2a;
  border-radius: 10px;
  padding: 1rem;
  display: flex;
  align-items: center;
  gap: 0.75rem;
}

.streak-card i {
  font-size: 1.5rem;
}

.streak-card.best {
  border-color: rgba(251, 191, 36, 0.3);
}

.streak-card.best i {
  color: #fbbf24;
}

.streak-card.current.winning {
  border-color: rgba(16, 185, 129, 0.3);
}

.streak-card.current.winning i {
  color: #10b981;
}

.streak-card.current.losing {
  border-color: rgba(239, 68, 68, 0.3);
}

.streak-card.current.losing i {
  color: #ef4444;
}

.streak-card.current.neutral i {
  color: #6b7280;
}

.streak-card.worst {
  border-color: rgba(239, 68, 68, 0.3);
}

.streak-card.worst i {
  color: #ef4444;
}

.streak-info {
  display: flex;
  flex-direction: column;
  gap: 0.25rem;
}

.streak-label {
  color: #9ca3af;
  font-size: 0.75rem;
  font-weight: 500;
}

.streak-value {
  color: #fff;
  font-size: 1.25rem;
  font-weight: 700;
  font-family: 'Courier New', monospace;
}

/* Assessment Box */
.assessment-box {
  background: #0a0a0a;
  border: 2px solid;
  border-radius: 12px;
  padding: 1.25rem;
}

.assessment-box.excellent {
  border-color: rgba(16, 185, 129, 0.3);
  background: linear-gradient(135deg, rgba(16, 185, 129, 0.05) 0%, #0a0a0a 100%);
}

.assessment-box.good {
  border-color: rgba(59, 130, 246, 0.3);
  background: linear-gradient(135deg, rgba(59, 130, 246, 0.05) 0%, #0a0a0a 100%);
}

.assessment-box.warning {
  border-color: rgba(245, 158, 11, 0.3);
  background: linear-gradient(135deg, rgba(245, 158, 11, 0.05) 0%, #0a0a0a 100%);
}

.assessment-box.neutral {
  border-color: #2a2a2a;
}

.assessment-header {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  margin-bottom: 1rem;
  font-size: 1.125rem;
  font-weight: 700;
}

.assessment-box.excellent .assessment-header {
  color: #10b981;
}

.assessment-box.good .assessment-header {
  color: #3b82f6;
}

.assessment-box.warning .assessment-header {
  color: #f59e0b;
}

.assessment-box.neutral .assessment-header {
  color: #9ca3af;
}

.assessment-content p {
  color: #d1d5db;
  font-size: 0.875rem;
  line-height: 1.6;
  margin-bottom: 1rem;
}

.assessment-content ul {
  list-style: none;
  padding: 0;
  margin: 0;
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.assessment-content li {
  color: #9ca3af;
  font-size: 0.875rem;
  padding-left: 1.5rem;
  position: relative;
}

.assessment-content li::before {
  content: '•';
  position: absolute;
  left: 0.5rem;
  color: #667eea;
  font-weight: 700;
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
  .metrics-grid,
  .streaks-grid {
    grid-template-columns: 1fr;
  }
}
</style>