# Разработка системы контроля исполнения поручений руководителя в средней компании (TaskControl)

- **Студент:** Тухбатуллин Булат Айдарович
- **Группа:** ТРИС-1-23
- **Курс:** Б1.В.ДЭ.01.02.02 · КГЭУ · семестр 1 · 2026/2027
- **Заказчик:** ПАО «Таттелеком», подразделение ЕЦУиМС (единый центр управления и мониторинга сети)
- **Стек:** Vue 3 (`:5173`) + ASP.NET Core (`:5000`) + EF Core + PostgreSQL (`:5432`)

---

## Вход и разграничение прав (ЛР11)

- **Выбранный способ аутентификации:** **JWT** (`Microsoft.AspNetCore.Authentication.JwtBearer`), передаваемый в заголовке `Authorization: Bearer <token>`. Cookie-сессии не используются (два механизма не смешиваются).
- **Хэширование паролей:** `Microsoft.AspNetCore.Identity.PasswordHasher<User>` (PBKDF2-HMAC-SHA512 с солью).
- **Матрица ролей и прав доступа:** [docs/role-matrix.md](docs/role-matrix.md).

### Учебные учётные записи (только учебный контур)

| Email | Роль | Пароль |
|-------|------|--------|
| `r.salikhov@tattelecom.local` | `Manager` (руководитель: создаёт, назначает, закрывает, отменяет) | `Manager123!` |
| `b.tukhbatullin@tattelecom.local` | `Executor` (исполнитель №1: двигает только свои поручения) | `Executor123!` |
| `a.karimov@tattelecom.local` | `Executor` (исполнитель №2: проверка `403` на чужие записи) | `Executor123!` |
| `a.zaripova@tattelecom.local` | `Viewer` (наблюдатель: только чтение) | `Viewer123!` |

---

## Запуск сервера Backend (ASP.NET Core + EF Core + PostgreSQL)

### 1. Настройка секретов локально (`dotnet user-secrets`, в Git не попадают)

```bash
cd backend
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Default"   "Host=localhost;Port=5432;Database=course_assignments;Username=postgres;Password=ВАШ_ПАРОЛЬ"
dotnet user-secrets set "Jwt:SigningKey"   "ЗАДАЙТЕ_СЛУЧАЙНУЮ_СТРОКУ_ДЛИНОЙ_НЕ_МЕНЕЕ_32_СИМВОЛОВ"
```

Шаблон конфигурации без секретов: `backend/appsettings.example.json`.

### 2. Миграции и запуск сервера

```bash
cd backend
dotnet restore
dotnet ef database update
dotnet run
```

- **Базовый адрес API:** `http://localhost:5000`
- **Swagger UI:** `http://localhost:5000/swagger`
- **Основные маршруты:**
  - `GET /health` — публичная проверка живости (`200 OK`)
  - `GET /info` — защищённые сведения о сервисе (`Manager`, `200` / `401` / `403`)
  - `POST /api/auth/login` — вход и получение JWT (`200` / `401`)
  - `POST /api/assignments` — создать поручение (`Manager`, `201` / `400` / `401` / `403`)
  - `GET /api/assignments`, `GET /api/assignments/{id}` — список и карточка (`Executor` видит только свои, чужая карточка → `403`)
  - `PATCH /api/assignments/{id}/assignee` — назначить исполнителя (`Manager`, `200` / `401` / `403`)
  - `PATCH /api/assignments/{id}/status` — изменить статус (`Executor` только свои → `200`, чужие → `403`)
  - `GET /api/departments`, `GET /api/users` — справочники подразделений и исполнителей

---

## База данных PostgreSQL и SQL-скрипты (ЛР9)

```bash
createdb course_assignments
psql -d course_assignments -f db/schema.sql
psql -d course_assignments -f db/seed.sql
psql -d course_assignments -f db/queries.sql
```

---

## Запуск клиента Frontend (Vue 3 + Vite)

```bash
cd frontend
cp -n .env.example .env
npm install
npm run dev
```

Открыть адрес Vite: `http://localhost:5173`, страница входа — `http://localhost:5173/login`.
