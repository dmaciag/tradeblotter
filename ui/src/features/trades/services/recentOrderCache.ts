import type { TradeRecordInput } from '../types/TradeRecordInput'
import { configurationDataService } from '@/shared/api/configurationDataService'

export interface RecentOrder extends TradeRecordInput {
  submittedAt: number
}

const STORAGE_KEY = 'recentOrders'
const WARNING_MINUTES_KEY = 'DuplicateOrderWarningMinutes'
const DEFAULT_WARNING_MINUTES = 5

function readAll(): RecentOrder[] {
  try {
    const orders = JSON.parse(localStorage.getItem(STORAGE_KEY) ?? '[]')
    return Array.isArray(orders) ? orders : []
  } catch {
    return []
  }
}

async function getWindowMs(): Promise<number> {
  const value = await configurationDataService.getValue(WARNING_MINUTES_KEY).catch(() => '')
  const minutes = value === '' ? NaN : Number(value)
  return (minutes >= 0 ? minutes : DEFAULT_WARNING_MINUTES) * 60_000
}

export const recentOrderCache = {
  async findDuplicate(order: TradeRecordInput): Promise<RecentOrder | undefined> {
    const oldestAllowed = Date.now() - (await getWindowMs())
    return readAll()
      .filter(
        (recent) =>
          recent.submittedAt > oldestAllowed &&
          recent.symbol === order.symbol &&
          recent.side === order.side &&
          recent.quantity === order.quantity,
      )
      .at(-1)
  },

  async add(order: TradeRecordInput): Promise<void> {
    const submittedAt = Date.now()
    const oldestAllowed = submittedAt - (await getWindowMs())
    const recent = readAll().filter((entry) => entry.submittedAt > oldestAllowed)
    try {
      localStorage.setItem(STORAGE_KEY, JSON.stringify([...recent, { ...order, submittedAt }]))
    } catch {
      return
    }
  },
}
