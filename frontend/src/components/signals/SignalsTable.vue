<template>
  <div class="signals-table-container">
    <!-- Filters Bar -->
    <div class="filters-bar">
      <div class="symbol-filters">
        <Button
          v-for="sym in symbolOptions"
          :key="sym.value"
          :label="sym.label"
          :severity="selectedSymbol === sym.value ? 'info' : 'secondary'"
          :outlined="selectedSymbol !== sym.value"
          @click="selectedSymbol = sym.value"
          size="small"
        />
        <Button
          label="All Symbols"
          :severity="selectedSymbol === null ? 'info' : 'secondary'"
          :outlined="selectedSymbol !== null"
          @click="selectedSymbol = null"
          size="small"
        />
      </div>

      <div class="status-filters">
        <Button
          v-for="status in statusOptions"
          :key="status.label"
          :label="status.label"
          :severity="selectedStatus === status.value ? 'info' : 'secondary'"
          :outlined="selectedStatus !== status.value"
          @click="selectedStatus = status.value"
          size="small"
        />
      </div>

      <Button
        icon="pi pi-refresh"
        :loading="loading"
        @click="emit('refresh')"
        severity="secondary"
        outlined
        size="small"
      />
    </div>

    <!-- Loading State -->
    <div v-if="loading && signals.length === 0" class="loading-state">
      <ProgressSpinner />
    </div>

    <!-- Empty State -->
    <div v-else-if="filteredSignals.length === 0" class="empty-state">
      <i class="pi pi-inbox"></i>
      <p>No signals found</p>
    </div>

    <!-- DataTable -->
    <DataTable
      v-else
      :value="filteredSignals"
      scrollable
      scrollHeight="calc(100vh - 200px)"
      :rowHover="true"
      class="signals-datatable"
      dataKey="id"
    >
      <!-- Date Column -->
      <Column field="createdAt" header="DATE" :sortable="true" style="min-width: 100px">
        <template #body="{ data }">
          <span class="date-cell">{{ getRelativeTime(data.id) }}</span>
        </template>
      </Column>

      <!-- Type Column -->
      <Column field="type" header="TYPE" :sortable="true" style="min-width: 80px">
        <template #body="{ data }">
          <Tag
            :value="data.type"
            :severity="data.type === 'BUY' ? 'success' : 'danger'"
            class="type-tag"
          />
        </template>
      </Column>

      <!-- Symbol Column -->
      <Column field="symbol" header="SYMBOL" :sortable="true" style="min-width: 100px">
        <template #body="{ data }">
          <Tag :value="data.symbol" severity="info" />
        </template>
      </Column>

      <!-- Entry Column -->
      <Column field="entryPrice" header="ENTRY" :sortable="true" style="min-width: 120px">
        <template #body="{ data }">
          <span class="price-cell">{{ data.entryPrice }}</span>
        </template>
      </Column>

      <!-- Take Profit Column -->
      <Column field="takeProfit" header="TP" :sortable="true" style="min-width: 120px">
        <template #body="{ data }">
          <span class="price-cell success">{{ data.takeProfit }}</span>
        </template>
      </Column>

      <!-- Stop Loss Column -->
      <Column field="stopLoss" header="SL" :sortable="true" style="min-width: 120px">
        <template #body="{ data }">
          <span class="price-cell danger">{{ data.stopLoss }}</span>
        </template>
      </Column>

      <!-- Status Column -->
      <Column field="status" header="STATUS" :sortable="true" style="min-width: 100px">
        <template #body="{ data }">
          <Tag
            :value="formatStatus(data.status)"
            :severity="getStatusSeverity(data.status)"
            :class="{ 'status-updated': isRecentlyUpdated(data.id) }"
          />
        </template>
      </Column>

      <!-- Trader Column -->
      <Column field="username" header="TRADER" :sortable="true" style="min-width: 150px">
        <template #body="{ data }">
          <div class="trader-cell" @click="emit('trader-clicked', data.userId)">
            <Avatar
              :label="data.username?.charAt(0).toUpperCase()"
              size="small"
              shape="circle"
              class="trader-avatar"
            />
            <span class="trader-username">@{{ data.username }}</span>
          </div>
        </template>
      </Column>

      <!-- Win Rate Column -->
      <Column header="WIN RATE" style="min-width: 100px">
        <template #body>
          <span class="win-rate">75%</span>
        </template>
      </Column>

      <!-- Actions Column -->
      <Column header="ACTIONS" style="min-width: 80px">
        <template #body="{ data }">
          <Button
            icon="pi pi-eye"
            text
            rounded
            severity="secondary"
            @click="emit('signal-clicked', data)"
          />
        </template>
      </Column>
    </DataTable>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, watch, onMounted, onUnmounted } from 'vue'
import DataTable from 'primevue/datatable'
import Column from 'primevue/column'
import Button from 'primevue/button'
import Tag from 'primevue/tag'
import Avatar from 'primevue/avatar'
import ProgressSpinner from 'primevue/progressspinner'
import type { Signal } from '../../types/'

interface Props {
  signals: Signal[]
  loading?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  loading: false
})

const emit = defineEmits<{
  'signal-clicked': [signal: Signal]
  'trader-clicked': [userId: string]
  'refresh': []
}>()

// Filters
const selectedSymbol = ref<string | null>(null)
const selectedStatus = ref<string | null>(null)

const symbolOptions = [
  { label: 'EUR/USD', value: 'EURUSD' },
  { label: 'BTC/USD', value: 'BTCUSD' }
]

const statusOptions = [
  { label: 'All', value: null },
  { label: 'Pending', value: 'PENDING' },
  { label: 'Active', value: 'ACTIVE' },
  { label: 'Closed', value: 'CLOSED' }
]

// Track new and updated signals
const newSignalIds = ref<Set<string>>(new Set())
const updatedSignalIds = ref<Set<string>>(new Set())
const previousSignals = ref<Map<string, Signal>>(new Map())

// Temps réel - map pour stocker les timestamps
const signalTimestamps = ref<Map<string, string>>(new Map())
const currentTime = ref(Date.now())

// Update current time every second for relative time display
let timeInterval: NodeJS.Timeout | null = null

onMounted(() => {
  // Mettre à jour le temps toutes les secondes pour l'affichage relatif
  timeInterval = setInterval(() => {
    currentTime.value = Date.now()
  }, 1000)
})

onUnmounted(() => {
  if (timeInterval) {
    clearInterval(timeInterval)
  }
})

// Watch pour détecter nouveaux signaux et changements
watch(() => props.signals, (newSignals, oldSignals) => {
  const oldIds = new Set(oldSignals?.map(s => s.id) || [])
  const newIds = new Set(newSignals.map(s => s.id))

  // Détecter nouveaux signaux
  newSignals.forEach(signal => {
    if (!oldIds.has(signal.id)) {
      // Nouveau signal
      newSignalIds.value.add(signal.id)
      signalTimestamps.value.set(signal.id, signal.createdAt)
      
      // Retirer l'animation après 3 secondes
      setTimeout(() => {
        newSignalIds.value.delete(signal.id)
      }, 3000)
    } else {
      // Signal existant - vérifier si status a changé
      const oldSignal = previousSignals.value.get(signal.id)
      if (oldSignal && oldSignal.status !== signal.status) {
        updatedSignalIds.value.add(signal.id)
        
        // Retirer l'animation après 2 secondes
        setTimeout(() => {
          updatedSignalIds.value.delete(signal.id)
        }, 2000)
      }
    }
    
    // Mettre à jour le cache
    previousSignals.value.set(signal.id, { ...signal })
  })
}, { deep: true })

// Filtered Signals
const filteredSignals = computed(() => {
  let filtered = [...props.signals]

  if (selectedSymbol.value) {
    filtered = filtered.filter(s => s.symbol === selectedSymbol.value)
  }

  if (selectedStatus.value) {
    if (selectedStatus.value === 'CLOSED') {
      filtered = filtered.filter(s => s.status === 'TP_HIT' || s.status === 'SL_HIT')
    } else {
      filtered = filtered.filter(s => s.status === selectedStatus.value)
    }
  }

  filtered.sort((a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime())

  return filtered
})

function getRelativeTime(signalId: string): string {
  const signal = props.signals.find(s => s.id === signalId)
  if (!signal) return ''
  
  const date = new Date(signal.createdAt)
  const diffInSeconds = Math.floor((currentTime.value - date.getTime()) / 1000)

  if (diffInSeconds < 60) return 'just now'
  if (diffInSeconds < 3600) return `${Math.floor(diffInSeconds / 60)}m ago`
  if (diffInSeconds < 86400) return `${Math.floor(diffInSeconds / 3600)}h ago`
  if (diffInSeconds < 604800) return `${Math.floor(diffInSeconds / 86400)}d ago`
  return date.toLocaleDateString('en-US', { month: 'short', day: 'numeric' })
}

function isRecentlyUpdated(signalId: string): boolean {
  return updatedSignalIds.value.has(signalId)
}

function formatStatus(status: string): string {
  switch (status) {
    case 'TP_HIT': return '✓ Win'
    case 'SL_HIT': return '✗ Loss'
    case 'PENDING': return 'Pending'
    case 'ACTIVE': return 'Active'
    default: return status
  }
}

function getStatusSeverity(status: string) {
  switch (status) {
    case 'PENDING': return 'warning'
    case 'ACTIVE': return 'info'
    case 'TP_HIT': return 'success'
    case 'SL_HIT': return 'danger'
    default: return 'secondary'
  }
}
</script>

<style scoped>
.signals-table-container {
  height: 100%;
  display: flex;
  flex-direction: column;
}

.filters-bar {
  display: flex;
  gap: 1rem;
  align-items: center;
  padding: 1rem;
  background: #1a1a1a;
  border-radius: 8px;
  margin-bottom: 1rem;
  flex-wrap: wrap;
}

.symbol-filters,
.status-filters {
  display: flex;
  gap: 0.5rem;
}

.loading-state,
.empty-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 4rem;
  color: #9ca3af;
}

.empty-state i {
  font-size: 3rem;
  margin-bottom: 1rem;
}

.signals-datatable {
  flex: 1;
}

/* Custom Cell Styles */
.date-cell {
  color: #9ca3af;
  font-size: 0.875rem;
}

.price-cell {
  font-family: 'Courier New', monospace;
  font-weight: 600;
  color: #fff;
}

.price-cell.success {
  color: #10b981;
}

.price-cell.danger {
  color: #ef4444;
}

.type-tag {
  font-weight: 700;
}

.trader-cell {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  cursor: pointer;
  transition: opacity 0.2s;
}

.trader-cell:hover {
  opacity: 0.8;
}

.trader-avatar {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
  font-weight: 700;
}

.trader-username {
  color: #667eea;
  font-weight: 600;
}

.trader-username:hover {
  text-decoration: underline;
}

.win-rate {
  color: #10b981;
  font-weight: 600;
}

/* Animation for status updates */
.status-updated {
  animation: pulse 0.5s ease-in-out;
}

@keyframes pulse {
  0%, 100% {
    transform: scale(1);
  }
  50% {
    transform: scale(1.1);
  }
}

/* Animation for new rows - applied by DataTable */
:deep(.p-datatable .p-datatable-tbody > tr) {
  animation: slideIn 0.5s ease-out;
}

@keyframes slideIn {
  from {
    opacity: 0;
    transform: translateX(-20px);
    background: rgba(102, 126, 234, 0.2);
  }
  to {
    opacity: 1;
    transform: translateX(0);
    background: transparent;
  }
}

/* PrimeVue DataTable Dark Theme */
:deep(.p-datatable) {
  background: #1a1a1a;
  color: #fff;
}

:deep(.p-datatable .p-datatable-header) {
  background: #1a1a1a;
  border-color: #2a2a2a;
}

:deep(.p-datatable .p-datatable-thead > tr > th) {
  background: #0a0a0a;
  color: #9ca3af;
  border-color: #2a2a2a;
  font-weight: 700;
  text-transform: uppercase;
  font-size: 0.75rem;
  letter-spacing: 0.05em;
  padding: 1rem;
}

:deep(.p-datatable .p-datatable-tbody > tr) {
  background: #1a1a1a;
  color: #fff;
  border-color: #2a2a2a;
  transition: background 0.2s;
}

:deep(.p-datatable .p-datatable-tbody > tr:hover) {
  background: #2a2a2a;
}

:deep(.p-datatable .p-datatable-tbody > tr > td) {
  border-color: #2a2a2a;
  padding: 1rem;
}

:deep(.p-datatable-scrollable .p-datatable-wrapper) {
  border-radius: 8px;
}
</style>