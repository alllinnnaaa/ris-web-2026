
<script setup>
import { computed } from 'vue'
import { useRouter } from 'vue-router'
import { getUser, logout } from '../api/auth'

const router = useRouter()

const user = computed(() => getUser())

const roleName = computed(() => {
  if (user.value?.role === 'dispatcher') return 'Диспетчер'
  if (user.value?.role === 'engineer') return 'Инженер'
  return ''
})

function onLogout() {
  logout()
  router.push('/login')
}
</script>

<template>
  <header class="top">
    <div class="top-inner">
      <h1>Аномалии энергопотребления</h1>

      <nav class="main-nav">
        <template v-if="user">
          <router-link
            to="/"
            exact-active-class="active"
            class="nav-link"
          >
            Список заявок
          </router-link>

          <router-link
            v-if="user.role === 'dispatcher'"
            to="/new"
            exact-active-class="active"
            class="nav-link"
          >
            Создать заявку
          </router-link>

          <span class="user-info">
            {{ user.fullName }} ({{ roleName }})
          </span>

          <button type="button" class="logout-button" @click="onLogout">
            Выйти
          </button>
        </template>

        <router-link
          v-else
          to="/login"
          exact-active-class="active"
          class="nav-link"
        >
          Вход
        </router-link>
      </nav>
    </div>
  </header>
</template>

<style scoped>
.main-nav {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 24px;
}

.nav-link {
  display: inline-flex;
  align-items: center;
  min-height: 42px;
  padding: 8px 0;
  color: #475569;
  text-decoration: none;
  border-bottom: 3px solid transparent;
  transition: color 0.2s, border-color 0.2s;
}

.nav-link:hover {
  color: #0f766e;
}

.nav-link.active {
  color: #0f766e;
  font-weight: 700;
  border-bottom-color: #0f766e;
}

.user-info {
  color: #475569;
}

.logout-button {
  padding: 8px 14px;
  border: 1px solid #cbd5e1;
  border-radius: 6px;
  background: white;
  color: #334155;
}

.logout-button:hover {
  background: #f1f5f9;
}
</style>
