// Mirrors api/TradeBlotter.Api/Models/Position.cs as serialized to JSON.
export interface Position {
  symbol: string
  currentNetPosition: number // long on the API
  averageCost: number // decimal on the API
}
