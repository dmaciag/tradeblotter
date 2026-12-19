<script setup lang="ts">
import type { ColDef, GetRowIdParams } from 'ag-grid-community'
import { AgGridVue } from 'ag-grid-vue3'
import { storeToRefs } from 'pinia'
import { onBeforeUnmount, onMounted, ref } from 'vue'
import ConnectionIndicator from '../components/ConnectionIndicator.vue'
import NewTradeModal from '../components/NewTradeModal.vue'
import SideBadge from '../components/SideBadge.vue'
import { darkTheme, defaultColDef } from '../grid/gridDefaults'
import { useTradeStore } from '../stores/tradeStore'
import type { TradeRecord } from '../types/TradeRecord'

const tradeStore = useTradeStore()
const { trades, status, loading, error } = storeToRefs(tradeStore)
const showNewTrade = ref(false)

const compactNumber = new Intl.NumberFormat('en-US', {
  notation: 'compact',
  maximumFractionDigits: 2,
})

const columnDefs: ColDef<TradeRecord>[] = [
  {
    field: 'timestamp',
    cellStyle: { textAlign: 'center', color: '#c3d4f7' }, // muted
    minWidth: 210, // fits the full date and time
    filter: 'agDateColumnFilter',
    // The date filter compares whole days, so drop the time of day.
    filterValueGetter: (p) => p.data && new Date(new Date(p.data.timestamp).setHours(0, 0, 0, 0)),
    valueFormatter: (p) => (p.value ? new Date(p.value).toLocaleString() : ''),
  },
  { field: 'symbol' },
  { field: 'side', cellRenderer: SideBadge, cellStyle: { textAlign: 'center', padding: '0 4px' } },
  { field: 'quantity', minWidth: 100, filter: 'agNumberColumnFilter', valueFormatter: (p) => p.value?.toLocaleString() },
  {
    field: 'price',
    filter: 'agNumberColumnFilter',
    valueFormatter: (p) =>
      p.value?.toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 4 }),
  },
  {
    colId: 'notionalValue',
    headerName: 'Notional Value',
    minWidth: 150,
    filter: 'agNumberColumnFilter',
    valueGetter: (p) => p.data && p.data.quantity * p.data.price,
    valueFormatter: (p) => (p.value == null ? '' : compactNumber.format(p.value).toLowerCase()),
  },
]

const getRowId = (params: GetRowIdParams<TradeRecord>) => String(params.data.id)

onMounted(() => tradeStore.open())
onBeforeUnmount(() => tradeStore.disconnect())
</script>

<template>
  <p v-if="error" class="error" role="alert">{{ error }}</p>
  <div class="blotter">
    <AgGridVue
      class="grid"
      :theme="darkTheme"
      :rowData="trades"
      :columnDefs="columnDefs"
      :defaultColDef="defaultColDef"
      :getRowId="getRowId"
      :loading="loading"
      :rowHeight="32"
      :headerHeight="34"
    />
    <button type="button" class="add" title="New trade" aria-label="New trade" @click="showNewTrade = true">
      +
    </button>
  </div>
  <div class="footer">
    <ConnectionIndicator name="Trades" :status="status" />
  </div>
  <!-- v-if gives every opening a fresh, empty form -->
  <NewTradeModal v-if="showNewTrade" @close="showNewTrade = false" @submitted="showNewTrade = false" />
</template>

<style scoped>
.blotter,
.footer {
  width: min(100% - 88px, max(50%, 730px));
}

.blotter {
  position: relative;
  flex: 1;
  margin: 12px auto 0;
}

.footer {
  display: flex;
  justify-content: flex-end;
  margin: 0 auto;
  padding: 10px 0;
}

.grid {
  height: 100%;
}

.add {
  position: absolute;
  top: 0;
  left: calc(100% + 8px);
  width: 36px;
  height: 36px;
  font-size: 24px;
  line-height: 1;
  color: #fff;
  background: #24509a;
  border: 1px solid #3d6bb8;
  border-radius: 6px;
  cursor: pointer;
}

.add:hover {
  background: #2d60b5;
}

.error {
  margin: 0;
  padding: 8px 16px;
  color: #f87171;
}
</style>
