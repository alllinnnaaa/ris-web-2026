
import { createRouter, createWebHistory } from 'vue-router'
import TicketList from './pages/TicketList.vue'
import TicketNew from './pages/TicketNew.vue'
import Login from './pages/Login.vue'
import { isAuthenticated, getUser } from './api/auth'

const routes = [
  {
    path: '/',
    component: TicketList,
    meta: {
      requiresAuth: true
    }
  },
  {
    path: '/new',
    component: TicketNew,
    meta: {
      requiresAuth: true,
      roles: ['dispatcher']
    }
  },
  {
    path: '/login',
    component: Login,
    meta: {
      guestOnly: true
    }
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

router.beforeEach((to) => {
  const authenticated = isAuthenticated()
  const user = getUser()

  if (to.meta.requiresAuth && !authenticated) {
    return {
      path: '/login',
      query: { redirect: to.fullPath }
    }
  }

  if (to.meta.guestOnly && authenticated) {
    return '/'
  }

  if (
    to.meta.roles &&
    (!user || !to.meta.roles.includes(user.role))
  ) {
    return '/'
  }

  return true
})

export default router
