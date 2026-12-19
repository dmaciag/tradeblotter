import { createRouter, createWebHistory } from 'vue-router'
import PositionsView from '../views/PositionsView.vue'
import TradeBlotterView from '../views/TradeBlotterView.vue'

export const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', name: 'trade-blotter', component: TradeBlotterView },
    { path: '/positions', name: 'positions', component: PositionsView },
  ],
})
