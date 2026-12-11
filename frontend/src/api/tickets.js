import { mockGetTickets, mockCreateTicket } from './mockTickets.js'
import { getAuthHeaders, login as authLogin, logout as authLogout } from '../services/authService.js'

// Источник данных управляется через переменную окружения VITE_USE_MOCK (без хардкода true)
export const USE_MOCK = String(import.meta.env.VITE_USE_MOCK ?? 'false').toLowerCase() === 'true'

const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

export { authLogin as loginUser, authLogout as logoutUser }

function createHttpError(status, detail) {
  let message = detail || `Ошибка запроса (${status})`
  if (status === 400 && !detail) {
    message = 'Проверьте поля'
  } else if (status === 401) {
    message = 'Требуется вход в систему (401 Unauthorized)'
  } else if (status === 403) {
    message = detail || 'Недостаточно прав для выполнения операции (403 Forbidden)'
  } else if (status === 404) {
    message = 'Запись не найдена (404 Not Found)'
  } else if (status === 409) {
    message = detail || 'Действие недоступно для текущего статуса поручения (409 Conflict)'
  } else if (status >= 500) {
    message = 'Сервер не смог обработать запрос (500)'
  }
  const error = new Error(message)
  error.status = status
  return error
}

async function handleResponse(response) {
  if (!response.ok) {
    let detail = ''
    try {
      const problem = await response.json()
      detail = problem?.detail || problem?.title || ''
    } catch {
      detail = ''
    }
    throw createHttpError(response.status, detail)
  }
  return await response.json()
}

export async function getDepartments() {
  if (USE_MOCK) {
    return [
      { id: 1, code: 'ACCESS', name: 'Сеть доступа' },
      { id: 2, code: 'TRANSPORT', name: 'Транспортная сеть' },
      { id: 3, code: 'MONITORING', name: 'Мониторинг' },
      { id: 4, code: 'OPERATIONS', name: 'Эксплуатация' }
    ]
  }

  const response = await fetch(`${baseUrl}/api/departments`, {
    headers: getAuthHeaders()
  })
  return await handleResponse(response)
}

export async function getExecutors() {
  if (USE_MOCK) {
    return [
      { id: 2, fullName: 'Тухбатуллин Булат Айдарович', email: 'b.tukhbatullin@tattelecom.local', role: 'Executor' },
      { id: 3, fullName: 'Каримов Айрат Маратович', email: 'a.karimov@tattelecom.local', role: 'Executor' },
      { id: 5, fullName: 'Ибрагимов Тимур Рафаэлевич', email: 't.ibragimov@tattelecom.local', role: 'Executor' }
    ]
  }

  const response = await fetch(`${baseUrl}/api/users`, {
    headers: getAuthHeaders()
  })
  return await handleResponse(response)
}

export async function getTickets() {
  if (USE_MOCK) {
    const response = await mockGetTickets()
    if (!response.ok) {
      throw createHttpError(response.status)
    }
    return response.data
  }

  let response
  try {
    response = await fetch(`${baseUrl}/api/assignments`, {
      headers: getAuthHeaders()
    })
  } catch {
    const networkError = new Error('Нет связи с сервером')
    networkError.isNetworkError = true
    throw networkError
  }

  return await handleResponse(response)
}

export async function createTicket(body) {
  if (USE_MOCK) {
    const response = await mockCreateTicket(body)
    if (!response.ok) {
      throw createHttpError(response.status)
    }
    return response.data
  }

  let response
  try {
    response = await fetch(`${baseUrl}/api/assignments`, {
      method: 'POST',
      headers: getAuthHeaders({ 'Content-Type': 'application/json' }),
      body: JSON.stringify(body)
    })
  } catch {
    const networkError = new Error('Нет связи с сервером')
    networkError.isNetworkError = true
    throw networkError
  }

  return await handleResponse(response)
}

export async function assignTicket(id, assigneeUserId) {
  const response = await fetch(`${baseUrl}/api/assignments/${id}/assignee`, {
    method: 'PATCH',
    headers: getAuthHeaders({ 'Content-Type': 'application/json' }),
    body: JSON.stringify({ assigneeUserId })
  })
  return await handleResponse(response)
}

export async function changeTicketStatus(id, status, cancelReason = null) {
  const payload = cancelReason ? { status, cancelReason } : { status }
  const response = await fetch(`${baseUrl}/api/assignments/${id}/status`, {
    method: 'PATCH',
    headers: getAuthHeaders({ 'Content-Type': 'application/json' }),
    body: JSON.stringify(payload)
  })
  return await handleResponse(response)
}
