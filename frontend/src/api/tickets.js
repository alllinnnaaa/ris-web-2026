
import { getToken, clearSession } from './auth'

const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

export class ApiError extends Error {
  constructor(status, data) {
    super(`HTTP ${status}`)
    this.status = status
    this.data = data
  }
}

async function request(path, options = {}) {
  const headers = {
    ...(options.headers || {})
  }

  const token = getToken()

  if (token) {
    headers.Authorization = `Bearer ${token}`
  }

  const response = await fetch(`${baseUrl}${path}`, {
    ...options,
    headers
  })

  let data = null

  try {
    data = await response.json()
  } catch {
    data = null
  }

  if (response.status === 401) {
    clearSession()

    if (window.location.pathname !== '/login') {
      window.location.href = '/login'
    }
  }

  if (!response.ok) {
    throw new ApiError(response.status, data)
  }

  return data
}

export function getTickets() {
  return request('/api/tickets')
}

export function getCurrentUser() {
  return request('/api/tickets/current-user')
}

export function getEngineers() {
  return request('/api/tickets/engineers')
}

export function createTicket(body) {
  return request('/api/tickets', {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json'
    },
    body: JSON.stringify(body)
  })
}

export function assignAssignee(ticketId, assigneeUserId) {
  return request(`/api/tickets/${ticketId}/assignee`, {
    method: 'PATCH',
    headers: {
      'Content-Type': 'application/json'
    },
    body: JSON.stringify({ assigneeUserId })
  })
}

export function changeTicketStatus(ticketId, status) {
  return request(`/api/tickets/${ticketId}/status`, {
    method: 'PATCH',
    headers: {
      'Content-Type': 'application/json'
    },
    body: JSON.stringify({ status })
  })
}

export function describeError(error) {
  if (error instanceof ApiError) {
    if (error.status === 400) {
      return error.data?.error || 'Проверьте введённые данные'
    }

    if (error.status === 401) return 'Необходимо войти в систему'
    if (error.status === 403) return 'У вас недостаточно прав для этого действия'
    if (error.status === 404) return 'Запись не найдена'

    if (error.status === 409) {
      return error.data?.error || 'Недопустимое изменение статуса'
    }

    if (error.status >= 500) return 'Сервер не смог обработать запрос'

    return `Запрос отклонён (код ${error.status})`
  }

  return error.message || 'Нет связи с сервером'
}
