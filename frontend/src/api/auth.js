
import { ref } from 'vue'

const TOKEN_KEY = 'energy_tickets_token'
const USER_KEY = 'energy_tickets_user'

const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

function readStoredUser() {
  const value = sessionStorage.getItem(USER_KEY)

  if (!value) return null

  try {
    return JSON.parse(value)
  } catch {
    return null
  }
}

export const currentUser = ref(readStoredUser())

export function getToken() {
  return sessionStorage.getItem(TOKEN_KEY)
}

export function getUser() {
  return currentUser.value
}

export function isAuthenticated() {
  return Boolean(getToken() && getUser())
}

export function saveSession(data) {
  sessionStorage.setItem(TOKEN_KEY, data.token)

  const user = {
    username: data.username,
    fullName: data.fullName,
    role: data.role,
    expiresAt: data.expiresAt
  }

  sessionStorage.setItem(USER_KEY, JSON.stringify(user))
  currentUser.value = user
}

export function clearSession() {
  sessionStorage.removeItem(TOKEN_KEY)
  sessionStorage.removeItem(USER_KEY)
  currentUser.value = null
}

export async function login(username, password) {
  const response = await fetch(`${baseUrl}/api/auth/login`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json'
    },
    body: JSON.stringify({ username, password })
  })

  let data = null

  try {
    data = await response.json()
  } catch {
    data = null
  }

  if (!response.ok) {
    throw new Error(data?.error || `Ошибка входа: ${response.status}`)
  }

  saveSession(data)

  return data
}

export function logout() {
  clearSession()
}
