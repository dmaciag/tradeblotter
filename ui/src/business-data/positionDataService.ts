import type { Position } from '../types/Position'
import { createHubConnection } from './hubConnection'

const POSITIONS_URL = '/api/position'
const POSITIONS_HUB_URL = '/hubs/positions'
const POSITION_UPDATED = 'PositionUpdated'

export const positionDataService = {
  async getPositions(): Promise<Position[]> {
    const response = await fetch(POSITIONS_URL)
    if (!response.ok) {
      throw new Error(`Failed to load positions (HTTP ${response.status})`)
    }
    return response.json()
  },

  createConnection(onPositionUpdated: (position: Position, side: string) => void) {
    return createHubConnection(POSITIONS_HUB_URL, POSITION_UPDATED, onPositionUpdated)
  },
}
