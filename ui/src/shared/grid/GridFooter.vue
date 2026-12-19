<script setup lang="ts">
import ConnectionIndicator from '../live-feed/ConnectionIndicator.vue'
import type { ConnectionStatus } from '../live-feed/liveFeed'

defineProps<{ name: string; status: ConnectionStatus }>()
</script>

<template>
  <div class="footer">
    <em>Prices are displayed in USD</em>
    <ConnectionIndicator :name="name" :status="status" />
  </div>
</template>

<style scoped>
.footer {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin: 0 auto;
  padding: 10px 0;
}

em {
  font-size: 13px;
  color: #c3d4f7;
}
</style>
