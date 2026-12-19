import { createRouter, createWebHistory } from 'vue-router'
import { PositionsView } from '@/features/positions'
import { TradeBlotterView } from '@/features/trades'

export const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', name: 'trade-blotter', component: TradeBlotterView },
    { path: '/positions', name: 'positions', component: PositionsView },
  ],
})
