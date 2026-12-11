import { mockGetTickets, mockCreateTicket } from './mockTickets.js'
import { getAuthHeaders, login as authLogin, logout as authLogout } from '../services/authService.js'

export const USE_MOCK = String(import.meta.env.VITE_USE_MOCK ?? 'false').toLowerCase() === 'true'

const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

export { authLogin as loginUser, authLogout as logoutUser }

function createHttpError(status, detail) {
  let message = detail || `Ошибка запроса (${status})`
  if (status === 400 && !detail) message = 'Проверьте корректность заполнения полей'
  else if (status === 401) message = detail || 'Требуется вход в систему (401 Unauthorized)'
  else if (status === 403) message = detail || 'Недостаточно прав для выполнения действия (403 Forbidden)'
  else if (status === 404) message = detail || 'Запись не найдена (404 Not Found)'
  else if (status === 409) message = detail || 'Действие противоречит текущему состоянию поручения (409 Conflict)'
  else if (status >= 500) message = 'Сервер не смог обработать запрос (500)'
  const error = new Error(message)
  error.status = status
  return error
}

async function parseResponse(response) {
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

async function apiFetch(path, options = {}) {
  let response
  try {
    response = await fetch(`${baseUrl}${path}`, {
      ...options,
      headers: getAuthHeaders(options.headers || {})
    })
  } catch {
    const networkError = new Error('Нет связи с сервером (проверьте http://localhost:5000 и CORS)')
    networkError.isNetworkError = true
    throw networkError
  }
  return await parseResponse(response)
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
  return await apiFetch('/api/departments')
}

export async function getExecutors() {
  if (USE_MOCK) {
    return [
      { id: 2, fullName: 'Тухбатуллин Булат Айдарович', email: 'b.tukhbatullin@tattelecom.local', role: 'Executor' },
      { id: 3, fullName: 'Каримов Айрат Маратович', email: 'a.karimov@tattelecom.local', role: 'Executor' },
      { id: 5, fullName: 'Ибрагимов Тимур Рафаэлевич', email: 't.ibragimov@tattelecom.local', role: 'Executor' }
    ]
  }
  return await apiFetch('/api/users')
}

export async function getTickets() {
  if (USE_MOCK) {
    const response = await mockGetTickets()
    if (!response.ok) throw createHttpError(response.status)
    return response.data
  }
  return await apiFetch('/api/assignments')
}

export async function getTicketById(id) {
  if (USE_MOCK) {
    const list = await getTickets()
    const item = list.find((x) => x.id === Number(id))
    if (!item) throw createHttpError(404)
    return item
  }
  return await apiFetch(`/api/assignments/${id}`)
}

export async function createTicket(body) {
  if (USE_MOCK) {
    const response = await mockCreateTicket(body)
    if (!response.ok) throw createHttpError(response.status)
    return response.data
  }
  return await apiFetch('/api/assignments', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body)
  })
}

export async function assignTicket(id, assigneeUserId) {
  return await apiFetch(`/api/assignments/${id}/assignee`, {
    method: 'PATCH',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ assigneeUserId })
  })
}

export async function changeTicketStatus(id, status, cancelReason = null) {
  const payload = cancelReason ? { status, cancelReason } : { status }
  return await apiFetch(`/api/assignments/${id}/status`, {
    method: 'PATCH',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload)
  })
}
