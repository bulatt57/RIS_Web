<template>
  <section class="card">
    <h2>Вход в систему TaskControl</h2>
    <p class="subtitle">ПАО «Таттелеком» · Единый центр управления и мониторинга сети (ЕЦУиМС)</p>

    <div v-if="activeUser" class="session-box">
      <p>
        Текущий пользователь:
        <strong>{{ activeUser.fullName }}</strong>
        ({{ activeUser.role }})
      </p>
      <button type="button" class="secondary" @click="handleLogout">Выйти из учётной записи</button>
    </div>

    <form @submit.prevent="handleLogin" class="form">
      <label>
        Корпоративный Email
        <input
          v-model.trim="email"
          type="email"
          required
          autocomplete="username"
          placeholder="r.salikhov@tattelecom.local"
        />
      </label>

      <label>
        Пароль
        <input
          v-model="password"
          type="password"
          required
          autocomplete="current-password"
          placeholder="Введите пароль"
        />
      </label>

      <p v-if="errorMessage" class="error">{{ errorMessage }}</p>
      <p v-if="successMessage" class="success">{{ successMessage }}</p>

      <button type="submit" :disabled="isSubmitting">
        {{ isSubmitting ? 'Выполняется вход...' : 'Войти' }}
      </button>
    </form>

    <div class="hint">
      <p><strong>Учебные учётные записи (только учебный контур):</strong></p>
      <div class="quick-accounts">
        <button type="button" @click="fillAccount('r.salikhov@tattelecom.local', 'Manager123!')">
          Руководитель (Manager)
        </button>
        <button type="button" @click="fillAccount('b.tukhbatullin@tattelecom.local', 'Executor123!')">
          Исполнитель №1 (Executor)
        </button>
        <button type="button" @click="fillAccount('a.karimov@tattelecom.local', 'Executor123!')">
          Исполнитель №2 (Executor)
        </button>
        <button type="button" @click="fillAccount('a.zaripova@tattelecom.local', 'Viewer123!')">
          Наблюдатель (Viewer)
        </button>
      </div>
    </div>
  </section>
</template>

<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { login, logout, getCurrentUser } from '../services/authService.js'

const router = useRouter()
const email = ref('r.salikhov@tattelecom.local')
const password = ref('')
const errorMessage = ref('')
const successMessage = ref('')
const isSubmitting = ref(false)
const activeUser = ref(getCurrentUser())

function fillAccount(demoEmail, demoPassword) {
  email.value = demoEmail
  password.value = demoPassword
  errorMessage.value = ''
}

function handleLogout() {
  logout()
  activeUser.value = null
  successMessage.value = 'Вы вышли из системы. Теперь запросы без входа вернут 401.'
}

async function handleLogin() {
  errorMessage.value = ''
  successMessage.value = ''
  isSubmitting.value = true
  try {
    const res = await login(email.value, password.value)
    activeUser.value = res.user
    successMessage.value = `Вход выполнен: ${res.user.fullName} (${res.user.role})`
    setTimeout(() => router.push('/'), 500)
  } catch (err) {
    errorMessage.value = err.message || 'Ошибка аутентификации'
  } finally {
    isSubmitting.value = false
  }
}
</script>
