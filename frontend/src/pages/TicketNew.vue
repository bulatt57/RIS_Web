<template>
  <section class="card">
    <h2>Новое поручение руководителя</h2>

    <form @submit.prevent="submitForm" class="form">
      <label>
        Заголовок поручения (5–80 символов)
        <input
          v-model.trim="title"
          type="text"
          minlength="5"
          maxlength="80"
          required
          placeholder="Например: Проверить резервный канал связи на узле Б"
        />
      </label>

      <label>
        Подразделение ЕЦУиМС
        <select v-model.number="departmentId" required :disabled="loadingDepartments">
          <option :value="0" disabled>
            {{ loadingDepartments ? 'Загрузка подразделений...' : 'Выберите подразделение' }}
          </option>
          <option v-for="dep in departments" :key="dep.id" :value="dep.id">
            {{ dep.name }} ({{ dep.code }})
          </option>
        </select>
      </label>

      <label>
        Срок исполнения (dueDate)
        <input v-model="dueDateLocal" type="datetime-local" />
      </label>

      <label>
        Описание задачи (10–500 символов)
        <textarea
          v-model.trim="description"
          rows="4"
          minlength="10"
          maxlength="500"
          required
          placeholder="Подробно опишите задачу, объект сети и ожидаемый результат"
        ></textarea>
      </label>

      <p v-if="errorMessage" class="error">{{ errorMessage }}</p>

      <div class="actions">
        <button type="submit" class="btn primary" :disabled="isSubmitting">
          {{ isSubmitting ? 'Сохранение...' : 'Создать поручение' }}
        </button>
        <router-link to="/" class="btn">К списку поручений</router-link>
      </div>
    </form>

    <div v-if="createdTicket" class="created-preview">
      <h3>Создано поручение #{{ createdTicket.id }} · {{ createdTicket.number }}</h3>
      <p><strong>ID:</strong> <code>{{ createdTicket.id }}</code></p>
      <p><strong>Номер:</strong> <code>{{ createdTicket.number }}</code></p>
      <p><strong>Заголовок:</strong> {{ createdTicket.title }}</p>
      <p><strong>Статус:</strong> {{ createdTicket.status }}</p>
      <p><strong>Описание:</strong> {{ createdTicket.description }}</p>
    </div>
  </section>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { createTicket, getDepartments } from '../api/tickets.js'

const title = ref('')
const departmentId = ref(0)
const dueDateLocal = ref('')
const description = ref('')
const departments = ref([])
const loadingDepartments = ref(false)
const isSubmitting = ref(false)
const errorMessage = ref('')
const createdTicket = ref(null)

onMounted(async () => {
  loadingDepartments.value = true
  try {
    departments.value = await getDepartments()
    if (departments.value.length > 0) {
      departmentId.value = departments.value[0].id
    }
  } catch (err) {
    errorMessage.value = err.message || 'Не удалось загрузить подразделения (войдите через /login)'
  } finally {
    loadingDepartments.value = false
  }
})

async function submitForm() {
  if (isSubmitting.value) return
  errorMessage.value = ''
  createdTicket.value = null

  if (title.value.length < 5 || title.value.length > 80) {
    errorMessage.value = 'Заголовок должен содержать от 5 до 80 символов'
    return
  }
  if (!departmentId.value || departmentId.value <= 0) {
    errorMessage.value = 'Выберите подразделение из списка'
    return
  }
  if (description.value.length < 10 || description.value.length > 500) {
    errorMessage.value = 'Описание должно содержать от 10 до 500 символов'
    return
  }

  isSubmitting.value = true
  try {
    const payload = {
      title: title.value,
      departmentId: departmentId.value,
      description: description.value,
      dueDate: dueDateLocal.value ? new Date(dueDateLocal.value).toISOString() : null
    }
    createdTicket.value = await createTicket(payload)
    title.value = ''
    description.value = ''
  } catch (err) {
    errorMessage.value = err.message || 'Ошибка при создании поручения'
  } finally {
    isSubmitting.value = false
  }
}
</script>

<style scoped>
.card { background: #fff; border: 1px solid #d8dee9; border-radius: 8px; padding: 20px; max-width: 720px; }
.form { display: flex; flex-direction: column; gap: 14px; }
.form label { display: flex; flex-direction: column; gap: 6px; font-weight: 500; font-size: 14px; }
.form input, .form select, .form textarea { padding: 8px 10px; border: 1px solid #cbd5e1; border-radius: 6px; font-size: 14px; font-family: inherit; }
.actions { display: flex; gap: 10px; align-items: center; }
.btn { display: inline-block; padding: 8px 14px; border: 1px solid #cbd5e1; border-radius: 6px; background: #fff; color: #1e293b; text-decoration: none; cursor: pointer; font-size: 14px; }
.btn.primary { background: #1d4ed8; border-color: #1d4ed8; color: #fff; }
.error { background: #ffebee; color: #b71c1c; padding: 10px 12px; border-radius: 6px; margin: 0; }
.created-preview { margin-top: 20px; padding: 14px; border: 1px solid #a5d6a7; background: #f1f8e9; border-radius: 6px; }
.created-preview h3 { margin: 0 0 8px; }
.created-preview p { margin: 4px 0; }
</style>
