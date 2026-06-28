<template>
  <div class="sidebar">
    <div class="sidebar-header">
      <h1 class="logo">TradeCoop</h1>
    </div>

    <nav class="nav-menu">
      <router-link
        v-for="item in menuItems"
        :key="item.path"
        :to="item.path"
        class="nav-item"
        active-class="active"
      >
        <i :class="item.icon"></i>
        <span>{{ item.label }}</span>
      </router-link>
    </nav>

    <div class="sidebar-footer">
      <div v-if="authStore.isAuthenticated" class="user-section">
        <Avatar
          :label="authStore.user?.username?.charAt(0).toUpperCase()"
          size="normal"
          shape="circle"
          class="user-avatar"
        />
        <div class="user-info">
          <p class="username">{{ authStore.user?.username }}</p>
          <p class="win-rate">{{ authStore.user?.winRate?.toFixed(0) || 0 }}% Win Rate</p>
        </div>
      </div>
      <Button
        v-if="authStore.isAuthenticated"
        label="Logout"
        icon="pi pi-sign-out"
        severity="danger"
        text
        @click="handleLogout"
        class="logout-btn"
      />
      <Button
        v-else
        label="Login"
        icon="pi pi-sign-in"
        @click="router.push('/login')"
        class="login-btn"
      />
    </div>
  </div>
</template>

<script setup lang="ts">
import { useRouter } from 'vue-router'
import { useAuthStore } from '../../stores/auth'
import Avatar from 'primevue/avatar'
import Button from 'primevue/button'

const router = useRouter()
const authStore = useAuthStore()

const menuItems = [
  { path: '/', label: 'Home', icon: 'pi pi-home' },
  { path: '/signals', label: 'Signals', icon: 'pi pi-chart-line' },
  { path: '/traders', label: 'Traders', icon: 'pi pi-users' },
  { path: '/dashboard', label: 'Profile', icon: 'pi pi-user' }
]

function handleLogout() {
  authStore.logout()
  router.push('/login')
  
}
</script>

<style scoped>
.sidebar {
  display: flex;
  flex-direction: column;
  height: 100vh;
  background: #1a1a1a;
  border-right: 1px solid #2a2a2a;
}

.sidebar-header {
  padding: 2rem 1.5rem;
  border-bottom: 1px solid #2a2a2a;
}

.logo {
  font-size: 1.75rem;
  font-weight: 700;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  margin: 0;
}

.nav-menu {
  flex: 1;
  padding: 1rem 0;
}

.nav-item {
  display: flex;
  align-items: center;
  gap: 1rem;
  padding: 1rem 1.5rem;
  color: #9ca3af;
  text-decoration: none;
  transition: all 0.2s;
  font-weight: 500;
  font-size: 1rem;
}

.nav-item i {
  font-size: 1.25rem;
}

.nav-item:hover {
  background: #2a2a2a;
  color: #fff;
}

.nav-item.active {
  background: #2a2a2a;
  color: #667eea;
  border-left: 3px solid #667eea;
}

.sidebar-footer {
  padding: 1.5rem;
  border-top: 1px solid #2a2a2a;
}

.user-section {
  display: flex;
  align-items: center;
  gap: 1rem;
  margin-bottom: 1rem;
  padding: 0.75rem;
  background: #0a0a0a;
  border-radius: 8px;
}

.user-avatar {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
  font-weight: 700;
}

.user-info {
  flex: 1;
  min-width: 0;
}

.username {
  color: #fff;
  font-weight: 600;
  margin: 0;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.win-rate {
  color: #10b981;
  font-size: 0.875rem;
  margin: 0;
}

.logout-btn,
.login-btn {
  width: 100%;
  justify-content: center;
}
</style>