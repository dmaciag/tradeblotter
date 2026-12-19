import type { TradeRecord } from '../types/TradeRecord'
import type { TradeRecordInput } from '../types/TradeRecordInput'
import { request } from '@/shared/api/apiClient'
import { createHubConnection } from '@/shared/api/hubConnection'

const TRADES_URL = '/api/trade'
const TRADES_HUB_URL = '/hubs/trades'
const TRADE_ADDED = 'TradeAdded'

export const tradeDataService = {
  async getTrades(signal?: AbortSignal): Promise<TradeRecord[]> {
    const response = await request(TRADES_URL, 'Failed to load trades', { signal })
    return response.json()
  },

  createConnection(onTradeAdded: (trade: TradeRecord) => void) {
    return createHubConnection(TRADES_HUB_URL, TRADE_ADDED, onTradeAdded)
  },

  async getRejectionReason(symbol: string, side: string, quantity: number): Promise<string> {
    const query = new URLSearchParams({ symbol, side, quantity: String(quantity) })
    const response = await request(`${TRADES_URL}/rejection-reason?${query}`, 'Failed to check trade')
    return response.text()
  },

  async submitTrade(trade: TradeRecordInput): Promise<void> {
    await request(TRADES_URL, 'Failed to submit trade', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(trade),
    })
  },
}
