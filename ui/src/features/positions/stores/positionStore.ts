import { defineStore } from 'pinia'
import { computed, shallowRef } from 'vue'
import { positionDataService } from '../services/positionDataService'
import type { Position } from '../types/Position'
import { createLiveFeed } from '@/shared/live-feed/liveFeed'

interface PositionUpdate {
  position: Position
  side: string
}

export const usePositionStore = defineStore('positions', () => {
  const positionsBySymbol = shallowRef(new Map<string, Position>())
  const positions = computed(() => [...positionsBySymbol.value.values()])
  const sidesToFlash = new Map<string, string>()

  const feed = createLiveFeed<Position, PositionUpdate>({
    name: 'positions',
    createConnection: (onUpdate) => positionDataService.createConnection((position, side) => onUpdate({ position, side })),
    load: () => positionDataService.getPositions(),
    applyLoaded(items) {
      sidesToFlash.clear()
      positionsBySymbol.value = new Map(items.map((position) => [position.symbol, position]))
    },
    applyUpdate({ position, side }) {
      sidesToFlash.set(position.symbol, side)
      positionsBySymbol.value = new Map(positionsBySymbol.value).set(position.symbol, position)
    },
  })

  function takeSidesToFlash() {
    const sides = [...sidesToFlash]
    sidesToFlash.clear()
    return sides
  }

  return { positions, takeSidesToFlash, ...feed }
})

if (import.meta.hot) {
  import.meta.hot.accept(() => window.location.reload())
}
