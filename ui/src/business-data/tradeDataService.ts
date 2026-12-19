import type { TradeRecord } from '../types/TradeRecord'
import type { TradeRecordInput } from '../types/TradeRecordInput'
import { createHubConnection } from './hubConnection'

const TRADES_URL = '/api/trade'
const TRADES_HUB_URL = '/hubs/trades'
const TRADE_ADDED = 'TradeAdded'

// details holds the response body, which in Development includes the .NET stack trace.
export class ApiError extends Error {
  readonly details: string
  readonly rejection?: string

  constructor(message: string, details: string, rejection?: string) {
    super(message)
    this.details = details
    this.rejection = rejection
  }
}

function readMessage(body: string): string | undefined {
  try {
    return JSON.parse(body).message
  } catch {
    return undefined
  }
}

export const tradeDataService = {
  async getTrades(signal?: AbortSignal): Promise<TradeRecord[]> {
    const response = await fetch(TRADES_URL, { signal })
    if (!response.ok) {
      throw new Error(`Failed to load trades (HTTP ${response.status})`)
    }
    return response.json()
  },

  createConnection(onTradeAdded: (trade: TradeRecord) => void) {
    return createHubConnection(TRADES_HUB_URL, TRADE_ADDED, onTradeAdded)
  },

  async getRejectionReason(symbol: string, side: string, quantity: number): Promise<string> {
    const query = new URLSearchParams({ symbol, side, quantity: String(quantity) })
    const response = await fetch(`${TRADES_URL}/rejection-reason?${query}`)
    if (!response.ok) {
      throw new Error(`Failed to check trade (HTTP ${response.status})`)
    }
    return response.text()
  },

  async submitTrade(trade: TradeRecordInput): Promise<void> {
    const response = await fetch(TRADES_URL, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(trade),
    })
    if (!response.ok) {
      const status = `HTTP ${response.status} ${response.statusText}`
      const body = await response.text()
      const rejection = response.status === 400 ? readMessage(body) : undefined
      throw new ApiError(`Failed to submit trade (${status})`, body || `${status}: empty response`, rejection)
    }
  },
}
