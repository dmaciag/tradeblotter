<script setup lang="ts">
import type { ICellRendererParams } from 'ag-grid-community'

// AG Grid passes the cell's data as `params`.
defineProps<{ params: ICellRendererParams }>()
</script>

<template>
  <span class="side-badge" :class="`side-badge--${String(params.value).toLowerCase()}`">{{ params.value }}</span>
</template>

<!-- Not scoped: AG Grid mounts this component without the scoped-style attribute. -->
<style>
.side-badge {
  display: inline-flex;
  padding: 3px 12px;
  font-size: 12px;
  font-weight: 600;
  line-height: 16px; /* otherwise the badge inherits the row's tall line height */
  border: 1px solid;
  border-radius: 999px;
}

.side-badge--buy {
  color: #4ade80;
  border-color: #4ade80;
  background: transparent;
}

.side-badge--sell {
  color: #f87171;
  border-color: #f87171;
  background: transparent;
}
</style>
