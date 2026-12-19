<script setup lang="ts">
import type { ConnectionStatus } from '../stores/liveFeed'

defineProps<{ name: string; status: ConnectionStatus }>()

const labels: Record<ConnectionStatus, string> = {
  off: 'off',
  connecting: 'connecting…',
  connected: 'connected',
  reconnecting: 'reconnecting…',
}
</script>

<template>
  <div class="connection" :class="status">
    <span role="status">{{ name }} {{ labels[status] }}</span>
    <span class="switch" aria-hidden="true"><span class="knob" /></span>
  </div>
</template>

<style scoped>
.connection {
  --status-color: #f59e0b;
  display: flex;
  align-items: center;
  gap: 8px;
  font-size: 13px;
}

.connection.connected {
  --status-color: #22c55e;
}

.connection.off {
  --status-color: #6b7280;
}

.switch {
  box-sizing: border-box;
  width: 40px;
  height: 22px;
  padding: 2px;
  background: var(--status-color);
  border-radius: 999px;
}

.knob {
  display: block;
  width: 18px;
  height: 18px;
  background: #fff;
  border-radius: 50%;
  transition: transform 0.15s;
}

.connected .knob {
  transform: translateX(18px);
}
</style>
