import { createRouter, createWebHistory } from 'vue-router'
import InventoryView from '../views/InventoryView.vue'
import CreateOrderView from '../views/CreateOrderView.vue'
import OrderListView from '../views/OrderListView.vue'

const routes = [
  { path: '/', component: InventoryView },
  { path: '/create-order', component: CreateOrderView },
  { path: '/orders', component: OrderListView },
  { path: '/history', component: () => import('../views/TransactionHistoryView.vue') }
]

const router = createRouter({
  history: createWebHistory(),
  routes,
})

export default router