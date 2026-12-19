import type { Position } from '../types/Position'
import { request } from '@/shared/api/apiClient'
import { createHubConnection } from '@/shared/api/hubConnection'

const POSITIONS_URL = '/api/position'
const POSITIONS_HUB_URL = '/hubs/positions'
const POSITION_UPDATED = 'PositionUpdated'

export const positionDataService = {
  async getPositions(): Promise<Position[]> {
    const response = await request(POSITIONS_URL, 'Failed to load positions')
    return response.json()
  },

  createConnection(onPositionUpdated: (position: Position, side: string) => void) {
    return createHubConnection(POSITIONS_HUB_URL, POSITION_UPDATED, onPositionUpdated)
  },
}
