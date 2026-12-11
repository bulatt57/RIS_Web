import { mockGetTickets, mockCreateTicket } from './mockTickets.js'

// Issue 1.7: источник данных определяется переменной окружения VITE_USE_MOCK (без хардкода true)
export const USE_MOCK = String(import.meta.env.VITE_USE_MOCK ?? 'false').toLowerCase() === 'true'

const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

export function getAuthToken() {
  return localStorage.getItem('taskcontrol_token') || 'dev-manager'
}

export function setAuthSession(token, user) {
  localStorage.setItem('taskcontrol_token', token)
  if (user) {
    localStorage.setItem('taskcontrol_user', JSON.stringify(user))
  }
}

function authHeaders(extra = {}) {
  return {
    Authorization: `Bearer ${getAuthToken()}`,
    ...extra
  }
}

function createHttpError(status) {
  let message = `Ошибка запроса (${status})`
  if (status === 400) {
    message = 'Проверьте поля'
  } else if (status === 401) {
    message = 'Требуется авторизация'
  } else if (status === 403) {
    message = 'Недостаточно прав для выполнения операции'
  } else if (status === 404) {
    message = 'Запись не найдена'
  } else if (status === 409) {
    message = 'Действие недоступно для текущего статуса поручения'
  } else if (status >= 500) {
    message = 'Сервер не смог обработать запрос'
  }
  const error = new Error(message)
  error.status = status
  return error
}

export async function loginUser(email, password) {
  const response = await fetch(`${baseUrl}/api/auth/login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ email, password })
  })

  if (!response.ok) {
    throw createHttpError(response.status)
  }

  const data = await response.json()
  setAuthSession(data.accessToken, data.user)
  return data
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
    headers: authHeaders()
  })

  if (!response.ok) {
    throw createHttpError(response.status)
  }

  return await response.json()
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
    headers: authHeaders()
  })

  if (!response.ok) {
    throw createHttpError(response.status)
  }

  return await response.json()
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
      headers: authHeaders()
    })
  } catch {
    const networkError = new Error('Нет связи с сервером')
    networkError.isNetworkError = true
    throw networkError
  }

  if (!response.ok) {
    throw createHttpError(response.status)
  }

  return await response.json()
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
      headers: authHeaders({ 'Content-Type': 'application/json' }),
      body: JSON.stringify(body)
    })
  } catch {
    const networkError = new Error('Нет связи с сервером')
    networkError.isNetworkError = true
    throw networkError
  }

  if (!response.ok) {
    throw createHttpError(response.status)
  }

  return await response.json()
}
