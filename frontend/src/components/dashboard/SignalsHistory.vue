<template>
  <Card class="signals-history-card">
    <template #header>
      <div class="section-header">
        <h3>
          <i class="pi pi-list"></i>
          Signals History
        </h3>
        <div class="header-actions">
          <Button
            :label="filterLabel"
            icon="pi pi-filter"
            text
            size="small"
            @click="toggleFilter"
          />
        </div>
      </div>
    </template>
    
    <template #content>
      <div class="history-content">
        <!-- Filters -->
        <div v-if="showFilters" class="filters-bar">
          <div class="filter-group">
            <label>Status:</label>
            <Dropdown
              v-model="selectedStatus"
              :options="statusOptions"
              optionLabel="label"
              optionValue="value"
              placeholder="All"
            />
          </div>
          
          <div class="filter-group">
            <label>Symbol:</label>
            <Dropdown
              v-model="selectedSymbol"
              :options="symbolOptions"
              optionLabel="label"
              optionValue="value"
              placeholder="All"
            />
          </div>
          
          <div class="filter-group">
            <label>Type:</label>
            <Dropdown
              v-model="selectedType"
              :options="typeOptions"
              optionLabel="label"
              optionValue="value"
              placeholder="All"
            />
          </div>
          
          <Button
            label="Reset"
            icon="pi pi-times"
            text
            size="small"
            @click="resetFilters"
          />
        </div>
        
        <!-- Table -->
        <DataTable
          :value="filteredSignals"
          :paginator="true"
          :rows="10"
          :rowsPerPageOptions="[10, 25, 50]"
          paginatorTemplate="FirstPageLink PrevPageLink PageLinks NextPageLink LastPageLink RowsPerPageDropdown"
          :loading="loading"
          sortMode="multiple"
          removableSort
          class="history-table"
        >
          <template #empty>
            <div class="empty-message">
              <i class="pi pi-inbox"></i>
              <p>No signals found</p>
            </div>
          </template>
          
          <Column field="createdAt" header="Date" sortable>
            <template #body="{ data }">
              <div class="date-cell">
                <span class="date-main">{{ formatDate(data.createdAt) }}</span>
                <span class="date-time">{{ formatTime(data.createdAt) }}</span>
              </div>
            </template>
          </Column>
          
          <Column field="symbol" header="Symbol" sortable>
            <template #body="{ data }">
              <Tag :value="data.symbol" severity="info" />
            </template>
          </Column>
          
          <Column field="type" header="Type" sortable>
            <template #body="{ data }">
              <Tag
                :value="data.type"
                :severity="data.type === 'BUY' ? 'success' : 'danger'"
              />
            </template>
          </Column>
          
          <Column field="entryPrice" header="Entry" sortable>
            <template #body="{ data }">
              <span class="price-value">{{ data.entryPrice }}</span>
            </template>
          </Column>
          
          <Column field="takeProfit" header="TP" sortable>
            <template #body="{ data }">
              <span class="price-value tp">{{ data.takeProfit }}</span>
            </template>
          </Column>
          
          <Column field="stopLoss" header="SL" sortable>
            <template #body="{ data }">
              <span class="price-value sl">{{ data.stopLoss }}</span>
            </template>
          </Column>
          
          <Column field="status" header="Status" sortable>
            <template #body="{ data }">
              <Tag
                :value="getStatusLabel(data.status)"
                :severity="getStatusSeverity(data.status)"
              />
            </template>
          </Column>
          
          <Column field="profitLossPoints" header="P/L" sortable>
            <template #body="{ data }">
              <span
                v-if="data.profitLossPoints !== undefined && data.profitLossPoints !== null"
                class="pl-value"
                :class="data.profitLossPoints >= 0 ? 'positive' : 'negative'"
              >
                {{ data.profitLossPoints >= 0 ? '+' : '' }}{{ data.profitLossPoints.toFixed(2) }}
              </span>
              <span v-else class="pl-value na">-</span>
            </template>
          </Column>
          
          <Column field="holdTimeMinutes" header="Duration" sortable>
            <template #body="{ data }">
              <span v-if="data.holdTimeMinutes" class="duration-value">
                {{ formatDuration(data.holdTimeMinutes) }}
              </span>
              <span v-else class="duration-value na">-</span>
            </template>
          </Column>
          
          <Column field="closedAt" header="Closed At" sortable>
            <template #body="{ data }">
              <div v-if="data.closedAt" class="date-cell">
                <span class="date-main">{{ formatDate(data.closedAt) }}</span>
                <span class="date-time">{{ formatTime(data.closedAt) }}</span>
              </div>
              <span v-else class="date-cell na">-</span>
            </template>
          </Column>
        </DataTable>
        
        <!-- Summary Stats -->
        <div class="summary-stats">
          <div class="summary-item">
            <span class="summary-label">Total Signals:</span>
            <span class="summary-value">{{ filteredSignals.length }}</span>
          </div>
          <div class="summary-item">
            <span class="summary-label">Wins:</span>
            <span class="summary-value positive">{{ winsCount }}</span>
          </div>
          <div class="summary-item">
            <span class="summary-label">Losses:</span>
            <span class="summary-value negative">{{ lossesCount }}</span>
          </div>
          <div class="summary-item">
            <span class="summary-label">Win Rate:</span>
            <span class="summary-value" :class="winRateClass">{{ winRateFormatted }}</span>
          </div>
          <div class="summary-item">
            <span class="summary-label">Total P/L:</span>
            <span class="summary-value" :class="totalPlClass">{{ totalPlFormatted }}</span>
          </div>
        </div>
      </div>
    </template>
  </Card>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import Card from 'primevue/card'
import Button from 'primevue/button'
import DataTable from 'primevue/datatable'
import Column from 'primevue/column'
import Tag from 'primevue/tag'
import Dropdown from 'primevue/dropdown'
import type { Signal } from '../../types'

interface Props {
  signals: Signal[]
  loading?: boolean
}

const props = defineProps<Props>()

// Filters state
const showFilters = ref(false)
const selectedStatus = ref<string | null>(null)
const selectedSymbol = ref<string | null>(null)
const selectedType = ref<string | null>(null)

// Filter options
const statusOptions = [
  { label: 'All', value: null },
  { label: 'TP Hit', value: 'TP_HIT' },
  { label: 'SL Hit', value: 'SL_HIT' },
  { label: 'Active', value: 'ACTIVE' },
  { label: 'Pending', value: 'PENDING' }
]

const symbolOptions = computed(() => {
  const symbols = [...new Set(props.signals.map(s => s.symbol))]
  return [
    { label: 'All', value: null },
    ...symbols.map(s => ({ label: s, value: s }))
  ]
})

const typeOptions = [
  { label: 'All', value: null },
  { label: 'BUY', value: 'BUY' },
  { label: 'SELL', value: 'SELL' }
]

const filterLabel = computed(() => {
  const activeFilters = [selectedStatus.value, selectedSymbol.value, selectedType.value].filter(Boolean).length
  return activeFilters > 0 ? `Filters (${activeFilters})` : 'Filters'
})

// Filtered signals
const filteredSignals = computed(() => {
  let filtered = [...props.signals]
  
  if (selectedStatus.value) {
    filtered = filtered.filter(s => s.status === selectedStatus.value)
  }
  
  if (selectedSymbol.value) {
    filtered = filtered.filter(s => s.symbol === selectedSymbol.value)
  }
  
  if (selectedType.value) {
    filtered = filtered.filter(s => s.type === selectedType.value)
  }
  
  // Sort by most recent first
  return filtered.sort((a, b) => {
    const dateA = new Date(a.closedAt || a.createdAt).getTime()
    const dateB = new Date(b.closedAt || b.createdAt).getTime()
    return dateB - dateA
  })
})

// Summary stats
const winsCount = computed(() => {
  return filteredSignals.value.filter(s => s.status === 'TP_HIT').length
})

const lossesCount = computed(() => {
  return filteredSignals.value.filter(s => s.status === 'SL_HIT').length
})

const winRateFormatted = computed(() => {
  const total = winsCount.value + lossesCount.value
  if (total === 0) return '0.0%'
  const rate = (winsCount.value / total) * 100
  return `${rate.toFixed(1)}%`
})

const winRateClass = computed(() => {
  const total = winsCount.value + lossesCount.value
  if (total === 0) return ''
  const rate = (winsCount.value / total) * 100
  if (rate >= 70) return 'excellent'
  if (rate >= 60) return 'good'
  if (rate >= 50) return 'average'
  return 'poor'
})

const totalPlFormatted = computed(() => {
  const total = filteredSignals.value.reduce((sum, s) => {
    return sum + (s.profitLossPoints || 0)
  }, 0)
  const sign = total >= 0 ? '+' : ''
  return `${sign}${total.toFixed(2)} pts`
})

const totalPlClass = computed(() => {
  const total = filteredSignals.value.reduce((sum, s) => sum + (s.profitLossPoints || 0), 0)
  return total >= 0 ? 'positive' : 'negative'
})

// Methods
function toggleFilter() {
  showFilters.value = !showFilters.value
}

function resetFilters() {
  selectedStatus.value = null
  selectedSymbol.value = null
  selectedType.value = null
}

function formatDate(dateString: string): string {
  const date = new Date(dateString)
  return date.toLocaleDateString('en-US', { month: 'short', day: 'numeric', year: 'numeric' })
}

function formatTime(dateString: string): string {
  const date = new Date(dateString)
  return date.toLocaleTimeString('en-US', { hour: '2-digit', minute: '2-digit' })
}

function formatDuration(minutes: number): string {
  if (minutes < 60) return `${minutes}m`
  
  const hours = Math.floor(minutes / 60)
  const mins = minutes % 60
  
  if (hours < 24) {
    return mins > 0 ? `${hours}h ${mins}m` : `${hours}h`
  }
  
  const days = Math.floor(hours / 24)
  const remainingHours = hours % 24
  return remainingHours > 0 ? `${days}d ${remainingHours}h` : `${days}d`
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
.signals-history-card {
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

.history-content {
  padding: 1.5rem;
}

/* Filters */
.filters-bar {
  display: flex;
  gap: 1rem;
  align-items: flex-end;
  padding: 1rem;
  background: #0a0a0a;
  border: 1px solid #2a2a2a;
  border-radius: 8px;
  margin-bottom: 1.5rem;
  flex-wrap: wrap;
}

.filter-group {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
  min-width: 150px;
}

.filter-group label {
  color: #9ca3af;
  font-size: 0.875rem;
  font-weight: 500;
}

/* Table */
.history-table {
  margin-bottom: 1.5rem;
}

.empty-message {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 3rem;
  color: #9ca3af;
}

.empty-message i {
  font-size: 3rem;
  margin-bottom: 1rem;
  color: #6b7280;
}

.date-cell {
  display: flex;
  flex-direction: column;
  gap: 0.125rem;
}

.date-main {
  color: #fff;
  font-size: 0.875rem;
  font-weight: 500;
}

.date-time {
  color: #6b7280;
  font-size: 0.75rem;
}

.date-cell.na {
  color: #6b7280;
}

.price-value {
  font-family: 'Courier New', monospace;
  font-weight: 600;
  color: #fff;
}

.price-value.tp {
  color: #10b981;
}

.price-value.sl {
  color: #ef4444;
}

.pl-value {
  font-family: 'Courier New', monospace;
  font-weight: 700;
  font-size: 0.875rem;
}

.pl-value.positive {
  color: #10b981;
}

.pl-value.negative {
  color: #ef4444;
}

.pl-value.na {
  color: #6b7280;
}

.duration-value {
  color: #9ca3af;
  font-size: 0.875rem;
}

.duration-value.na {
  color: #6b7280;
}

/* Summary Stats */
.summary-stats {
  display: flex;
  justify-content: space-around;
  gap: 1rem;
  padding: 1.25rem;
  background: linear-gradient(135deg, rgba(102, 126, 234, 0.05) 0%, #0a0a0a 100%);
  border: 1px solid #2a2a2a;
  border-radius: 8px;
  flex-wrap: wrap;
}

.summary-item {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 0.5rem;
}

.summary-label {
  color: #9ca3af;
  font-size: 0.875rem;
  font-weight: 500;
  text-transform: uppercase;
  letter-spacing: 0.05em;
}

.summary-value {
  color: #fff;
  font-size: 1.5rem;
  font-weight: 700;
  font-family: 'Courier New', monospace;
}

.summary-value.positive {
  color: #10b981;
}

.summary-value.negative {
  color: #ef4444;
}

.summary-value.excellent {
  color: #10b981;
}

.summary-value.good {
  color: #3b82f6;
}

.summary-value.average {
  color: #f59e0b;
}

.summary-value.poor {
  color: #ef4444;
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

/* DataTable Custom Styling */
:deep(.p-datatable) {
  background: #0a0a0a;
  color: #fff;
}

:deep(.p-datatable .p-datatable-header) {
  background: #1a1a1a;
  border-color: #2a2a2a;
}

:deep(.p-datatable .p-datatable-thead > tr > th) {
  background: #1a1a1a;
  color: #9ca3af;
  border-color: #2a2a2a;
  font-weight: 600;
  text-transform: uppercase;
  font-size: 0.75rem;
  letter-spacing: 0.05em;
}

:deep(.p-datatable .p-datatable-tbody > tr) {
  background: #0a0a0a;
  color: #fff;
  border-color: #2a2a2a;
}

:deep(.p-datatable .p-datatable-tbody > tr:hover) {
  background: #1a1a1a;
}

:deep(.p-paginator) {
  background: #1a1a1a;
  color: #fff;
  border-color: #2a2a2a;
  padding: 1rem;
}

:deep(.p-paginator .p-paginator-pages .p-paginator-page) {
  color: #9ca3af;
}

:deep(.p-paginator .p-paginator-pages .p-paginator-page.p-highlight) {
  background: #667eea;
  color: #fff;
}

:deep(.p-dropdown) {
  background: #1a1a1a;
  border-color: #2a2a2a;
  color: #fff;
}

:deep(.p-dropdown:hover) {
  border-color: #667eea;
}

:deep(.p-dropdown-panel) {
  background: #1a1a1a;
  border-color: #2a2a2a;
}

:deep(.p-dropdown-items .p-dropdown-item) {
  color: #fff;
}

:deep(.p-dropdown-items .p-dropdown-item:hover) {
  background: #2a2a2a;
}

/* Responsive */
@media (max-width: 768px) {
  .filters-bar {
    flex-direction: column;
  }
  
  .filter-group {
    width: 100%;
  }
  
  .summary-stats {
    flex-direction: column;
  }
}
</style>