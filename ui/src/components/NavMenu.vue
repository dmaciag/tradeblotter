<script setup lang="ts">
import { RouterLink } from 'vue-router'
</script>

<template>
  <nav class="nav">
    <RouterLink to="/" class="tab">Trades</RouterLink>
    <RouterLink to="/positions" class="tab">Positions</RouterLink>
  </nav>
</template>

<style scoped>
.nav {
  display: flex;
  gap: 4px;
  padding: 0 16px;
  background: #0b1a3a;
}

.tab {
  padding: 14px 16px;
  color: #8fa6d3;
  text-decoration: none;
  border-bottom: 3px solid transparent;
}

.tab.router-link-active {
  color: #c3d4f7;
  font-weight: 600;
  border-bottom-color: #60a5fa;
}
</style>
