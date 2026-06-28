<template>
  <div class="create-signal-form">
    <h2 class="form-title">Create Signal</h2>

    <form @submit.prevent="handleSubmit" class="form">
      <!-- Symbol -->
      <div class="form-group">
        <label for="symbol">Symbol</label>
        <Dropdown
          id="symbol"
          v-model="formData.symbol"
          :options="symbolOptions"
          optionLabel="label"
          optionValue="value"
          placeholder="Select symbol"
          class="w-full"
        />
        <small v-if="errors.symbol" class="error-message">{{ errors.symbol }}</small>
      </div>

      <!-- Type -->
      <div class="form-group">
        <label>Type</label>
        <div class="radio-group">
          <div class="radio-option">
            <RadioButton
              v-model="formData.type"
              inputId="buy"
              name="type"
              value="BUY"
            />
            <label for="buy" class="radio-label buy">BUY</label>
          </div>
          <div class="radio-option">
            <RadioButton
              v-model="formData.type"
              inputId="sell"
              name="type"
              value="SELL"
            />
            <label for="sell" class="radio-label sell">SELL</label>
          </div>
        </div>
        <small v-if="errors.type" class="error-message">{{ errors.type }}</small>
      </div>

      <!-- Entry Price -->
      <div class="form-group">
        <label for="entry">Entry Price</label>
        <InputNumber
          id="entry"
          v-model="formData.entryPrice"
          :minFractionDigits="2"
          :maxFractionDigits="5"
          placeholder="1.0850"
          class="w-full"
        />
        <small v-if="errors.entryPrice" class="error-message">{{ errors.entryPrice }}</small>
      </div>

      <!-- Take Profit -->
      <div class="form-group">
        <label for="tp">Take Profit</label>
        <InputNumber
          id="tp"
          v-model="formData.takeProfit"
          :minFractionDigits="2"
          :maxFractionDigits="5"
          placeholder="1.0900"
          class="w-full"
        />
        <small v-if="errors.takeProfit" class="error-message">{{ errors.takeProfit }}</small>
      </div>

      <!-- Stop Loss -->
      <div class="form-group">
        <label for="sl">Stop Loss</label>
        <InputNumber
          id="sl"
          v-model="formData.stopLoss"
          :minFractionDigits="2"
          :maxFractionDigits="5"
          placeholder="1.0800"
          class="w-full"
        />
        <small v-if="errors.stopLoss" class="error-message">{{ errors.stopLoss }}</small>
      </div>

      <!-- Submit Button -->
      <Button
        type="submit"
        label="Create Signal"
        icon="pi pi-plus"
        :loading="signalsStore.loading"
        class="submit-btn"
      />

      <!-- Error Message -->
      <Message v-if="signalsStore.error" severity="error" :closable="false">
        {{ signalsStore.error }}
      </Message>
    </form>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useSignalsStore } from '../../stores/signals'
import { Symbol, SignalType } from '../../types/'
import Dropdown from 'primevue/dropdown'
import RadioButton from 'primevue/radiobutton'
import InputNumber from 'primevue/inputnumber'
import Button from 'primevue/button'
import Message from 'primevue/message'
import { useToast } from 'primevue/usetoast'

const signalsStore = useSignalsStore()
const toast = useToast()

const symbolOptions = [
  { label: 'EUR/USD', value: Symbol.EURUSD },
  { label: 'BTC/USD', value: Symbol.BTCUSD }
]

const formData = ref({
  symbol: Symbol.EURUSD,
  type: SignalType.BUY,
  entryPrice: null as number | null,
  takeProfit: null as number | null,
  stopLoss: null as number | null
})

const errors = ref({
  symbol: '',
  type: '',
  entryPrice: '',
  takeProfit: '',
  stopLoss: ''
})

function validateForm(): boolean {
  errors.value = {
    symbol: '',
    type: '',
    entryPrice: '',
    takeProfit: '',
    stopLoss: ''
  }

  let isValid = true

  if (!formData.value.symbol) {
    errors.value.symbol = 'Symbol is required'
    isValid = false
  }

  if (!formData.value.type) {
    errors.value.type = 'Type is required'
    isValid = false
  }

  if (!formData.value.entryPrice) {
    errors.value.entryPrice = 'Entry price is required'
    isValid = false
  }

  if (!formData.value.takeProfit) {
    errors.value.takeProfit = 'Take profit is required'
    isValid = false
  }

  if (!formData.value.stopLoss) {
    errors.value.stopLoss = 'Stop loss is required'
    isValid = false
  }

  // Validation logique
  if (formData.value.entryPrice && formData.value.takeProfit && formData.value.stopLoss) {
    if (formData.value.type === SignalType.BUY) {
      // BUY: TP > Entry > SL
      if (formData.value.takeProfit <= formData.value.entryPrice) {
        errors.value.takeProfit = 'TP must be higher than Entry for BUY'
        isValid = false
      }
      if (formData.value.stopLoss >= formData.value.entryPrice) {
        errors.value.stopLoss = 'SL must be lower than Entry for BUY'
        isValid = false
      }
    } else {
      // SELL: SL > Entry > TP
      if (formData.value.takeProfit >= formData.value.entryPrice) {
        errors.value.takeProfit = 'TP must be lower than Entry for SELL'
        isValid = false
      }
      if (formData.value.stopLoss <= formData.value.entryPrice) {
        errors.value.stopLoss = 'SL must be higher than Entry for SELL'
        isValid = false
      }
    }
  }

  return isValid
}

async function handleSubmit() {
  if (!validateForm()) return

  try {
    await signalsStore.createSignal({
      symbol: formData.value.symbol,
      type: formData.value.type,
      entryPrice: formData.value.entryPrice!.toString(),
      takeProfit: formData.value.takeProfit!.toString(),
      stopLoss: formData.value.stopLoss!.toString()
    })

    toast.add({
      severity: 'success',
      summary: 'Success',
      detail: 'Signal created successfully',
      life: 3000
    })

    // Reset form
    formData.value = {
      symbol: Symbol.EURUSD,
      type: SignalType.BUY,
      entryPrice: null,
      takeProfit: null,
      stopLoss: null
    }
  } catch (error) {
    toast.add({
      severity: 'error',
      summary: 'Error',
      detail: 'Failed to create signal',
      life: 3000
    })
  }
}
</script>

<style scoped>
.create-signal-form {
  height: 100%;
  display: flex;
  flex-direction: column;
}

.form-title {
  font-size: 1.5rem;
  font-weight: 700;
  color: #fff;
  margin: 0 0 2rem 0;
  padding-bottom: 1rem;
  border-bottom: 1px solid #2a2a2a;
}

.form {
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
  color: #d1d4dc;
  font-weight: 600;
  font-size: 0.95rem;
}

.radio-group {
  display: flex;
  gap: 1rem;
}

.radio-option {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  flex: 1;
}

.radio-label {
  padding: 0.5rem 1rem;
  border-radius: 6px;
  cursor: pointer;
  font-weight: 600;
  text-align: center;
  flex: 1;
  transition: all 0.2s;
}

.radio-label.buy {
  background: rgba(38, 166, 154, 0.1);
  color: #26a69a;
}

.radio-label.sell {
  background: rgba(239, 83, 80, 0.1);
  color: #ef5350;
}

.error-message {
  color: #ef4444;
  font-size: 0.875rem;
}

.submit-btn {
  width: 100%;
  padding: 0.75rem;
  font-weight: 600;
  margin-top: 1rem;
}

.w-full {
  width: 100%;
}

:deep(.p-inputnumber-input),
:deep(.p-dropdown) {
  background: #0a0a0a;
  border-color: #2a2a2a;
  color: #fff;
}

:deep(.p-inputnumber-input:focus),
:deep(.p-dropdown:focus) {
  border-color: #667eea;
}

:deep(.p-radiobutton .p-radiobutton-box.p-highlight) {
  background: #667eea;
  border-color: #667eea;
}
</style>