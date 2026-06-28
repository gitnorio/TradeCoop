<template>
  <div class="login-container">
    <div class="login-card">
      <div class="logo-section">
        <h1>TradeCoop</h1>
        <p>Sign in to your account</p>
      </div>

      <form @submit.prevent="handleLogin" class="login-form">
        <!-- Email -->
        <div class="form-group">
          <label for="email">Email</label>
          <InputText
            id="email"
            v-model="formData.email"
            type="email"
            placeholder="your@email.com"
            :class="{ 'p-invalid': errors.email }"
            required
          />
          <small v-if="errors.email" class="error-message">{{ errors.email }}</small>
        </div>

        <!-- Password -->
        <div class="form-group">
          <label for="password">Password</label>
          <Password
            id="password"
            v-model="formData.password"
            placeholder="••••••••"
            :feedback="false"
            toggleMask
            :class="{ 'p-invalid': errors.password }"
            required
          />
          <small v-if="errors.password" class="error-message">{{ errors.password }}</small>
        </div>

        <!-- Error global -->
        <Message v-if="authStore.error" severity="error" :closable="false">
          {{ authStore.error }}
        </Message>

        <!-- Submit button -->
        <Button
          type="submit"
          label="Sign In"
          icon="pi pi-sign-in"
          :loading="authStore.loading"
          class="submit-button"
        />

        <!-- Link to register -->
        <div class="link-section">
          <p>
            Don't have an account?
            <router-link to="/register">Create account</router-link>
          </p>
        </div>
      </form>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import InputText from 'primevue/inputtext'
import Password from 'primevue/password'
import Button from 'primevue/button'
import Message from 'primevue/message'

const router = useRouter()
const authStore = useAuthStore()

const formData = ref({
  email: '',
  password: ''
})

const errors = ref({
  email: '',
  password: ''
})

function validateForm(): boolean {
  errors.value = { email: '', password: '' }
  let isValid = true

  // Validate email
  if (!formData.value.email) {
    errors.value.email = 'Email is required'
    isValid = false
  } else if (!/\S+@\S+\.\S+/.test(formData.value.email)) {
    errors.value.email = 'Invalid email format'
    isValid = false
  }

  // Validate password
  if (!formData.value.password) {
    errors.value.password = 'Password is required'
    isValid = false
  } else if (formData.value.password.length < 6) {
    errors.value.password = 'Minimum 6 characters'
    isValid = false
  }

  return isValid
}

async function handleLogin() {
  if (!validateForm()) return

  try {
    await authStore.login({
      email: formData.value.email,
      password: formData.value.password
    })

    // Redirect to dashboard on success
    router.push('/signals')
  } catch (error) {
    // Error is already in authStore.error
    console.error('Login failed:', error)
  }
}
</script>

<style scoped>
.login-container {
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  padding: 2rem;
}

.login-card {
  background: white;
  border-radius: 16px;
  box-shadow: 0 20px 60px rgba(0, 0, 0, 0.3);
  padding: 3rem;
  width: 100%;
  max-width: 450px;
}

.logo-section {
  text-align: center;
  margin-bottom: 2rem;
}

.logo-section h1 {
  font-size: 2.5rem;
  font-weight: 700;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  margin-bottom: 0.5rem;
}

.logo-section p {
  color: #6b7280;
  font-size: 1rem;
}

.login-form {
  display: flex;
  flex-direction: column;
  gap: 1.5rem;
}

.form-group {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.form-group label {
  font-weight: 600;
  color: #374151;
  font-size: 0.95rem;
}

.error-message {
  color: #ef4444;
  font-size: 0.875rem;
  margin-top: 0.25rem;
}

.submit-button {
  width: 100%;
  padding: 0.75rem;
  font-size: 1rem;
  font-weight: 600;
  margin-top: 0.5rem;
}

.link-section {
  text-align: center;
  margin-top: 1rem;
}

.link-section p {
  color: #6b7280;
  font-size: 0.95rem;
}

.link-section a {
  color: #667eea;
  font-weight: 600;
  text-decoration: none;
  transition: color 0.2s;
}

.link-section a:hover {
  color: #764ba2;
  text-decoration: underline;
}

/* PrimeVue overrides */
:deep(.p-inputtext),
:deep(.p-password-input) {
  width: 100%;
  padding: 0.75rem;
  font-size: 1rem;
}

:deep(.p-invalid) {
  border-color: #ef4444;
}

:deep(.p-message) {
  margin: 0;
}
</style>