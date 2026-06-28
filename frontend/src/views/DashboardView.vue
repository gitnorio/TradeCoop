<template>
  <div class="dashboard-layout">
    <!-- Sidebar -->
    <Sidebar />

    <!-- Main Content -->
    <div class="dashboard-content">
      <!-- Profile Header -->
      <div class="profile-header">
        <div class="profile-info">
          <Avatar
            :label="authStore.user?.username?.charAt(0).toUpperCase()"
            size="xlarge"
            shape="circle"
            class="profile-avatar"
          />
          <div class="profile-details">
            <h1>{{ authStore.user?.username }}</h1>
            <p class="email">{{ authStore.user?.email }}</p>
            <p class="joined-date">
              <i class="pi pi-calendar"></i>
              Member since {{ formatDate(authStore.user?.joinedDate) }}
            </p>
          </div>
        </div>
      </div>

      <!-- KPI Cards -->
      <KPICards :stats="userStatsStore.currentMonthStats" />

      <!-- Performance Charts Grid -->
      <div class="charts-grid-2col">
        <PerformanceChart 
          :stats-history="userStatsStore.statsHistory"
          :loading="userStatsStore.loading"
        />
        
        <PerformanceBySymbol 
          :symbol-performance="userStatsStore.symbolPerformance"
          :loading="userStatsStore.loading"
        />
      </div>

      <!-- Trade Type Comparison -->
      <TradeTypeComparison 
        :stats="userStatsStore.currentMonthStats"
        :loading="userStatsStore.loading"
      />

      <!-- Time Analysis & Risk Management Grid -->
      <div class="charts-grid-2col">
        <TimeAnalysis 
          :time-analysis="userStatsStore.timeAnalysis"
          :loading="userStatsStore.loading"
        />
        
        <RiskManagement 
          :stats="userStatsStore.currentMonthStats"
          :loading="userStatsStore.loading"
        />
      </div>

      <!-- Goals Progress -->
      <GoalsProgress 
        :stats="userStatsStore.currentMonthStats"
        :loading="userStatsStore.loading"
        @edit-goals="handleEditGoals"
      />

      <!-- AI Insights -->
      <AIInsights 
        :stats="userStatsStore.currentMonthStats"
        :symbol-performance="userStatsStore.symbolPerformance"
        :time-analysis="userStatsStore.timeAnalysis"
        :loading="userStatsStore.loading"
      />

      <!-- Recent Activity & Signals History Grid -->
      <div class="charts-grid-2col">
        <RecentActivity 
          :recent-signals="recentSignals"
          :loading="signalsStore.loading"
        />
        
        <SignalsHistory 
          :signals="signalsStore.mySignals"
          :loading="signalsStore.loading"
        />
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import { useSignalsStore } from '../stores/signals'
import { useUserStatsStore } from '../stores/userStats'

// Layout
import Sidebar from '../components/layout/Sidebar.vue'

// Dashboard Components
import KPICards from '../components/dashboard/KPICards.vue'
import PerformanceChart from '../components/dashboard/PerformanceChart.vue'
import PerformanceBySymbol from '../components/dashboard/PerformanceBySymbol.vue'
import TradeTypeComparison from '../components/dashboard/TradeTypeComparison.vue'
import TimeAnalysis from '../components/dashboard/TimeAnalysis.vue'
import RiskManagement from '../components/dashboard/RiskManagement.vue'
import GoalsProgress from '../components/dashboard/GoalsProgress.vue'
import AIInsights from '../components/dashboard/AIInsights.vue'
import RecentActivity from '../components/dashboard/RecentActivity.vue'
import SignalsHistory from '../components/dashboard/SignalsHistory.vue'

// PrimeVue
import Avatar from 'primevue/avatar'

const router = useRouter()
const authStore = useAuthStore()
const signalsStore = useSignalsStore()
const userStatsStore = useUserStatsStore()

// Recent signals (last 7 days)
const recentSignals = computed(() => {
  const sevenDaysAgo = new Date()
  sevenDaysAgo.setDate(sevenDaysAgo.getDate() - 7)
  
  return signalsStore.mySignals
    .filter(s => {
      const signalDate = new Date(s.closedAt || s.activatedAt || s.createdAt)
      return signalDate >= sevenDaysAgo
    })
    .sort((a, b) => {
      const dateA = new Date(a.closedAt || a.activatedAt || a.createdAt).getTime()
      const dateB = new Date(b.closedAt || b.activatedAt || b.createdAt).getTime()
      return dateB - dateA
    })
    .slice(0, 10)
})

// Lifecycle
onMounted(async () => {
  const userId = authStore.user?.id
  if (!userId) {
    router.push('/login')
    return
  }

  // Fetch all data in parallel
  await Promise.all([
    userStatsStore.fetchCurrentMonthStats(),
    userStatsStore.fetchStatsHistory(),
    userStatsStore.fetchOverallWinRate(),
    userStatsStore.fetchSymbolPerformance(userId),
    userStatsStore.fetchTimeAnalysis(userId),
    signalsStore.fetchMySignals()
  ])
})

// Methods
function formatDate(dateString?: string): string {
  if (!dateString) return 'N/A'
  const date = new Date(dateString)
  return date.toLocaleDateString('en-US', {
    year: 'numeric',
    month: 'long',
    day: 'numeric'
  })
}

function handleEditGoals() {
  // TODO: Open modal to edit goals
  console.log('Edit goals clicked')
}
</script>

<style scoped>
.dashboard-layout {
  display: grid;
  grid-template-columns: 250px 1fr;
  min-height: 100vh;
  background: #0a0a0a;
}

.dashboard-content {
  padding: 2rem;
  overflow-y: auto;
  max-width: 1600px;
  margin: 0 auto;
  width: 100%;
}

/* Profile Header */
.profile-header {
  background: linear-gradient(135deg, #1a1a1a 0%, #0a0a0a 100%);
  border-radius: 16px;
  padding: 2rem;
  margin-bottom: 2rem;
  border: 1px solid #2a2a2a;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.3);
}

.profile-info {
  display: flex;
  gap: 2rem;
  align-items: center;
}

.profile-avatar {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
  font-size: 2.5rem;
  font-weight: 700;
  box-shadow: 0 4px 12px rgba(102, 126, 234, 0.4);
}

.profile-details h1 {
  font-size: 2rem;
  font-weight: 700;
  color: #fff;
  margin-bottom: 0.5rem;
}

.email {
  color: #9ca3af;
  font-size: 1rem;
  margin-bottom: 0.75rem;
}

.joined-date {
  color: #6b7280;
  font-size: 0.875rem;
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

/* Charts Grids */
.charts-grid-2col {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(600px, 1fr));
  gap: 1.5rem;
  margin-bottom: 2rem;
}

/* Scrollbar */
.dashboard-content::-webkit-scrollbar {
  width: 8px;
}

.dashboard-content::-webkit-scrollbar-track {
  background: #0a0a0a;
}

.dashboard-content::-webkit-scrollbar-thumb {
  background: #2a2a2a;
  border-radius: 4px;
}

.dashboard-content::-webkit-scrollbar-thumb:hover {
  background: #3a3a3a;
}

/* Responsive */
@media (max-width: 1400px) {
  .charts-grid-2col {
    grid-template-columns: 1fr;
  }
}

@media (max-width: 1024px) {
  .dashboard-layout {
    grid-template-columns: 1fr;
  }
  
  .dashboard-content {
    padding: 1.5rem;
  }
}

@media (max-width: 768px) {
  .dashboard-content {
    padding: 1rem;
  }
  
  .profile-info {
    flex-direction: column;
    text-align: center;
  }
  
  .profile-details h1 {
    font-size: 1.5rem;
  }
  
  .charts-grid-2col {
    grid-template-columns: 1fr;
    gap: 1rem;
  }
}

@media (max-width: 640px) {
  .profile-header {
    padding: 1.5rem;
  }
  
  .profile-avatar {
    font-size: 2rem;
  }
  
  .profile-details h1 {
    font-size: 1.25rem;
  }
}
</style>