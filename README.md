# Разработка системы контроля исполнения поручений руководителя в средней компании (TaskControl)

- **Студент:** Тухбатуллин Булат Айдарович
- **Группа:** ТРИС-1-23
- **Курс:** Б1.В.ДЭ.01.02.02 · КГЭУ · семестр 1 · 2026/2027
- **Заказчик:** ПАО «Таттелеком», подразделение ЕЦУиМС (единый центр управления и мониторинга сети)
- **Стек:** Vue 3 (`:5173`) + ASP.NET Core (`:5000`) + EF Core + PostgreSQL (`:5432`)

---

## Подключение Backend к PostgreSQL через EF Core (ЛР7–ЛР12)

### 1. Настройка строки подключения через `dotnet user-secrets` (пароль не хранится в Git)

```bash
cd backend
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Default"   "Host=localhost;Port=5432;Database=course_assignments;Username=postgres;Password=ВАШ_ПАРОЛЬ"
```

Шаблон конфигурации без секретов: `backend/appsettings.example.json`.

### 2. Применение миграций EF Core и запуск сервера

```bash
cd backend
dotnet restore
dotnet ef database update
dotnet run
```

- **Базовый адрес API:** `http://localhost:5000`
- **Swagger UI:** `http://localhost:5000/swagger`
- **Роли пользователей (синхронизированы с ТЗ):** `Manager` (руководитель), `Executor` (исполнитель), `Viewer` (наблюдатель).
- **Маршруты REST API:**
  - `POST /api/auth/login` — вход по email и паролю, выдача Bearer-токена
  - `GET /health` — публичная проверка живости процесса (`200 OK`)
  - `GET /info` — защищённые сведения о сервисе (`[Authorize(Roles = "Manager")]`)
  - `GET /api/departments` — справочник подразделений ЕЦУиМС (`[Authorize]`)
  - `GET /api/users` — список исполнителей (`[Authorize(Roles = "Manager")]`)
  - `POST /api/assignments` — создать поручение (`Manager`, `201 Created` / `400 Bad Request`)
  - `GET /api/assignments` — список поручений, отсортированный по `created_at DESC` (`200 OK`)
  - `GET /api/assignments/{id}` — карточка поручения (`200 OK` / `404 Not Found`)
  - `PATCH /api/assignments/{id}/assignee` — назначить исполнителя (`Manager`, `200 OK` / `400` / `404` / `409`)
  - `PATCH /api/assignments/{id}/status` — сменить статус (`New`, `InProgress`, `Closed`, `Cancelled` с обязательным `cancelReason` при отмене)

---

## База данных PostgreSQL и SQL-скрипты (ЛР9)

```bash
createdb course_assignments
psql -d course_assignments -f db/schema.sql
psql -d course_assignments -f db/seed.sql
psql -d course_assignments -f db/queries.sql
```

---

## Запуск клиента Frontend (ЛР3–ЛР6 — Vue 3 + Vite)

```bash
cd frontend
cp -n .env.example .env
npm install
npm run dev
```

Открыть адрес Vite: `http://localhost:5173`. Переключение источника данных выполняется через переменную `VITE_USE_MOCK` в `frontend/.env` (`false` — реальный сервер, `true` — учебный mock).
