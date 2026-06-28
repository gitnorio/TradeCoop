<template>
  <div class="test-container">
    <h1>Test des Stores</h1>
    
<!-- Test Auth Store -->
<div class="test-section">
  <h2>Auth Store</h2>
  <div class="info">
    <p><strong>Authentifié:</strong> {{ authStore.isAuthenticated ? '✅ Oui' : '❌ Non' }}</p>
    <p><strong>Username:</strong> {{ authStore.username }}</p>
    <p><strong>Email:</strong> {{ authStore.user?.email }}</p>
    <p><strong>Loading:</strong> {{ authStore.loading }}</p>
    <p><strong>Error:</strong> {{ authStore.error }}</p>
  </div>
  
  <!-- FORMULAIRE REGISTER -->
  <div class="form-section">
    <h3>Register</h3>
    <input v-model="registerData.username" placeholder="Username" type="text" />
    <input v-model="registerData.email" placeholder="Email" type="email" />
    <input v-model="registerData.password" placeholder="Password" type="password" />
    <button @click="testRegister" :disabled="authStore.loading">
      Register
    </button>
  </div>

  <!-- FORMULAIRE LOGIN -->
  <div class="form-section">
    <h3>Login</h3>
    <input v-model="loginData.email" placeholder="Email" type="email" />
    <input v-model="loginData.password" placeholder="Password" type="password" />
    <button @click="testLogin" :disabled="authStore.loading">
      Login
    </button>
  </div>

  <div class="actions">
    <button @click="authStore.logout()">
      Logout
    </button>
  </div>
</div>

    <!-- Test Signals Store -->
    <div class="test-section">
      <h2>Signals Store</h2>
      <div class="info">
        <p><strong>Total signaux:</strong> {{ signalsStore.signals.length }}</p>
        <p><strong>Mes signaux:</strong> {{ signalsStore.mySignals.length }}</p>
        <p><strong>Signaux actifs:</strong> {{ signalsStore.activeSignals.length }}</p>
        <p><strong>Signaux fermés:</strong> {{ signalsStore.closedSignals.length }}</p>
        <p><strong>Loading:</strong> {{ signalsStore.loading }}</p>
        <p><strong>Error:</strong> {{ signalsStore.error }}</p>
      </div>
      
      <div class="actions">
        <button @click="testFetchAllSignals" :disabled="signalsStore.loading">
          Charger tous les signaux
        </button>
        <button @click="testFetchMySignals" :disabled="signalsStore.loading || !authStore.isAuthenticated">
          Charger mes signaux
        </button>
        <button @click="testCreateSignal" :disabled="signalsStore.loading || !authStore.isAuthenticated">
          Créer un signal test
        </button>
      </div>
      
      <!-- Liste des signaux -->
      <div v-if="signalsStore.signals.length > 0" class="signals-list">
        <h3>Liste des signaux:</h3>
        <div v-for="signal in signalsStore.signals" :key="signal.id" class="signal-item">
          <strong>{{ signal.symbol }}</strong> - 
          {{ signal.type }} - 
          <span :class="'status-' + signal.status.toLowerCase()">{{ signal.status }}</span> - 
          Entry: {{ signal.entryPrice }}
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useAuthStore } from '../stores/auth'
import { useSignalsStore } from '../stores/signals'
import { Symbol, SignalType } from '../types/'

const authStore = useAuthStore()
const signalsStore = useSignalsStore()

// Données formulaires
const registerData = ref({
  username: '',
  email: '',
  password: ''
})

const loginData = ref({
  email: '',
  password: ''
})

// ===== Test Auth =====
async function testLogin() {
  try {
    await authStore.login({
      email: loginData.value.email,
      password: loginData.value.password
    })
    alert('✅ Login réussi!')
  } catch (error: any) {
    alert('❌ Erreur login: ' + (authStore.error || error.message))
  }
}

async function testRegister() {
  try {
    await authStore.register({
      username: registerData.value.username,
      email: registerData.value.email,
      password: registerData.value.password
    })
    alert('✅ Register réussi!')
    
    // Vider le formulaire
    registerData.value = { username: '', email: '', password: '' }
  } catch (error: any) {
    alert('❌ Erreur register: ' + (authStore.error || error.message))
  }
}

// ===== Test Signals =====
async function testFetchAllSignals() {
  try {
    await signalsStore.fetchAllSignals()
    alert(`✅ ${signalsStore.signals.length} signaux chargés!`)
  } catch (error: any) {
    alert('❌ Erreur fetch: ' + error.message)
  }
}

async function testFetchMySignals() {
  try {
    await signalsStore.fetchMySignals()
    alert(`✅ ${signalsStore.mySignals.length} de mes signaux chargés!`)
  } catch (error: any) {
    alert('❌ Erreur fetch: ' + error.message)
  }
}

async function testCreateSignal() {
  try {
    const signal = await signalsStore.createSignal({
      symbol: Symbol.EURUSD,
      type: SignalType.BUY,
      entryPrice: '1.0850',
      takeProfit: '1.0900',
      stopLoss: '1.0800'
    })
    alert('✅ Signal créé: ' + signal.id)
  } catch (error: any) {
    alert('❌ Erreur create: ' + error.message)
  }
}
</script>

<style scoped>

.form-section {
  background: #1a1a1a;
  padding: 1rem;
  border-radius: 4px;
  margin-bottom: 1rem;
}

.form-section h3 {
  margin-bottom: 0.5rem;
}

.form-section input {
  display: block;
  width: 100%;
  padding: 0.5rem;
  margin-bottom: 0.5rem;
  background: #2a2a2a;
  border: 1px solid #444;
  color: white;
  border-radius: 4px;
}

.test-container {
  padding: 2rem;
  max-width: 1200px;
  margin: 0 auto;
  background: #1a1a1a;
  color: white;
  min-height: 100vh;
}

.test-section {
  margin-bottom: 3rem;
  padding: 1.5rem;
  background: #2a2a2a;
  border-radius: 8px;
}

h1 {
  color: #26a69a;
  margin-bottom: 2rem;
}

h2 {
  color: #2962FF;
  margin-bottom: 1rem;
}

h3 {
  color: #d1d4dc;
  margin-top: 1.5rem;
  margin-bottom: 1rem;
}

.info {
  background: #1a1a1a;
  padding: 1rem;
  border-radius: 4px;
  margin-bottom: 1rem;
}

.info p {
  margin: 0.5rem 0;
  font-family: monospace;
}

.actions {
  display: flex;
  gap: 1rem;
  flex-wrap: wrap;
}

button {
  padding: 0.75rem 1.5rem;
  background: #2962FF;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-weight: 600;
  transition: background 0.2s;
}

button:hover:not(:disabled) {
  background: #1e4fd9;
}

button:disabled {
  background: #555;
  cursor: not-allowed;
  opacity: 0.5;
}

.signals-list {
  margin-top: 1.5rem;
  background: #1a1a1a;
  padding: 1rem;
  border-radius: 4px;
  max-height: 400px;
  overflow-y: auto;
}

.signal-item {
  padding: 0.75rem;
  background: #2a2a2a;
  margin-bottom: 0.5rem;
  border-radius: 4px;
  font-family: monospace;
}

.status-pending { color: #ffa726; }
.status-active { color: #2962FF; }
.status-tp_hit { color: #26a69a; }
.status-sl_hit { color: #ef5350; }
</style>