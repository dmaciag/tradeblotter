<script setup lang="ts">
import { onMounted, useTemplateRef } from 'vue'
import type { RecentOrder } from '../services/recentOrderCache'
import { useToastHost } from '@/shared/toast/toastHost'

defineProps<{ order: RecentOrder }>()
const emit = defineEmits<{ confirm: []; cancel: [] }>()

const dialog = useTemplateRef('dialog')
useToastHost(dialog)

onMounted(() => dialog.value?.showModal())

function formatPrice(price: number) {
  return price.toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 4 })
}
</script>

<template>
  <dialog ref="dialog" class="modal" aria-labelledby="duplicate-title" @cancel.prevent="emit('cancel')">
    <h2 id="duplicate-title" tabindex="-1" autofocus>Submit this order again?</h2>
    <p>
      <strong>{{ order.side }} {{ order.quantity.toLocaleString() }} {{ order.symbol }}</strong>
      was just submitted at {{ new Date(order.submittedAt).toLocaleTimeString() }} for
      {{ formatPrice(order.price) }}.
    </p>
    <p>Are you sure you want to submit it?</p>
    <div class="actions">
      <button type="button" class="ok" @click="emit('confirm')">OK</button>
      <button type="button" class="cancel" @click="emit('cancel')">Cancel</button>
    </div>
  </dialog>
</template>

<style scoped>
.modal {
  width: 300px;
  padding: 20px;
  color: #e6edfb;
  background: #132752;
  border: 1px solid #f59e0b;
  border-radius: 8px;
}

.modal::backdrop {
  background: rgba(0, 0, 0, 0.55);
}

h2 {
  margin: 0 0 12px;
  font-size: 18px;
  outline: none;
}

p {
  margin: 0 0 12px;
  font-size: 14px;
  line-height: 1.5;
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

.ok {
  background: #15803d;
}

.cancel {
  background: #b91c1c;
}
</style>
