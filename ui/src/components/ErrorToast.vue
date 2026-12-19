<script setup lang="ts">
import { ref } from 'vue'

const props = defineProps<{ details: string; title?: string }>()
const emit = defineEmits<{ dismiss: [] }>()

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
  <div class="toast" :class="{ expanded }" role="alert">
    <div class="header">
      <span>{{ title ?? "There's been an error" }}</span>
      <button type="button" :aria-expanded="expanded" @click="expanded = !expanded">
        {{ expanded ? 'Collapse' : 'Expand' }}
      </button>
      <button type="button" @click="copy">{{ copyLabel }}</button>
      <button type="button" aria-label="Dismiss" @click="emit('dismiss')">✕</button>
    </div>
    <pre v-if="expanded">{{ details }}</pre>
  </div>
</template>

<style scoped>
.toast {
  position: fixed;
  right: 16px;
  bottom: 16px;
  max-width: calc(100vw - 32px);
  padding: 12px 16px;
  color: #fff;
  background: #b91c1c;
  border-radius: 6px;
  box-shadow: 0 10px 20px rgba(0, 0, 0, 0.4);
}

.toast.expanded {
  width: 640px;
}

.header {
  display: flex;
  align-items: center;
  gap: 8px;
}

.header span {
  flex: 1;
  margin-right: 12px;
  font-weight: 600;
}

button {
  padding: 4px 8px;
  color: #fff;
  background: rgba(255, 255, 255, 0.15);
  border: 0;
  border-radius: 4px;
  cursor: pointer;
}

pre {
  max-height: 50vh;
  margin: 10px 0 0;
  padding: 10px;
  overflow: auto;
  font-size: 12px;
  text-align: left;
  background: #07112a;
  border-radius: 4px;
}
</style>
