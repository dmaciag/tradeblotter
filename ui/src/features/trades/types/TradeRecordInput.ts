import type { TradeRecord } from './TradeRecord'

export type TradeRecordInput = Omit<TradeRecord, 'id' | 'timestamp'>
