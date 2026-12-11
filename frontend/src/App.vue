<template>
  <div class="app-shell">
    <header class="topbar">
      <div class="brand">
        <strong>TaskControl</strong>
        <span>ЕЦУиМС ПАО «Таттелеком»</span>
      </div>
      <nav class="nav">
        <router-link to="/">Реестр</router-link>
        <router-link to="/new">Создать</router-link>
        <router-link to="/login">
          {{ currentUser ? `${currentUser.fullName} (${currentUser.role})` : 'Вход' }}
        </router-link>
      </nav>
    </header>
    <main class="container">
      <router-view />
    </main>
  </div>
</template>

<script setup>
import { ref, watch } from 'vue'
import { useRoute } from 'vue-router'
import { getCurrentUser } from './services/authService.js'

const route = useRoute()
const currentUser = ref(getCurrentUser())

watch(() => route.fullPath, () => {
  currentUser.value = getCurrentUser()
})
</script>

<style scoped>
.app-shell { min-height: 100vh; background: #f1f5f9; color: #0f172a; font-family: system-ui, -apple-system, sans-serif; }
.topbar { background: #0f172a; color: #fff; padding: 12px 24px; display: flex; justify-content: space-between; align-items: center; gap: 16px; flex-wrap: wrap; }
.brand { display: flex; gap: 10px; align-items: baseline; }
.brand span { color: #94a3b8; font-size: 13px; }
.nav { display: flex; gap: 16px; align-items: center; }
.nav a { color: #e2e8f0; text-decoration: none; font-size: 14px; }
.nav a.router-link-active { color: #fff; font-weight: 600; text-decoration: underline; }
.container { max-width: 1180px; margin: 24px auto; padding: 0 16px; }
</style>
