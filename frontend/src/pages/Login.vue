<template>
  <section class="card">
    <!-- Авторизация сотрудников ЕЦУиМС (Manager, Executor, Viewer) — Issue 1.2 -->
    <h2>Вход в систему TaskControl</h2>
    <p class="subtitle">ПАО «Таттелеком» · Единый центр управления и мониторинга сети (ЕЦУиМС)</p>

    <form @submit.prevent="handleLogin" class="form">
      <label>
        Корпоративный Email
        <input v-model.trim="email" type="email" required placeholder="r.salikhov@tattelecom.local" />
      </label>

      <label>
        Пароль
        <input v-model="password" type="password" required placeholder="Введите пароль" />
      </label>

      <p v-if="errorMessage" class="error">{{ errorMessage }}</p>
      <p v-if="successMessage" class="success">{{ successMessage }}</p>

      <button type="submit" :disabled="isSubmitting">
        {{ isSubmitting ? 'Вход...' : 'Войти' }}
      </button>
    </form>

    <div class="hint">
      <strong>Учебные учётные записи (роли ТЗ: Manager, Executor, Viewer):</strong>
      <ul>
        <li><code>r.salikhov@tattelecom.local</code> / <code>manager123</code> (Manager — руководитель)</li>
        <li><code>b.tukhbatullin@tattelecom.local</code> / <code>exec123</code> (Executor — исполнитель)</li>
        <li><code>a.zaripova@tattelecom.local</code> / <code>viewer123</code> (Viewer — наблюдатель)</li>
      </ul>
    </div>
  </section>
</template>

<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { loginUser } from '../api/tickets.js'

const router = useRouter()
const email = ref('r.salikhov@tattelecom.local')
const password = ref('manager123')
const errorMessage = ref('')
const successMessage = ref('')
const isSubmitting = ref(false)

async function handleLogin() {
  errorMessage.value = ''
  successMessage.value = ''
  isSubmitting.value = true
  try {
    const res = await loginUser(email.value, password.value)
    successMessage.value = `Выполнен вход: ${res.user.fullName} (${res.user.role})`
    setTimeout(() => router.push('/'), 400)
  } catch (err) {
    errorMessage.value = err.message || 'Ошибка авторизации'
  } finally {
    isSubmitting.value = false
  }
}
</script>
