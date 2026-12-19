// Mirrors api/TradeBlotter.Api/Models/TradeRecord.cs as serialized to JSON.
export interface TradeRecord {
  id: number
  symbol: string
  side: string
  quantity: number
  price: number
  timestamp: string // ISO 8601
}
