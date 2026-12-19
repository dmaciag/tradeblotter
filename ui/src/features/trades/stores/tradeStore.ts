import { defineStore } from 'pinia'
import { computed, shallowRef } from 'vue'
import { tradeDataService } from '../services/tradeDataService'
import type { TradeRecord } from '../types/TradeRecord'
import { createLiveFeed } from '@/shared/live-feed/liveFeed'

function newestFirst(a: TradeRecord, b: TradeRecord) {
  if (a.timestamp !== b.timestamp) return a.timestamp < b.timestamp ? 1 : -1
  return b.id - a.id
}

export const useTradeStore = defineStore('trades', () => {
  const tradesById = shallowRef(new Map<number, TradeRecord>())
  const trades = computed(() => [...tradesById.value.values()].sort(newestFirst))

  const feed = createLiveFeed<TradeRecord, TradeRecord>({
    name: 'trades',
    createConnection: (onUpdate) => tradeDataService.createConnection(onUpdate),
    load: () => tradeDataService.getTrades(),
    applyLoaded(items) {
      tradesById.value = new Map(items.map((trade) => [trade.id, trade]))
    },
    applyUpdate(trade) {
      tradesById.value = new Map(tradesById.value).set(trade.id, trade)
    },
  })

  return { trades, ...feed }
})

if (import.meta.hot) {
  import.meta.hot.accept(() => window.location.reload())
}
