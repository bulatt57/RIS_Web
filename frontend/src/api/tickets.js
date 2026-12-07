import { mockGetTickets, mockCreateTicket } from './mockTickets.js'

// Issue #7 (1.7): источник данных управляется через переменную окружения VITE_USE_MOCK (без хардкода true)
export const USE_MOCK = String(import.meta.env.VITE_USE_MOCK ?? 'false').toLowerCase() === 'true'

const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

function createHttpError(status) {
  let message = `Ошибка запроса (${status})`
  if (status === 400) {
    message = 'Проверьте поля'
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
    response = await fetch(`${baseUrl}/api/assignments`)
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
      headers: { 'Content-Type': 'application/json' },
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
