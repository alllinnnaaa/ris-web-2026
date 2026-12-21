
<script setup>
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { login } from '../api/auth'

const router = useRouter()
const route = useRoute()

const username = ref('')
const password = ref('')
const errorText = ref('')
const isSubmitting = ref(false)

async function onLogin() {
  if (isSubmitting.value) return

  errorText.value = ''

  if (!username.value.trim() || !password.value) {
    errorText.value = 'Введите логин и пароль'
    return
  }

  isSubmitting.value = true

  try {
    const user = await login(
      username.value.trim(),
      password.value
    )

    const redirect = route.query.redirect

    if (
      typeof redirect === 'string' &&
      redirect.startsWith('/') &&
      !redirect.startsWith('//')
    ) {
      const resolved = router.resolve(redirect)

      if (
        !resolved.meta.roles ||
        resolved.meta.roles.includes(user.role)
      ) {
        await router.push(redirect)
        return
      }
    }

    await router.push('/')
  } catch (error) {
    errorText.value = error.message === 'Failed to fetch'
      ? 'Не удалось подключиться к серверу'
      : error.message
  } finally {
    isSubmitting.value = false
  }
}
</script>

<template>
  <main>
    <section class="card">
      <h2>Вход в систему</h2>

      <form @submit.prevent="onLogin">
        <label for="login">Логин</label>
        <input
          id="login"
          v-model="username"
          name="login"
          autocomplete="username"
          required
        />

        <label for="password">Пароль</label>
        <input
          id="password"
          v-model="password"
          name="password"
          type="password"
          autocomplete="current-password"
          required
        />

        <p v-if="errorText" class="notice notice-error">
          {{ errorText }}
        </p>

        <button
          type="submit"
          class="primary"
          :disabled="isSubmitting"
        >
          {{ isSubmitting ? 'Выполняется вход...' : 'Войти' }}
        </button>
      </form>
    </section>
  </main>
</template>
