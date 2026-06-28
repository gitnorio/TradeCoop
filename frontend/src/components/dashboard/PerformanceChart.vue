<template>
  <Card class="performance-chart-card">
    <template #header>
      <div class="chart-header">
        <h3>
          <i class="pi pi-chart-line"></i>
          Performance Evolution
        </h3>
        <div class="chart-controls">
          <Button
            :label="`${selectedPeriod} months`"
            icon="pi pi-calendar"
            severity="secondary"
            size="small"
            @click="togglePeriod"
          />
        </div>
      </div>
    </template>
    
    <template #content>
      <div class="chart-container">
        <div v-if="loading" class="loading-state">
          <ProgressSpinner />
        </div>
        
        <div v-else-if="chartData.length === 0" class="empty-state">
          <i class="pi pi-chart-line"></i>
          <p>No data available yet</p>
        </div>
        
        <div v-else class="chart-wrapper">
          <canvas ref="chartCanvas"></canvas>
        </div>
      </div>
    </template>
  </Card>
</template>

<script setup lang="ts">
import { ref, onMounted, watch, nextTick } from 'vue'
import Card from 'primevue/card'
import Button from 'primevue/button'
import ProgressSpinner from 'primevue/progressspinner'
import {
  Chart,
  LineController,
  LineElement,
  PointElement,
  LinearScale,
  CategoryScale,
  Title,
  Tooltip,
  Legend,
  Filler,
  type ChartConfiguration,
  type TooltipItem
} from 'chart.js'
import type { UserStats } from '../../types'

// Register Chart.js components
Chart.register(
  LineController,
  LineElement,
  PointElement,
  LinearScale,
  CategoryScale,
  Title,
  Tooltip,
  Legend,
  Filler
)

interface Props {
  statsHistory: UserStats[]
  loading?: boolean
}

interface ChartDataPoint {
  label: string
  winRate: number
  totalSignals: number
}

const props = defineProps<Props>()

const chartCanvas = ref<HTMLCanvasElement | null>(null)
const chartInstance = ref<Chart | null>(null)
const selectedPeriod = ref(6)

const chartData = ref<ChartDataPoint[]>([])

function togglePeriod() {
  selectedPeriod.value = selectedPeriod.value === 6 ? 12 : 6
  prepareChartData()
}

function prepareChartData() {
  if (!props.statsHistory || props.statsHistory.length === 0) {
    chartData.value = []
    return
  }
  
  const sorted = [...props.statsHistory]
    .sort((a, b) => {
      if (a.year !== b.year) return a.year - b.year
      return a.month - b.month
    })
  
  const recent = sorted.slice(-selectedPeriod.value)
  
  chartData.value = recent.map(stat => ({
    label: getMonthLabel(stat.year, stat.month),
    winRate: stat.winRate,
    totalSignals: stat.totalSignals
  }))
  
  renderChart()
}

function getMonthLabel(year: number, month: number): string {
  const date = new Date(year, month - 1)
  return date.toLocaleDateString('en-US', { month: 'short', year: 'numeric' })
}

function renderChart() {
  if (!chartCanvas.value) return
  
  if (chartInstance.value) {
    chartInstance.value.destroy()
  }
  
  const ctx = chartCanvas.value.getContext('2d')
  if (!ctx) return
  
  const config: ChartConfiguration<'line'> = {
    type: 'line',
    data: {
      labels: chartData.value.map(d => d.label),
      datasets: [
        {
          label: 'Win Rate (%)',
          data: chartData.value.map(d => d.winRate),
          borderColor: '#10b981',
          backgroundColor: 'rgba(16, 185, 129, 0.1)',
          borderWidth: 3,
          fill: true,
          tension: 0.4,
          pointRadius: 6,
          pointHoverRadius: 8,
          pointBackgroundColor: '#10b981',
          pointBorderColor: '#fff',
          pointBorderWidth: 2,
          pointHoverBackgroundColor: '#10b981',
          pointHoverBorderColor: '#fff',
        }
      ]
    },
    options: {
      responsive: true,
      maintainAspectRatio: false,
      interaction: {
        intersect: false,
        mode: 'index'
      },
      plugins: {
        legend: {
          display: false
        },
        tooltip: {
          backgroundColor: '#1a1a1a',
          titleColor: '#fff',
          bodyColor: '#9ca3af',
          borderColor: '#2a2a2a',
          borderWidth: 1,
          padding: 12,
          displayColors: false,
callbacks: {
  label: (context: TooltipItem<'line'>) => {
    const dataPoint = chartData.value[context.dataIndex]
    if (!dataPoint) return []
    
    const winRate = context.parsed.y !== null ? context.parsed.y.toFixed(1) : '0.0'
    
    return [
      `Win Rate: ${winRate}%`,
      `Total Signals: ${dataPoint.totalSignals}`
    ]
  }
}
        }
      },
      scales: {
        x: {
          grid: {
            display: false
          },
          ticks: {
            color: '#9ca3af',
            font: {
              size: 12
            }
          },
          border: {
            color: '#2a2a2a'
          }
        },
y: {
  min: 0,
  max: 100,
  grid: {
    color: '#2a2a2a'
  },
  ticks: {
    color: '#9ca3af',
    font: {
      size: 12
    },
    callback: (tickValue: string | number) => `${tickValue}%`
  },
  border: {
    display: false
  }
}
      }
    }
  }
  
  chartInstance.value = new Chart(ctx, config)
}

onMounted(() => {
  prepareChartData()
})

watch(() => props.statsHistory, () => {
  nextTick(() => {
    prepareChartData()
  })
}, { deep: true })
</script>

<style scoped>
.performance-chart-card {
  background: #1a1a1a;
  border: 1px solid #2a2a2a;
}

.chart-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 1.5rem;
  border-bottom: 1px solid #2a2a2a;
}

.chart-header h3 {
  font-size: 1.25rem;
  font-weight: 700;
  color: #fff;
  display: flex;
  align-items: center;
  gap: 0.75rem;
  margin: 0;
}

.chart-header h3 i {
  color: #667eea;
}

.chart-controls {
  display: flex;
  gap: 0.5rem;
}

.chart-container {
  padding: 1.5rem;
  min-height: 350px;
}

.chart-wrapper {
  position: relative;
  height: 350px;
}

.loading-state,
.empty-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  height: 350px;
  color: #9ca3af;
}

.empty-state i {
  font-size: 3rem;
  margin-bottom: 1rem;
  color: #6b7280;
}

.empty-state p {
  font-size: 1rem;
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

@media (max-width: 768px) {
  .chart-header {
    flex-direction: column;
    align-items: flex-start;
    gap: 1rem;
  }
  
  .chart-container {
    padding: 1rem;
    min-height: 300px;
  }
  
  .chart-wrapper {
    height: 300px;
  }
}
</style>