
<script setup>
import { ref, onMounted } from 'vue'
import TicketTable from '../components/TicketTable.vue'
import { items } from '../ticketsStore'
import {
  getTickets,
  getCurrentUser,
  describeError
} from '../api/tickets'

const state = ref('loading')
const errorText = ref('')
const currentUser = ref(null)

async function load() {
  state.value = 'loading'
  errorText.value = ''

  try {
    const [tickets, user] = await Promise.all([
      getTickets(),
      getCurrentUser()
    ])

    items.value = tickets
    currentUser.value = user
    state.value = tickets.length ? 'data' : 'empty'
  } catch (e) {
    errorText.value = describeError(e)
    state.value = 'error'
  }
}

onMounted(load)
</script>

<template>
  <main>
    <section class="card">
      <h2>Список заявок</h2>

      <p v-if="state === 'loading'" class="notice">
        Загрузка…
      </p>

      <div v-else-if="state === 'error'">
        <p class="notice notice-error">{{ errorText }}</p>
        <button type="button" class="primary" @click="load">
          Повторить
        </button>
      </div>

      <p v-else-if="state === 'empty'" class="notice">
        Записей пока нет
      </p>

      <TicketTable
        v-else
        :items="items"
        :role="currentUser.role"
        :user-id="currentUser.id"
        @updated="load"
      />
    </section>
  </main>
</template>
