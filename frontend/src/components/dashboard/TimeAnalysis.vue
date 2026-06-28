<template>
  <Card class="time-analysis-card">
    <template #header>
      <div class="section-header">
        <h3>
          <i class="pi pi-clock"></i>
          Best Trading Times
        </h3>
      </div>
    </template>
    
    <template #content>
      <div class="time-content">
        <div v-if="loading" class="loading-state">
          <ProgressSpinner />
        </div>
        
        <div v-else-if="timeAnalysis.length === 0" class="empty-state">
          <i class="pi pi-clock"></i>
          <p>No time data available</p>
        </div>
        
        <div v-else class="time-slots">
          <div
            v-for="slot in timeAnalysis"
            :key="slot.timeSlot"
            class="time-slot-card"
            :class="getSlotClass(slot.winRate)"
          >
            <div class="slot-header">
              <div class="slot-time">
                <i class="pi pi-clock"></i>
                <span>{{ slot.timeSlot }}</span>
              </div>
              <div class="slot-badge" :class="getBadgeClass(slot.winRate)">
                {{ getSlotLabel(slot.winRate) }}
              </div>
            </div>
            
            <div class="slot-stats">
              <div class="stat-item">
                <span class="stat-label">Signals</span>
                <span class="stat-value">{{ slot.signals }}</span>
              </div>
              
              <div class="stat-item">
                <span class="stat-label">Win Rate</span>
                <span class="stat-value" :class="getWinRateClass(slot.winRate)">
                  {{ slot.winRate }}%
                </span>
              </div>
              
              <div class="stat-item">
                <span class="stat-label">Best Day</span>
                <span class="stat-value">{{ slot.bestDay }}</span>
              </div>
            </div>
            
            <!-- Progress Bar -->
            <div class="progress-container">
              <div
                class="progress-bar"
                :style="{
                  width: `${slot.winRate}%`,
                  backgroundColor: getProgressColor(slot.winRate)
                }"
              >
                <span v-if="slot.winRate >= 30" class="progress-text">
                  {{ slot.winRate }}%
                </span>
              </div>
            </div>
            
            <!-- Fire icon for hot slots -->
            <div v-if="slot.winRate >= 75" class="hot-indicator">
              <i class="pi pi-fire"></i>
              <span>Hot Time!</span>
            </div>
          </div>
          
          <!-- Insights -->
          <div class="insights-box">
            <div class="insight-header">
              <i class="pi pi-lightbulb"></i>
              <span>Insights</span>
            </div>
            <div class="insight-content">
              <p v-if="bestTimeSlot">
                <i class="pi pi-check-circle"></i>
                You perform best during <strong>{{ bestTimeSlot.timeSlot }}</strong> 
                with a {{ bestTimeSlot.winRate }}% win rate.
              </p>
              <p v-if="worstTimeSlot && worstTimeSlot.winRate < 50">
                <i class="pi pi-exclamation-triangle"></i>
                Consider avoiding <strong>{{ worstTimeSlot.timeSlot }}</strong> 
                ({{ worstTimeSlot.winRate }}% win rate).
              </p>
              <p v-if="!bestTimeSlot">
                <i class="pi pi-info-circle"></i>
                Trade more to get personalized insights.
              </p>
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
import type { TimeSlotPerformance } from '../../services/analyticsService'

interface Props {
  timeAnalysis: TimeSlotPerformance[]
  loading?: boolean
}

const props = defineProps<Props>()

// Best and worst time slots
const bestTimeSlot = computed(() => {
  if (props.timeAnalysis.length === 0) return null
  return [...props.timeAnalysis].sort((a, b) => b.winRate - a.winRate)[0]
})

const worstTimeSlot = computed(() => {
  if (props.timeAnalysis.length === 0) return null
  return [...props.timeAnalysis].sort((a, b) => a.winRate - b.winRate)[0]
})

// Styling helpers
function getSlotClass(winRate: number): string {
  if (winRate >= 75) return 'slot-hot'
  if (winRate >= 60) return 'slot-good'
  if (winRate >= 50) return 'slot-average'
  return 'slot-poor'
}

function getBadgeClass(winRate: number): string {
  if (winRate >= 75) return 'badge-hot'
  if (winRate >= 60) return 'badge-good'
  if (winRate >= 50) return 'badge-average'
  return 'badge-poor'
}

function getSlotLabel(winRate: number): string {
  if (winRate >= 75) return '🔥 Hot'
  if (winRate >= 60) return '✓ Good'
  if (winRate >= 50) return '~ Average'
  return '⚠ Avoid'
}

function getWinRateClass(winRate: number): string {
  if (winRate >= 70) return 'excellent'
  if (winRate >= 60) return 'good'
  if (winRate >= 50) return 'average'
  return 'poor'
}

function getProgressColor(winRate: number): string {
  if (winRate >= 75) return '#f59e0b'
  if (winRate >= 60) return '#10b981'
  if (winRate >= 50) return '#3b82f6'
  return '#ef4444'
}
</script>

<style scoped>
.time-analysis-card {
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

.time-content {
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

.time-slots {
  display: flex;
  flex-direction: column;
  gap: 1rem;
}

.time-slot-card {
  background: #0a0a0a;
  border: 2px solid #2a2a2a;
  border-radius: 12px;
  padding: 1.25rem;
  transition: all 0.3s ease;
  position: relative;
  overflow: hidden;
}

.time-slot-card:hover {
  transform: translateX(4px);
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.3);
}

.time-slot-card.slot-hot {
  border-color: rgba(245, 158, 11, 0.4);
  background: linear-gradient(135deg, rgba(245, 158, 11, 0.05) 0%, #0a0a0a 100%);
}

.time-slot-card.slot-good {
  border-color: rgba(16, 185, 129, 0.3);
}

.time-slot-card.slot-average {
  border-color: rgba(59, 130, 246, 0.3);
}

.time-slot-card.slot-poor {
  border-color: rgba(239, 68, 68, 0.3);
}

.slot-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 1rem;
}

.slot-time {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  font-size: 1.125rem;
  font-weight: 700;
  color: #fff;
}

.slot-time i {
  color: #667eea;
}

.slot-badge {
  padding: 0.375rem 0.875rem;
  border-radius: 20px;
  font-size: 0.875rem;
  font-weight: 600;
}

.badge-hot {
  background: rgba(245, 158, 11, 0.2);
  color: #f59e0b;
}

.badge-good {
  background: rgba(16, 185, 129, 0.2);
  color: #10b981;
}

.badge-average {
  background: rgba(59, 130, 246, 0.2);
  color: #3b82f6;
}

.badge-poor {
  background: rgba(239, 68, 68, 0.2);
  color: #ef4444;
}

.slot-stats {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 1rem;
  margin-bottom: 1rem;
}

.stat-item {
  display: flex;
  flex-direction: column;
  gap: 0.25rem;
}

.stat-label {
  color: #9ca3af;
  font-size: 0.75rem;
  text-transform: uppercase;
  letter-spacing: 0.05em;
}

.stat-value {
  color: #fff;
  font-size: 1.125rem;
  font-weight: 700;
  font-family: 'Courier New', monospace;
}

.excellent {
  color: #10b981;
}

.good {
  color: #3b82f6;
}

.average {
  color: #f59e0b;
}

.poor {
  color: #ef4444;
}

.progress-container {
  height: 8px;
  background: #1a1a1a;
  border-radius: 4px;
  overflow: hidden;
  position: relative;
}

.progress-bar {
  height: 100%;
  transition: width 0.8s ease;
  border-radius: 4px;
  display: flex;
  align-items: center;
  justify-content: flex-end;
  padding-right: 0.5rem;
  position: relative;
}

.progress-text {
  font-size: 0.625rem;
  font-weight: 700;
  color: #fff;
  text-shadow: 0 1px 2px rgba(0, 0, 0, 0.5);
}

.hot-indicator {
  position: absolute;
  top: 1rem;
  right: 1rem;
  display: flex;
  align-items: center;
  gap: 0.5rem;
  padding: 0.5rem 0.75rem;
  background: linear-gradient(135deg, #f59e0b 0%, #d97706 100%);
  border-radius: 20px;
  font-size: 0.75rem;
  font-weight: 700;
  color: #fff;
  animation: pulse 2s infinite;
}

@keyframes pulse {
  0%, 100% {
    opacity: 1;
  }
  50% {
    opacity: 0.8;
  }
}

.hot-indicator i {
  animation: flicker 1.5s infinite;
}

@keyframes flicker {
  0%, 100% {
    transform: scale(1);
  }
  50% {
    transform: scale(1.2);
  }
}

/* Insights Box */
.insights-box {
  background: linear-gradient(135deg, rgba(102, 126, 234, 0.1) 0%, rgba(118, 75, 162, 0.05) 100%);
  border: 1px solid rgba(102, 126, 234, 0.2);
  border-radius: 12px;
  padding: 1.25rem;
  margin-top: 1.5rem;
}

.insight-header {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  margin-bottom: 1rem;
  color: #667eea;
  font-size: 1rem;
  font-weight: 700;
}

.insight-content {
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
}

.insight-content p {
  display: flex;
  align-items: flex-start;
  gap: 0.75rem;
  color: #d1d5db;
  font-size: 0.875rem;
  line-height: 1.5;
  margin: 0;
}

.insight-content p i {
  margin-top: 0.25rem;
  flex-shrink: 0;
}

.insight-content p i.pi-check-circle {
  color: #10b981;
}

.insight-content p i.pi-exclamation-triangle {
  color: #f59e0b;
}

.insight-content p i.pi-info-circle {
  color: #3b82f6;
}

.insight-content strong {
  color: #fff;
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
  .slot-stats {
    grid-template-columns: 1fr;
    gap: 0.5rem;
  }
  
  .hot-indicator {
    position: static;
    margin-top: 1rem;
    justify-content: center;
  }
}
</style>