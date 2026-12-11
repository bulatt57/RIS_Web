<template>
  <section class="card">
    <div class="toolbar">
      <div>
        <h2>Реестр поручений ЕЦУиМС</h2>
        <p class="muted" v-if="currentUser">
          Пользователь: <strong>{{ currentUser.fullName }}</strong> ({{ currentUser.role }})
        </p>
        <p class="muted" v-else>
          Вы не авторизованы. <router-link to="/login">Войти в систему</router-link>
        </p>
      </div>
      <div class="toolbar-actions">
        <router-link v-if="currentUser?.role === 'Manager'" to="/new" class="btn primary">
          + Создать поручение
        </router-link>
        <button type="button" class="btn" @click="loadList" :disabled="loading">Обновить</button>
        <router-link to="/login" class="btn">Сменить пользователя</router-link>
      </div>
    </div>

    <p v-if="feedback" class="success">{{ feedback }}</p>
    <div v-if="errorMessage" class="error-box">
      <span>{{ errorMessage }}</span>
      <router-link v-if="authError" to="/login" class="inline-link">Перейти на страницу входа (/login)</router-link>
    </div>

    <p v-if="loading" class="muted">Загрузка списка поручений...</p>

    <div v-else-if="tickets.length > 0" class="table-wrap">
      <table class="table">
        <thead>
          <tr>
            <th>ID</th>
            <th>Номер</th>
            <th>Заголовок и описание</th>
            <th>Подразделение</th>
            <th>Статус</th>
            <th>Исполнитель</th>
            <th>Действия</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="item in tickets" :key="item.id">
            <td><code>#{{ item.id }}</code></td>
            <td><strong>{{ item.number }}</strong></td>
            <td>
              <div class="title-cell">{{ item.title }}</div>
              <div class="desc-cell">{{ item.description }}</div>
            </td>
            <td>{{ departmentName(item.departmentId) }}</td>
            <td><span class="badge" :data-status="item.status">{{ item.status }}</span></td>
            <td>{{ executorLabel(item.assigneeUserId) }}</td>
            <td class="row-actions">
              <div
                v-if="currentUser?.role === 'Manager' && item.status !== 'Closed' && item.status !== 'Cancelled'"
                class="action-group"
              >
                <select v-model.number="selectedAssignee[item.id]">
                  <option :value="0" disabled>Исполнитель</option>
                  <option v-for="ex in executors" :key="ex.id" :value="ex.id">
                    #{{ ex.id }} — {{ ex.fullName }}
                  </option>
                </select>
                <button type="button" class="btn small" @click="handleAssign(item.id)">Назначить</button>
              </div>

              <button
                v-if="currentUser?.role === 'Executor' && item.assigneeUserId === currentUser.id && item.status === 'New'"
                type="button"
                class="btn small primary"
                @click="handleStatus(item.id, 'InProgress')"
              >
                Взять в работу (InProgress)
              </button>

              <button
                v-if="(currentUser?.role === 'Executor' && item.assigneeUserId === currentUser.id || currentUser?.role === 'Manager') && item.status === 'InProgress'"
                type="button"
                class="btn small"
                @click="handleStatus(item.id, 'Closed')"
              >
                Закрыть (Closed)
              </button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <p v-else-if="!errorMessage" class="muted">Поручений пока нет (200 OK, пустой список []).</p>
  </section>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue'
import { getCurrentUser } from '../services/authService.js'
import { getTickets, getDepartments, getExecutors, assignTicket, changeTicketStatus } from '../api/tickets.js'

const currentUser = ref(getCurrentUser())
const tickets = ref([])
const departments = ref([])
const executors = ref([])
const selectedAssignee = reactive({})
const loading = ref(false)
const errorMessage = ref('')
const authError = ref(false)
const feedback = ref('')

function departmentName(id) {
  const found = departments.value.find((d) => d.id === id)
  return found ? found.name : `Подразделение #${id}`
}

function executorLabel(userId) {
  if (!userId) return 'Не назначен'
  const found = executors.value.find((u) => u.id === userId)
  return found ? `#${found.id} (${found.fullName})` : `Исполнитель #${userId}`
}

async function loadList() {
  loading.value = true
  errorMessage.value = ''
  authError.value = false
  currentUser.value = getCurrentUser()
  try {
    const [loadedTickets, loadedDeps] = await Promise.all([getTickets(), getDepartments()])
    tickets.value = loadedTickets
    departments.value = loadedDeps

    if (currentUser.value?.role === 'Manager') {
      executors.value = await getExecutors()
      for (const t of tickets.value) {
        if (!selectedAssignee[t.id]) {
          selectedAssignee[t.id] = t.assigneeUserId || (executors.value[0]?.id ?? 0)
        }
      }
    }
  } catch (err) {
    errorMessage.value = err.message || 'Ошибка загрузки поручений'
    authError.value = err.status === 401
  } finally {
    loading.value = false
  }
}

async function handleAssign(id) {
  feedback.value = ''
  errorMessage.value = ''
  const userId = selectedAssignee[id]
  if (!userId) {
    errorMessage.value = 'Выберите исполнителя перед назначением'
    return
  }
  try {
    const updated = await assignTicket(id, userId)
    feedback.value = `Поручению #${updated.id} (${updated.number}) назначен исполнитель #${updated.assigneeUserId}`
    await loadList()
  } catch (err) {
    errorMessage.value = err.message || 'Ошибка назначения исполнителя'
  }
}

async function handleStatus(id, status) {
  feedback.value = ''
  errorMessage.value = ''
  try {
    const updated = await changeTicketStatus(id, status)
    feedback.value = `Поручение #${updated.id} (${updated.number}) переведено в статус ${updated.status}`
    await loadList()
  } catch (err) {
    errorMessage.value = err.message || 'Ошибка смены статуса'
  }
}

onMounted(loadList)
</script>

<style scoped>
.card { background: #fff; border: 1px solid #d8dee9; border-radius: 8px; padding: 20px; }
.toolbar { display: flex; justify-content: space-between; align-items: center; gap: 12px; flex-wrap: wrap; margin-bottom: 16px; }
.toolbar h2 { margin: 0 0 4px; }
.toolbar-actions { display: flex; gap: 8px; flex-wrap: wrap; }
.muted { color: #5c6773; margin: 4px 0; }
.success { background: #e8f5e9; color: #1b5e20; padding: 10px 12px; border-radius: 6px; margin: 12px 0; }
.error-box { background: #ffebee; color: #b71c1c; padding: 10px 12px; border-radius: 6px; margin: 12px 0; display: flex; gap: 12px; align-items: center; flex-wrap: wrap; }
.inline-link { color: #0d47a1; font-weight: 600; }
.table-wrap { overflow-x: auto; }
.table { width: 100%; border-collapse: collapse; font-size: 14px; }
.table th, .table td { border-bottom: 1px solid #e5e9f0; padding: 10px 8px; text-align: left; vertical-align: top; }
.table th { background: #f8fafc; font-weight: 600; }
.title-cell { font-weight: 600; margin-bottom: 2px; }
.desc-cell { color: #4c566a; font-size: 13px; max-width: 340px; word-break: break-word; }
.badge { display: inline-block; padding: 2px 8px; border-radius: 12px; font-size: 12px; font-weight: 600; background: #eceff4; }
.badge[data-status="New"] { background: #e3f2fd; color: #0d47a1; }
.badge[data-status="InProgress"] { background: #fff3e0; color: #e65100; }
.badge[data-status="Closed"] { background: #e8f5e9; color: #1b5e20; }
.badge[data-status="Cancelled"] { background: #eceff1; color: #455a64; }
.row-actions { display: flex; flex-direction: column; gap: 6px; min-width: 220px; }
.action-group { display: flex; gap: 6px; align-items: center; }
.action-group select { max-width: 170px; padding: 4px; }
.btn { display: inline-block; padding: 7px 12px; border: 1px solid #cbd5e1; border-radius: 6px; background: #fff; color: #1e293b; text-decoration: none; cursor: pointer; font-size: 14px; }
.btn.primary { background: #1d4ed8; border-color: #1d4ed8; color: #fff; }
.btn.small { padding: 4px 8px; font-size: 13px; }
.btn:disabled { opacity: 0.6; cursor: not-allowed; }
</style>
