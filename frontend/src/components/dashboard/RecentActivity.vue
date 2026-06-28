<template>
  <Card class="recent-activity-card">
    <template #header>
      <div class="section-header">
        <h3>
          <i class="pi pi-history"></i>
          Recent Activity
        </h3>
        <span class="period-badge">Last 7 days</span>
      </div>
    </template>
    
    <template #content>
      <div class="activity-content">
        <div v-if="loading" class="loading-state">
          <ProgressSpinner />
        </div>
        
        <div v-else-if="groupedActivity.length === 0" class="empty-state">
          <i class="pi pi-inbox"></i>
          <p>No recent activity</p>
        </div>
        
        <div v-else class="activity-timeline">
          <div
            v-for="group in groupedActivity"
            :key="group.date"
            class="activity-day"
          >
            <div class="day-header">
              <span class="day-label">{{ group.dateLabel }}</span>
              <span class="day-count">{{ group.signals.length }} signal(s)</span>
            </div>
            
            <div class="day-signals">
              <div
                v-for="signal in group.signals"
                :key="signal.id"
                class="activity-item"
                :class="getActivityClass(signal.status)"
              >
                <div class="activity-icon" :class="getIconClass(signal.status)">
                  <i :class="getIcon(signal.status)"></i>
                </div>
                
                <div class="activity-content-wrapper">
                  <div class="activity-main">
                    <div class="activity-tags">
                      <Tag :value="signal.symbol" severity="info" size="small" />
                      <Tag
                        :value="signal.type"
                        :severity="signal.type === 'BUY' ? 'success' : 'danger'"
                        size="small"
                      />
                    </div>
                    
                    <div class="activity-status">
                      <Tag
                        :value="getStatusLabel(signal.status)"
                        :severity="getStatusSeverity(signal.status)"
                        size="small"
                      />
                    </div>
                  </div>
                  
                  <div class="activity-details">
                    <div class="detail-item">
                      <span class="detail-label">Entry:</span>
                      <span class="detail-value">{{ signal.entryPrice }}</span>
                    </div>
                    
                    <div v-if="signal.status === 'TP_HIT' || signal.status === 'SL_HIT'" class="detail-item">
                      <span class="detail-label">Result:</span>
                      <span
                        class="detail-value result"
                        :class="signal.profitLossPoints !== undefined && signal.profitLossPoints >= 0 ? 'positive' : 'negative'"
                      >
                        {{ formatProfitLoss(signal.profitLossPoints) }}
                      </span>
                    </div>
                    
                    <div v-if="signal.holdTimeMinutes" class="detail-item">
                      <span class="detail-label">Duration:</span>
                      <span class="detail-value">{{ formatDuration(signal.holdTimeMinutes) }}</span>
                    </div>
                  </div>
                  
                  <div class="activity-time">
                    <i class="pi pi-clock"></i>
                    <span>{{ formatTime(signal.closedAt || signal.activatedAt || signal.createdAt) }}</span>
                  </div>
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
import Tag from 'primevue/tag'
import ProgressSpinner from 'primevue/progressspinner'
import type { Signal } from '../../types'

interface Props {
  recentSignals: Signal[]
  loading?: boolean
}

const props = defineProps<Props>()

interface ActivityGroup {
  date: string
  dateLabel: string
  signals: Signal[]
}

// Group signals by day
const groupedActivity = computed(() => {
  const groups: Record<string, Signal[]> = {}
  
  props.recentSignals.forEach(signal => {
    const date = signal.closedAt || signal.activatedAt || signal.createdAt
    const dateKey = new Date(date).toDateString()
    
    if (!groups[dateKey]) {
      groups[dateKey] = []
    }
    groups[dateKey].push(signal)
  })
  
  // Convert to array and sort by date (most recent first)
  const result: ActivityGroup[] = Object.entries(groups).map(([dateKey, signals]) => ({
    date: dateKey,
    dateLabel: formatDateLabel(dateKey),
    signals: signals.sort((a, b) => {
      const dateA = new Date(a.closedAt || a.activatedAt || a.createdAt).getTime()
      const dateB = new Date(b.closedAt || b.activatedAt || b.createdAt).getTime()
      return dateB - dateA
    })
  }))
  
  return result.sort((a, b) => new Date(b.date).getTime() - new Date(a.date).getTime())
})

// Format date label (Today, Yesterday, etc.)
function formatDateLabel(dateKey: string): string {
  const date = new Date(dateKey)
  const today = new Date()
  const yesterday = new Date(today)
  yesterday.setDate(yesterday.getDate() - 1)
  
  if (date.toDateString() === today.toDateString()) {
    return 'Today'
  }
  
  if (date.toDateString() === yesterday.toDateString()) {
    return 'Yesterday'
  }
  
  return date.toLocaleDateString('en-US', { month: 'short', day: 'numeric' })
}

// Format time
function formatTime(dateString: string): string {
  const date = new Date(dateString)
  return date.toLocaleTimeString('en-US', { hour: '2-digit', minute: '2-digit' })
}

// Format duration
function formatDuration(minutes: number): string {
  if (minutes < 60) {
    return `${minutes}m`
  }
  
  const hours = Math.floor(minutes / 60)
  const mins = minutes % 60
  
  if (hours < 24) {
    return mins > 0 ? `${hours}h ${mins}m` : `${hours}h`
  }
  
  const days = Math.floor(hours / 24)
  const remainingHours = hours % 24
  return remainingHours > 0 ? `${days}d ${remainingHours}h` : `${days}d`
}

// Format P/L
function formatProfitLoss(pl: number | undefined): string {
  if (pl === undefined || pl === null) return 'N/A'
  const sign = pl >= 0 ? '+' : ''
  return `${sign}${pl.toFixed(2)} pts`
}

// Activity classes
function getActivityClass(status: string): string {
  switch (status) {
    case 'TP_HIT': return 'success'
    case 'SL_HIT': return 'loss'
    case 'ACTIVE': return 'active'
    case 'PENDING': return 'pending'
    default: return ''
  }
}

function getIconClass(status: string): string {
  switch (status) {
    case 'TP_HIT': return 'success'
    case 'SL_HIT': return 'loss'
    case 'ACTIVE': return 'active'
    case 'PENDING': return 'pending'
    default: return ''
  }
}

function getIcon(status: string): string {
  switch (status) {
    case 'TP_HIT': return 'pi pi-check-circle'
    case 'SL_HIT': return 'pi pi-times-circle'
    case 'ACTIVE': return 'pi pi-play-circle'
    case 'PENDING': return 'pi pi-clock'
    default: return 'pi pi-circle'
  }
}

function getStatusLabel(status: string): string {
  switch (status) {
    case 'TP_HIT': return '✓ Win'
    case 'SL_HIT': return '✗ Loss'
    case 'ACTIVE': return 'Active'
    case 'PENDING': return 'Pending'
    default: return status
  }
}

function getStatusSeverity(status: string): 'success' | 'danger' | 'info' | 'warning' {
  switch (status) {
    case 'TP_HIT': return 'success'
    case 'SL_HIT': return 'danger'
    case 'ACTIVE': return 'info'
    case 'PENDING': return 'warning'
    default: return 'info'
  }
}
</script>

<style scoped>
.recent-activity-card {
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

.period-badge {
  padding: 0.375rem 0.875rem;
  background: rgba(102, 126, 234, 0.1);
  border: 1px solid rgba(102, 126, 234, 0.2);
  border-radius: 15px;
  color: #667eea;
  font-size: 0.75rem;
  font-weight: 600;
}

.activity-content {
  padding: 1.5rem;
  max-height: 600px;
  overflow-y: auto;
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

.activity-timeline {
  display: flex;
  flex-direction: column;
  gap: 1.5rem;
}

.activity-day {
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
}

.day-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding-bottom: 0.5rem;
  border-bottom: 2px solid #2a2a2a;
}

.day-label {
  font-size: 1rem;
  font-weight: 700;
  color: #fff;
}

.day-count {
  font-size: 0.875rem;
  color: #9ca3af;
}

.day-signals {
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
  padding-left: 1rem;
  border-left: 2px solid #2a2a2a;
}

.activity-item {
  display: flex;
  gap: 1rem;
  padding: 1rem;
  background: #0a0a0a;
  border: 1px solid #2a2a2a;
  border-radius: 10px;
  transition: all 0.2s ease;
  position: relative;
}

.activity-item:hover {
  border-color: #667eea;
  transform: translateX(4px);
}

.activity-item.success {
  border-left: 3px solid #10b981;
}

.activity-item.loss {
  border-left: 3px solid #ef4444;
}

.activity-item.active {
  border-left: 3px solid #3b82f6;
}

.activity-item.pending {
  border-left: 3px solid #f59e0b;
}

.activity-icon {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
}

.activity-icon.success {
  background: rgba(16, 185, 129, 0.1);
  color: #10b981;
}

.activity-icon.loss {
  background: rgba(239, 68, 68, 0.1);
  color: #ef4444;
}

.activity-icon.active {
  background: rgba(59, 130, 246, 0.1);
  color: #3b82f6;
}

.activity-icon.pending {
  background: rgba(245, 158, 11, 0.1);
  color: #f59e0b;
}

.activity-icon i {
  font-size: 1.25rem;
}

.activity-content-wrapper {
  flex: 1;
  display: flex;
  flex-direction: column;
  gap: 0.75rem;
}

.activity-main {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 1rem;
}

.activity-tags {
  display: flex;
  gap: 0.5rem;
}

.activity-details {
  display: flex;
  gap: 1.5rem;
  flex-wrap: wrap;
}

.detail-item {
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.detail-label {
  color: #9ca3af;
  font-size: 0.875rem;
}

.detail-value {
  color: #fff;
  font-size: 0.875rem;
  font-weight: 600;
  font-family: 'Courier New', monospace;
}

.detail-value.result {
  font-size: 1rem;
  font-weight: 700;
}

.detail-value.result.positive {
  color: #10b981;
}

.detail-value.result.negative {
  color: #ef4444;
}

.activity-time {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  color: #6b7280;
  font-size: 0.75rem;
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

/* Scrollbar */
.activity-content::-webkit-scrollbar {
  width: 6px;
}

.activity-content::-webkit-scrollbar-track {
  background: #1a1a1a;
}

.activity-content::-webkit-scrollbar-thumb {
  background: #2a2a2a;
  border-radius: 3px;
}

.activity-content::-webkit-scrollbar-thumb:hover {
  background: #3a3a3a;
}

/* Responsive */
@media (max-width: 768px) {
  .activity-main {
    flex-direction: column;
    align-items: flex-start;
  }
  
  .activity-details {
    flex-direction: column;
    gap: 0.5rem;
  }
}
</style>