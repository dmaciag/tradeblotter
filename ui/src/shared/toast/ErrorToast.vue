<script setup lang="ts">
import { ref } from 'vue'

const props = defineProps<{ title: string; message: string; details: string }>()
// vue-sonner listens for closeToast.
const emit = defineEmits<{ closeToast: [] }>()

const expanded = ref(false)
const copyLabel = ref('Copy to clipboard')

async function copy() {
  try {
    await navigator.clipboard.writeText(props.details)
    copyLabel.value = 'Copied'
  } catch {
    copyLabel.value = 'Copy failed'
  }
}
</script>

<template>
  <div class="toast" role="alert">
    <div class="header">
      <strong>{{ title }}</strong>
      <button type="button" :aria-expanded="expanded" @click="expanded = !expanded">
        {{ expanded ? 'Collapse' : 'Expand' }}
      </button>
      <button type="button" @click="copy">{{ copyLabel }}</button>
      <button type="button" aria-label="Dismiss" @click="emit('closeToast')">✕</button>
    </div>
    <p>{{ message }}</p>
    <pre v-if="expanded">{{ details }}</pre>
  </div>
</template>

<style scoped>
.toast {
  box-sizing: border-box;
  width: 315px;
  max-width: calc(100vw - 32px);
  margin-left: auto;
  padding: 9px 12px;
  font-size: 12px;
  color: #fff;
  background: #b91c1c;
  border-radius: 5px;
  box-shadow: 0 10px 20px rgba(0, 0, 0, 0.4);
}

.header {
  display: flex;
  align-items: center;
  gap: 6px;
}

.header strong {
  flex: 1;
}

p {
  margin: 6px 0 0;
  overflow-wrap: anywhere;
}

button {
  padding: 3px 6px;
  font-size: 10px;
  color: #fff;
  background: rgba(255, 255, 255, 0.15);
  border: 0;
  border-radius: 4px;
  cursor: pointer;
}

pre {
  max-height: 38vh;
  margin: 8px 0 0;
  padding: 8px;
  overflow: auto;
  white-space: pre-wrap;
  overflow-wrap: anywhere;
  font-size: 10px;
  text-align: left;
  background: #07112a;
  border-radius: 4px;
}
</style>
