<template>
  <Card class="ai-insights-card">
    <template #header>
      <div class="section-header">
        <h3>
          <i class="pi pi-sparkles"></i>
          AI Insights & Recommendations
        </h3>
      </div>
    </template>
    
    <template #content>
      <div class="insights-content">
        <div v-if="loading" class="loading-state">
          <ProgressSpinner />
        </div>
        
        <div v-else-if="!stats || !symbolPerformance || !timeAnalysis" class="empty-state">
          <i class="pi pi-lightbulb"></i>
          <p>Trade more to get personalized insights</p>
        </div>
        
        <div v-else class="insights-sections">
          <!-- Strengths Section -->
          <div class="insight-section strengths">
            <div class="section-title">
              <i class="pi pi-check-circle"></i>
              <span>Your Strengths</span>
            </div>
            <div class="insights-list">
              <div
                v-for="(strength, index) in strengths"
                :key="`strength-${index}`"
                class="insight-item success"
              >
                <i class="pi pi-star-fill"></i>
                <p>{{ strength }}</p>
              </div>
              <div v-if="strengths.length === 0" class="no-insights">
                <p>Keep trading to identify your strengths</p>
              </div>
            </div>
          </div>
          
          <!-- Areas to Improve -->
          <div class="insight-section improvements">
            <div class="section-title">
              <i class="pi pi-exclamation-triangle"></i>
              <span>Areas to Improve</span>
            </div>
            <div class="insights-list">
              <div
                v-for="(improvement, index) in improvements"
                :key="`improvement-${index}`"
                class="insight-item warning"
              >
                <i class="pi pi-arrow-up"></i>
                <p>{{ improvement }}</p>
              </div>
              <div v-if="improvements.length === 0" class="no-insights success">
                <i class="pi pi-trophy"></i>
                <p>Great job! No major areas of concern</p>
              </div>
            </div>
          </div>
          
          <!-- Recommendations -->
          <div class="insight-section recommendations">
            <div class="section-title">
              <i class="pi pi-lightbulb"></i>
              <span>Actionable Recommendations</span>
            </div>
            <div class="insights-list">
              <div
                v-for="(rec, index) in recommendations"
                :key="`rec-${index}`"
                class="insight-item info"
              >
                <div class="rec-number">{{ index + 1 }}</div>
                <p>{{ rec }}</p>
              </div>
            </div>
          </div>
          
          <!-- Trading Style Analysis -->
          <div class="trading-style-box">
            <div class="style-header">
              <i class="pi pi-user"></i>
              <span>Your Trading Style</span>
            </div>
            <div class="style-content">
              <div class="style-badge" :class="tradingStyleClass">
                {{ tradingStyle }}
              </div>
              <p class="style-description">{{ styleDescription }}</p>
              <div class="style-traits">
                <div
                  v-for="trait in styleTraits"
                  :key="trait"
                  class="trait-tag"
                >
                  {{ trait }}
                </div>
              </div>
            </div>
          </div>
          
          <!-- Performance Score -->
          <div class="performance-score-box">
            <div class="score-header">
              <span>Overall Performance Score</span>
            </div>
            <div class="score-visual">
              <div class="score-circle" :style="{ borderColor: scoreColor }">
                <span class="score-value" :style="{ color: scoreColor }">
                  {{ performanceScore }}
                </span>
                <span class="score-label">/ 100</span>
              </div>
              <div class="score-breakdown">
                <div class="score-item">
                  <span class="item-label">Win Rate</span>
                  <div class="item-bar">
                    <div
                      class="item-fill"
                      :style="{ width: `${winRateScore}%`, backgroundColor: '#10b981' }"
                    ></div>
                  </div>
                  <span class="item-value">{{ winRateScore }}/25</span>
                </div>
                <div class="score-item">
                  <span class="item-label">Risk/Reward</span>
                  <div class="item-bar">
                    <div
                      class="item-fill"
                      :style="{ width: `${rrScore * 4}%`, backgroundColor: '#3b82f6' }"
                    ></div>
                  </div>
                  <span class="item-value">{{ rrScore }}/25</span>
                </div>
                <div class="score-item">
                  <span class="item-label">Consistency</span>
                  <div class="item-bar">
                    <div
                      class="item-fill"
                      :style="{ width: `${consistencyScore * 4}%`, backgroundColor: '#f59e0b' }"
                    ></div>
                  </div>
                  <span class="item-value">{{ consistencyScore }}/25</span>
                </div>
                <div class="score-item">
                  <span class="item-label">Activity</span>
                  <div class="item-bar">
                    <div
                      class="item-fill"
                      :style="{ width: `${activityScore * 4}%`, backgroundColor: '#8b5cf6' }"
                    ></div>
                  </div>
                  <span class="item-value">{{ activityScore }}/25</span>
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
import ProgressSpinner from 'primevue/progressspinner'
import type { UserStats } from '../../types'
import type { SymbolPerformance, TimeSlotPerformance } from '../../services/analyticsService'

interface Props {
  stats: UserStats | null
  symbolPerformance: SymbolPerformance[]
  timeAnalysis: TimeSlotPerformance[]
  loading?: boolean
}

const props = defineProps<Props>()

// Strengths
const strengths = computed(() => {
  if (!props.stats) return []
  const s: string[] = []
  
  if (props.stats.winRate >= 70) {
    s.push(`Excellent win rate of ${props.stats.winRate.toFixed(1)}% - well above average`)
  }
  
  if (props.stats.averageRiskReward >= 2.5) {
    s.push(`Outstanding risk/reward ratio of 1:${props.stats.averageRiskReward.toFixed(2)}`)
  }
  
  if (props.stats.currentStreak >= 5) {
    s.push(`Currently on a ${props.stats.currentStreak} win streak - great momentum!`)
  }
  
  if (props.stats.buyWinRate > props.stats.sellWinRate && props.stats.buyWinRate >= 65) {
    s.push(`Strong BUY signal performance (${props.stats.buyWinRate.toFixed(1)}% win rate)`)
  } else if (props.stats.sellWinRate >= 65) {
    s.push(`Strong SELL signal performance (${props.stats.sellWinRate.toFixed(1)}% win rate)`)
  }
  
  // Fix: Vérifier que best existe
  if (props.symbolPerformance.length > 0) {
    const best = props.symbolPerformance[0]
    if (best && best.winRate >= 75) {
      s.push(`${best.symbol} is your best pair with ${best.winRate}% win rate`)
    }
  }
  
  // Fix: Vérifier que bestTime existe
  if (props.timeAnalysis.length > 0) {
    const bestTime = [...props.timeAnalysis].sort((a, b) => b.winRate - a.winRate)[0]
    if (bestTime && bestTime.winRate >= 75) {
      s.push(`Peak performance during ${bestTime.timeSlot} (${bestTime.winRate}% win rate)`)
    }
  }
  
  return s
})

// Improvements
const improvements = computed(() => {
  if (!props.stats) return []
  const i: string[] = []
  
  if (props.stats.winRate < 50) {
    i.push(`Win rate is below 50% - focus on quality over quantity`)
  }
  
  if (props.stats.averageRiskReward < 1.5) {
    i.push(`Risk/reward ratio of 1:${props.stats.averageRiskReward.toFixed(2)} is too low - aim for at least 1:2`)
  }
  
  if (props.stats.currentStreak <= -3) {
    i.push(`Currently on a ${Math.abs(props.stats.currentStreak)} loss streak - consider taking a break`)
  }
  
  if (props.stats.largestLoss > props.stats.largestWin * 0.8) {
    i.push(`Largest loss (${props.stats.largestLoss.toFixed(2)}) is close to largest win - tighten stop losses`)
  }
  
  // Fix: Vérifier que worst existe
  if (props.symbolPerformance.length > 0) {
    const worst = [...props.symbolPerformance].sort((a, b) => a.winRate - b.winRate)[0]
    if (worst && worst.winRate < 40) {
      i.push(`${worst.symbol} underperforming (${worst.winRate}% win rate) - consider avoiding`)
    }
  }
  
  // Fix: Vérifier que worstTime existe
  if (props.timeAnalysis.length > 0) {
    const worstTime = [...props.timeAnalysis].sort((a, b) => a.winRate - b.winRate)[0]
    if (worstTime && worstTime.winRate < 40 && worstTime.signals >= 5) {
      i.push(`Avoid trading during ${worstTime.timeSlot} (${worstTime.winRate}% win rate)`)
    }
  }
  
  if (props.stats.totalSignals < 20) {
    i.push(`Only ${props.stats.totalSignals} signals this month - increase activity for better analysis`)
  }
  
  return i
})

// Recommendations
const recommendations = computed(() => {
  if (!props.stats) return []
  const r: string[] = []
  
  // Based on win rate
  if (props.stats.winRate >= 70) {
    r.push('Maintain your current strategy - it\'s working well')
  } else if (props.stats.winRate < 50) {
    r.push('Review your entry criteria - be more selective with trade setups')
  }
  
  // Based on R:R
  if (props.stats.averageRiskReward < 2) {
    r.push('Aim for minimum 1:2 risk/reward on all trades - adjust TP targets')
  }
  
  // Based on symbols - Fix: Vérifier best et worst
  if (props.symbolPerformance.length >= 2) {
    const best = props.symbolPerformance[0]
    const worst = [...props.symbolPerformance].sort((a, b) => a.winRate - b.winRate)[0]
    
    if (best && worst && best.winRate - worst.winRate > 30) {
      r.push(`Focus on ${best.symbol} and avoid ${worst.symbol} - specialize in what works`)
    }
  }
  
  // Based on time - Fix: Vérifier bestTime
  if (props.timeAnalysis.length > 0) {
    const bestTime = [...props.timeAnalysis].sort((a, b) => b.winRate - a.winRate)[0]
    if (bestTime && bestTime.winRate >= 70) {
      r.push(`Trade primarily during ${bestTime.timeSlot} - your most profitable window`)
    }
  }
  
  // Based on activity
  if (props.stats.totalSignals < 30) {
    r.push('Increase trading volume to 30+ signals/month for better statistical significance')
  }
  
  // Based on streak
  if (props.stats.currentStreak <= -2) {
    r.push('After 2+ losses, step back and review what went wrong before next trade')
  }
  
  // Default recommendations
  if (r.length === 0) {
    r.push('Keep a trading journal to track what works and what doesn\'t')
    r.push('Set daily/weekly profit targets and stick to them')
    r.push('Never risk more than 1-2% of your capital per trade')
  }
  
  return r.slice(0, 5) // Max 5 recommendations
})

// Trading Style
const tradingStyle = computed(() => {
  if (!props.stats) return 'Beginner'
  
  const wr = props.stats.winRate
  const rr = props.stats.averageRiskReward
  const activity = props.stats.totalSignals
  
  if (wr >= 70 && rr >= 2.5 && activity >= 50) return 'Elite Trader'
  if (wr >= 60 && rr >= 2 && activity >= 30) return 'Consistent Performer'
  if (wr >= 50 && activity >= 20) return 'Developing Trader'
  if (activity < 10) return 'Casual Trader'
  return 'Learning Phase'
})

const tradingStyleClass = computed(() => {
  const style = tradingStyle.value
  if (style === 'Elite Trader') return 'elite'
  if (style === 'Consistent Performer') return 'consistent'
  if (style === 'Developing Trader') return 'developing'
  return 'casual'
})

const styleDescription = computed(() => {
  const style = tradingStyle.value
  const descriptions: Record<string, string> = {
    'Elite Trader': 'You demonstrate exceptional trading skills with high win rate, excellent risk management, and consistent activity.',
    'Consistent Performer': 'You maintain solid performance with good risk/reward ratios and regular trading activity.',
    'Developing Trader': 'You\'re building experience and showing promise. Focus on consistency and risk management.',
    'Learning Phase': 'You\'re in the early stages. Focus on learning, practicing, and building good habits.',
    'Casual Trader': 'You trade occasionally. Consider increasing activity for better skill development.'
  }
  return descriptions[style] || ''
})

const styleTraits = computed(() => {
  if (!props.stats) return []
  const traits: string[] = []
  
  if (props.stats.winRate >= 65) traits.push('High Win Rate')
  if (props.stats.averageRiskReward >= 2) traits.push('Good R:R')
  if (props.stats.totalSignals >= 50) traits.push('Active')
  if (props.stats.currentStreak >= 3) traits.push('On Fire')
  if (Math.abs(props.stats.buyWinRate - props.stats.sellWinRate) < 10) traits.push('Versatile')
  
  return traits
})

// Performance Score
const winRateScore = computed(() => {
  if (!props.stats) return 0
  return Math.min(25, Math.round((props.stats.winRate / 100) * 25))
})

const rrScore = computed(() => {
  if (!props.stats) return 0
  return Math.min(25, Math.round((props.stats.averageRiskReward / 3) * 25))
})

const consistencyScore = computed(() => {
  if (!props.stats) return 0
  const streakPenalty = Math.abs(props.stats.currentStreak) < 0 ? 5 : 0
  const lossRatio = props.stats.losingSignals / Math.max(1, props.stats.closedSignals)
  return Math.max(0, 25 - Math.round(lossRatio * 25) - streakPenalty)
})

const activityScore = computed(() => {
  if (!props.stats) return 0
  return Math.min(25, Math.round((props.stats.totalSignals / 100) * 25))
})

const performanceScore = computed(() => {
  return winRateScore.value + rrScore.value + consistencyScore.value + activityScore.value
})

const scoreColor = computed(() => {
  const score = performanceScore.value
  if (score >= 80) return '#10b981'
  if (score >= 60) return '#3b82f6'
  if (score >= 40) return '#f59e0b'
  return '#ef4444'
})
</script>

<style scoped>
.ai-insights-card {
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
  animation: sparkle 2s infinite;
}

@keyframes sparkle {
  0%, 100% { opacity: 1; }
  50% { opacity: 0.6; }
}

.insights-content {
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

.insights-sections {
  display: flex;
  flex-direction: column;
  gap: 1.5rem;
}

/* Insight Section */
.insight-section {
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
  font-size: 1.125rem;
  font-weight: 700;
}

.insight-section.strengths .section-title {
  color: #10b981;
}

.insight-section.improvements .section-title {
  color: #f59e0b;
}

.insight-section.recommendations .section-title {
  color: #3b82f6;
}

.insights-list {
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
}

.insight-item {
  display: flex;
  align-items: flex-start;
  gap: 0.75rem;
  padding: 0.875rem;
  background: #1a1a1a;
  border-radius: 8px;
  border-left: 3px solid;
}

.insight-item.success {
  border-color: #10b981;
}

.insight-item.warning {
  border-color: #f59e0b;
}

.insight-item.info {
  border-color: #3b82f6;
}

.insight-item i {
  margin-top: 0.125rem;
  flex-shrink: 0;
}

.insight-item.success i {
  color: #10b981;
}

.insight-item.warning i {
  color: #f59e0b;
}

.insight-item.info i {
  color: #3b82f6;
}

.rec-number {
  width: 24px;
  height: 24px;
  border-radius: 50%;
  background: #3b82f6;
  color: #fff;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 0.875rem;
  font-weight: 700;
  flex-shrink: 0;
}

.insight-item p {
  color: #d1d5db;
  font-size: 0.875rem;
  line-height: 1.6;
  margin: 0;
}

.no-insights {
  padding: 1.5rem;
  text-align: center;
  color: #6b7280;
  font-style: italic;
}

.no-insights.success {
  color: #10b981;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 0.5rem;
}

/* Trading Style Box */
.trading-style-box {
  background: linear-gradient(135deg, rgba(139, 92, 246, 0.1) 0%, rgba(59, 130, 246, 0.05) 100%);
  border: 2px solid rgba(139, 92, 246, 0.3);
  border-radius: 12px;
  padding: 1.5rem;
}

.style-header {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  margin-bottom: 1.25rem;
  font-size: 1.125rem;
  font-weight: 700;
  color: #8b5cf6;
}

.style-content {
  display: flex;
  flex-direction: column;
  gap: 1rem;
  align-items: center;
  text-align: center;
}

.style-badge {
  padding: 0.75rem 1.5rem;
  border-radius: 25px;
  font-size: 1.25rem;
  font-weight: 700;
  border: 2px solid;
}

.style-badge.elite {
  background: linear-gradient(135deg, #10b981 0%, #059669 100%);
  border-color: #10b981;
  color: #fff;
}

.style-badge.consistent {
  background: linear-gradient(135deg, #3b82f6 0%, #2563eb 100%);
  border-color: #3b82f6;
  color: #fff;
}

.style-badge.developing {
  background: linear-gradient(135deg, #f59e0b 0%, #d97706 100%);
  border-color: #f59e0b;
  color: #fff;
}

.style-badge.casual {
  background: #2a2a2a;
  border-color: #6b7280;
  color: #9ca3af;
}

.style-description {
  color: #d1d5db;
  font-size: 0.875rem;
  line-height: 1.6;
  max-width: 500px;
}

.style-traits {
  display: flex;
  flex-wrap: wrap;
  gap: 0.5rem;
  justify-content: center;
}

.trait-tag {
  padding: 0.375rem 0.875rem;
  background: rgba(139, 92, 246, 0.2);
  border: 1px solid rgba(139, 92, 246, 0.3);
  border-radius: 15px;
  color: #a78bfa;
  font-size: 0.75rem;
  font-weight: 600;
}

/* Performance Score Box */
.performance-score-box {
  background: #0a0a0a;
  border: 2px solid #2a2a2a;
  border-radius: 12px;
  padding: 1.5rem;
}

.score-header {
  text-align: center;
  margin-bottom: 1.5rem;
  font-size: 1.125rem;
  font-weight: 700;
  color: #fff;
}

.score-visual {
  display: flex;
  gap: 2rem;
  align-items: center;
}

.score-circle {
  width: 150px;
  height: 150px;
  border-radius: 50%;
  border: 8px solid;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
}

.score-value {
  font-size: 3rem;
  font-weight: 700;
}

.score-label {
  color: #6b7280;
  font-size: 1rem;
}

.score-breakdown {
  flex: 1;
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
}

.score-item {
  display: flex;
  align-items: center;
  gap: 0.75rem;
}

.item-label {
  min-width: 100px;
  color: #9ca3af;
  font-size: 0.875rem;
  font-weight: 500;
}

.item-bar {
  flex: 1;
  height: 8px;
  background: #1a1a1a;
  border-radius: 4px;
  overflow: hidden;
}

.item-fill {
  height: 100%;
  transition: width 0.8s ease;
}

.item-value {
  min-width: 50px;
  text-align: right;
  color: #fff;
  font-size: 0.875rem;
  font-weight: 600;
  font-family: 'Courier New', monospace;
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
  .score-visual {
    flex-direction: column;
  }
  
  .style-content {
    align-items: stretch;
    text-align: left;
  }
  
  .style-traits {
    justify-content: flex-start;
  }
}
</style>