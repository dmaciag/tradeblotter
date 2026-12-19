<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, reactive, ref, useTemplateRef, watch } from 'vue'
import { ApiError, tradeDataService } from '../business-data/tradeDataService'
import { recentOrderCache, type RecentOrder } from '../business-data/recentOrderCache'
import { usePositionStore } from '../stores/positionStore'
import type { TradeRecordInput } from '../types/TradeRecordInput'
import DuplicateOrderModal from './DuplicateOrderModal.vue'
import ErrorToast from './ErrorToast.vue'
import SymbolInput from './SymbolInput.vue'

const emit = defineEmits<{ close: []; submitted: [] }>()

const dialog = useTemplateRef('dialog')
const form = reactive({
  symbol: '',
  side: 'BUY',
  quantity: '',
  price: '',
})
const submitting = ref(false)
const error = ref<{ details: string; title?: string } | null>(null)

const positionStore = usePositionStore()
const currentPosition = computed(() => {
  if (positionStore.loading) return '…'
  if (positionStore.error) return 'unavailable'
  const symbol = form.symbol.trim().toUpperCase()
  const position = positionStore.positions.find((position) => position.symbol.toUpperCase() === symbol)
  return (position?.currentNetPosition ?? 0).toLocaleString()
})

const pendingOrder = ref<{ order: TradeRecordInput; duplicate: RecentOrder } | null>(null)

const CHECK_DELAY_MS = 300
const RECHECK_DELAY_MS = 3000
const rejectionReason = ref('')
let checkTimer: ReturnType<typeof setTimeout> | undefined
let latestCheck = 0

function scheduleCheck(delay: number) {
  clearTimeout(checkTimer)
  checkTimer = setTimeout(checkTrade, delay)
}

async function checkTrade() {
  const symbol = form.symbol.trim().toUpperCase()
  if (!symbol || !form.quantity) return

  const currentCheck = ++latestCheck
  const reason = await tradeDataService
    .getRejectionReason(symbol, form.side, Number(form.quantity))
    .catch(() => '')
  if (currentCheck !== latestCheck) return

  rejectionReason.value = reason
  if (reason) scheduleCheck(RECHECK_DELAY_MS)
}

watch(
  () => [form.symbol, form.side, form.quantity],
  () => {
    latestCheck++
    rejectionReason.value = ''
    scheduleCheck(CHECK_DELAY_MS)
  },
)

onMounted(() => {
  dialog.value?.showModal()
  positionStore.open()
})
onBeforeUnmount(() => {
  latestCheck++
  clearTimeout(checkTimer)
  positionStore.disconnect()
})

// What may be typed so far. The pattern attributes below check the finished value.
const allowed = {
  quantity: /^\d*$/, // digits only
  price: /^\d*(\.\d{0,2})?$/, // digits, with up to 2 decimal places
}

// Accepts the keystroke or paste if it is allowed, otherwise puts the old value back.
function restrict(event: Event, field: keyof typeof allowed) {
  const input = event.target as HTMLInputElement
  if (allowed[field].test(input.value)) {
    form[field] = input.value
    return
  }
  const caret = (input.selectionStart ?? 0) - (input.value.length - form[field].length)
  input.value = form[field]
  input.setSelectionRange(caret, caret)
}

// Runs only when the browser's form validation passes.
async function submit() {
  if (submitting.value) return
  submitting.value = true
  const order = {
    symbol: form.symbol.trim().toUpperCase(),
    side: form.side,
    quantity: Number(form.quantity),
    price: Number(form.price),
  }
  const duplicate = await recentOrderCache.findDuplicate(order)
  if (duplicate) {
    pendingOrder.value = { order, duplicate }
    submitting.value = false
    return
  }
  await send(order)
}

async function confirmDuplicate() {
  const order = pendingOrder.value?.order
  pendingOrder.value = null
  if (order) await send(order)
}

async function send(order: TradeRecordInput) {
  submitting.value = true
  error.value = null
  try {
    await tradeDataService.submitTrade(order)
    await recentOrderCache.add(order)
    emit('submitted')
  } catch (e) {
    // ApiError: the server answered. Anything else: the request itself failed.
    const details =
      e instanceof ApiError ? `${e.message}\n\n${e.details}` : e instanceof Error ? (e.stack ?? e.message) : String(e)
    error.value = { details, title: e instanceof ApiError ? e.rejection : undefined }
  } finally {
    submitting.value = false
  }
}
</script>

<template>
  <!-- @cancel is the Escape key -->
  <dialog ref="dialog" class="modal" @cancel.prevent="emit('close')">
    <form @submit.prevent="submit">
      <header>
        <h2>New trade</h2>
        <span class="current-position">Current position: {{ currentPosition }}</span>
      </header>

      <SymbolInput v-model="form.symbol" :positions="positionStore.positions" />
      <label>
        Side
        <select v-model="form.side">
          <option>BUY</option>
          <option>SELL</option>
        </select>
      </label>
      <label>
        Quantity
        <input
          :value="form.quantity"
          inputmode="numeric"
          required
          pattern="(?=.*[1-9])[0-9]+"
          title="A whole number greater than 0"
          maxlength="9"
          autocomplete="off"
          placeholder="e.g. 100"
          @input="restrict($event, 'quantity')"
        />
      </label>
      <label>
        Price
        <input
          :value="form.price"
          inputmode="decimal"
          required
          pattern="(?=.*[1-9])([0-9]+\.?[0-9]{0,2}|\.[0-9]{1,2})"
          title="A price greater than 0, with up to 2 decimal places"
          autocomplete="off"
          placeholder="e.g. 189.50"
          @input="restrict($event, 'price')"
        />
      </label>

      <p v-if="rejectionReason" class="rejection" role="status">{{ rejectionReason }}</p>

      <div class="actions">
        <button type="submit" class="submit" :disabled="submitting || !!rejectionReason">Submit</button>
        <button type="button" class="cancel" @click="emit('close')">Cancel</button>
      </div>
    </form>
    <DuplicateOrderModal
      v-if="pendingOrder"
      :order="pendingOrder.duplicate"
      @confirm="confirmDuplicate"
      @cancel="emit('close')"
    />
    <!-- Inside the dialog so it stays clickable while the modal is open -->
    <ErrorToast v-if="error" :details="error.details" :title="error.title" @dismiss="error = null" />
  </dialog>
</template>

<style scoped>
.modal {
  width: 320px;
  padding: 20px;
  color: #e6edfb;
  background: #0b1a3a;
  border: 1px solid #2f4a7c;
  border-radius: 8px;
}

.modal::backdrop {
  background: rgba(0, 0, 0, 0.55);
}

header {
  display: flex;
  justify-content: space-between;
  align-items: baseline;
  margin-bottom: 16px;
}

.current-position {
  font-size: 13px;
  color: #c3d4f7;
}

h2 {
  margin: 0;
  font-size: 18px;
}

label {
  display: flex;
  flex-direction: column;
  gap: 4px;
  margin-bottom: 12px;
  font-size: 14px;
}

input,
select {
  padding: 8px;
  font: inherit;
  color: inherit;
  background: #132752;
  border: 1px solid #2f4a7c;
  border-radius: 4px;
}

.actions {
  display: flex;
  justify-content: flex-end;
  gap: 8px;
  margin-top: 16px;
}

button {
  padding: 8px 16px;
  font: inherit;
  color: #fff;
  border: 0;
  border-radius: 4px;
  cursor: pointer;
}

.rejection {
  margin: 0;
  font-size: 14px;
  color: #f87171;
}

button:disabled {
  opacity: 0.6;
  cursor: default;
}

.submit {
  background: #15803d;
}

.cancel {
  background: #b91c1c;
}
</style>
