const TOKEN_KEY = 'taskcontrol_jwt'
const USER_KEY = 'taskcontrol_user'
const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

export function getToken() {
  return localStorage.getItem(TOKEN_KEY)
}

export function getCurrentUser() {
  const raw = localStorage.getItem(USER_KEY)
  if (!raw) return null
  try {
    return JSON.parse(raw)
  } catch {
    return null
  }
}

export function isAuthenticated() {
  return Boolean(getToken())
}

export function getAuthHeaders(extra = {}) {
  const token = getToken()
  return token
    ? { Authorization: `Bearer ${token}`, ...extra }
    : { ...extra }
}

export function logout() {
  localStorage.removeItem(TOKEN_KEY)
  localStorage.removeItem(USER_KEY)
}

export async function login(email, password) {
  let response
  try {
    response = await fetch(`${baseUrl}/api/auth/login`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ email, password })
    })
  } catch {
    const err = new Error('Нет связи с сервером (проверьте запуск backend на http://localhost:5000)')
    err.isNetworkError = true
    throw err
  }

  if (!response.ok) {
    let detail = ''
    try {
      const data = await response.json()
      detail = data?.detail || data?.title || ''
    } catch {
      detail = ''
    }
    const err = new Error(
      detail || (response.status === 401 ? 'Неверный email или пароль' : `Ошибка входа (${response.status})`)
    )
    err.status = response.status
    throw err
  }

  const data = await response.json()
  localStorage.setItem(TOKEN_KEY, data.accessToken)
  localStorage.setItem(USER_KEY, JSON.stringify(data.user))
  return data
}
