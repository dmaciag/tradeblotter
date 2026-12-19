<script setup lang="ts">
import type { ColDef, GetRowIdParams } from 'ag-grid-community'
import { AgGridVue } from 'ag-grid-vue3'
import { storeToRefs } from 'pinia'
import { onBeforeUnmount, onMounted, useTemplateRef } from 'vue'
import ConnectionIndicator from '../components/ConnectionIndicator.vue'
import { darkTheme, defaultColDef } from '../grid/gridDefaults'
import { usePositionStore } from '../stores/positionStore'
import type { Position } from '../types/Position'

const positionStore = usePositionStore()
const { positions, status, loading, error } = storeToRefs(positionStore)

const getRowId = (params: GetRowIdParams<Position>) => params.data.symbol

const BUY_FLASH = 'rgba(34, 197, 94, 0.5)'
const SELL_FLASH = 'rgba(239, 68, 68, 0.5)'
const FLASH_MS = 1000
const gridContainer = useTemplateRef('gridContainer')

function flashUpdatedRows() {
  const sides = positionStore.takeSidesToFlash()
  requestAnimationFrame(() => {
    for (const [symbol, side] of sides) {
      const backgroundColor = side.toUpperCase() === 'SELL' ? SELL_FLASH : BUY_FLASH
      gridContainer.value
        ?.querySelectorAll(`.ag-row[row-id="${CSS.escape(symbol)}"]`)
        .forEach((row) => row.animate([{ backgroundColor }, {}], FLASH_MS))
    }
  })
}

onMounted(() => positionStore.open())
onBeforeUnmount(() => positionStore.disconnect())

const columnDefs: ColDef<Position>[] = [
  { field: 'symbol' },
  {
    field: 'currentNetPosition',
    headerName: 'Current Net Position',
    minWidth: 175,
    filter: 'agNumberColumnFilter',
    valueFormatter: (p) => p.value?.toLocaleString(),
  },
  {
    field: 'averageCost',
    headerName: 'Average Cost',
    minWidth: 125,
    filter: 'agNumberColumnFilter',
    valueFormatter: (p) =>
      p.value?.toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 4 }),
  },
]
</script>

<template>
  <p v-if="error" class="error" role="alert">{{ error }}</p>
  <div ref="gridContainer" class="grid">
    <AgGridVue
      class="grid-content"
      :theme="darkTheme"
      :rowData="positions"
      :columnDefs="columnDefs"
      :defaultColDef="defaultColDef"
      :getRowId="getRowId"
      :loading="loading"
      :rowHeight="32"
      :headerHeight="34"
      @row-data-updated="flashUpdatedRows"
    />
  </div>
  <div class="footer">
    <ConnectionIndicator name="Positions" :status="status" />
  </div>
</template>

<style scoped>
.grid,
.footer {
  width: min(100%, max(25%, 400px));
}

.grid {
  flex: 1;
  margin: 12px auto 0;
}

.grid-content {
  height: 100%;
}

.footer {
  display: flex;
  justify-content: flex-end;
  margin: 0 auto;
  padding: 10px 0;
}

.error {
  margin: 0;
  padding: 8px 16px;
  color: #f87171;
}
</style>
