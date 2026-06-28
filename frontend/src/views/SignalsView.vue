<template>
  <div class="signals-layout">
    <!-- Left Sidebar -->
    <Sidebar />

    <!-- Center: Signals Table -->
    <div class="main-content">
      <SignalsTable
        :signals="signalsStore.signals"
        :loading="signalsStore.loading"
        @signal-clicked="handleSignalClick"
        @trader-clicked="handleTraderClick"
        @refresh="handleRefresh"
      />
    </div>

    <!-- Right: Create Form -->
    <div class="side-panel">
      <CreateSignalForm v-if="authStore.isAuthenticated" />
      <div v-else class="login-prompt">
        <p>Sign in to create signals</p>
        <Button label="Login" @click="router.push('/login')" />
      </div>
    </div>

    <!-- Modal: Signal Details -->
    <Dialog 
      v-model:visible="showSignalDetails" 
      header="Signal Details" 
      :style="{ width: '50vw' }"
      modal
    >
      <div v-if="selectedSignal" class="signal-details">
        <div class="detail-row">
          <strong>Symbol:</strong>
          <Tag :value="selectedSignal.symbol" severity="info" />
        </div>
        <div class="detail-row">
          <strong>Type:</strong>
          <Tag 
            :value="selectedSignal.type" 
            :severity="selectedSignal.type === 'BUY' ? 'success' : 'danger'" 
          />
        </div>
        <div class="detail-row">
          <strong>Entry:</strong>
          <span>{{ selectedSignal.entryPrice }}</span>
        </div>
        <div class="detail-row">
          <strong>Take Profit:</strong>
          <span class="success-text">{{ selectedSignal.takeProfit }}</span>
        </div>
        <div class="detail-row">
          <strong>Stop Loss:</strong>
          <span class="danger-text">{{ selectedSignal.stopLoss }}</span>
        </div>
        <div class="detail-row">
          <strong>Status:</strong>
          <Tag 
            :value="selectedSignal.status" 
            :severity="getStatusSeverity(selectedSignal.status)" 
          />
        </div>
        <div class="detail-row">
          <strong>Trader:</strong>
          <span>@{{ selectedSignal.username }}</span>
        </div>
        <div class="detail-row">
          <strong>Created:</strong>
          <span>{{ formatDate(selectedSignal.createdAt) }}</span>
        </div>
        <div v-if="selectedSignal.closedAt" class="detail-row">
          <strong>Closed:</strong>
          <span>{{ formatDate(selectedSignal.closedAt) }}</span>
        </div>
      </div>
    </Dialog>

    <!-- Toast for notifications -->
    <Toast />
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, onUnmounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import { useSignalsStore } from '../stores/signals'
import Sidebar from '../components/layout/Sidebar.vue'
import SignalsTable from '../components/signals/SignalsTable.vue'
import CreateSignalForm from '../components/signals/CreateSignalForm.vue'
import Button from 'primevue/button'
import Dialog from 'primevue/dialog'
import Toast from 'primevue/toast'
import Tag from 'primevue/tag'
import type { Signal } from '../types/'

const router = useRouter()
const authStore = useAuthStore()
const signalsStore = useSignalsStore()

const showSignalDetails = ref(false)
const selectedSignal = ref<Signal | null>(null)
let refreshInterval: NodeJS.Timeout | null = null

onMounted(async () => {
  await signalsStore.fetchAllSignals()
  
  // Auto-refresh toutes les 10 secondes
  refreshInterval = setInterval(async () => {
    await signalsStore.fetchAllSignals()
  }, 10000) // 10 secondes
})

onUnmounted(() => {
  if (refreshInterval) {
    clearInterval(refreshInterval)
  }
})

function handleSignalClick(signal: Signal) {
  selectedSignal.value = signal
  showSignalDetails.value = true
}

function handleTraderClick(userId: string) {
  console.log('Navigate to trader:', userId)
}

async function handleRefresh() {
  await signalsStore.fetchAllSignals()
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

function formatDate(dateString: string): string {
  const date = new Date(dateString)
  return date.toLocaleString('en-US', {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
    hour: '2-digit',
    minute: '2-digit'
  })
}
</script>

<style scoped>
.signals-layout {
  display: grid;
  grid-template-columns: 250px 1fr 350px;
  height: 100vh;
  background: #0a0a0a;
}

.main-content {
  padding: 2rem;
  overflow: hidden;
  display: flex;
  flex-direction: column;
}

.side-panel {
  background: #1a1a1a;
  border-left: 1px solid #2a2a2a;
  padding: 2rem;
  overflow-y: auto;
}

.login-prompt {
  text-align: center;
  padding: 2rem;
  color: #9ca3af;
}

.login-prompt p {
  margin-bottom: 1rem;
}

.signal-details {
  display: flex;
  flex-direction: column;
  gap: 1rem;
  padding: 1rem;
}

.detail-row {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 0.75rem;
  background: #f9fafb;
  border-radius: 6px;
}

.detail-row strong {
  color: #374151;
  font-weight: 600;
}

.success-text {
  color: #10b981;
  font-weight: 600;
}

.danger-text {
  color: #ef4444;
  font-weight: 600;
}
</style>