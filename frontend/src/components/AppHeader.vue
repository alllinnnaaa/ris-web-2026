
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

      <nav>
        <template v-if="user">
          <router-link to="/">Список заявок</router-link>

          <router-link
            v-if="user.role === 'dispatcher'"
            to="/new"
          >
            Создать заявку
          </router-link>

          <span>
            {{ user.fullName }} ({{ roleName }})
          </span>

          <button type="button" @click="onLogout">
            Выйти
          </button>
        </template>

        <router-link v-else to="/login">
          Вход
        </router-link>
      </nav>
    </div>
  </header>
</template>
