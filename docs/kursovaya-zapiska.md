# Пояснительная записка курсовой работы

| Поле | Значение |
|------|----------|
| Дисциплина | Б1.В.ДЭ.01.02.02 · Разработка информационных систем и Web-приложений |
| Студент / группа | Тухбатуллин Булат Айдарович / ТРИС-1-23 |
| Тема | Разработка системы контроля исполнения поручений руководителя в средней компании (TaskControl, ЕЦУиМС ПАО «Таттелеком») |
| Руководитель | Зарипова Римма Солтановна, доцент каф. ЦСМ |
| Год | 2026/2027 |

---

## 1. Анализ и требования

- **Предметная область:** единый центр управления и мониторинга сети (ЕЦУиМС) ПАО «Таттелеком» (подразделения «Сеть доступа», «Транспортная сеть», «Мониторинг», «Эксплуатация»). Без специализированной ИС поручения передаются устно, в почте и мессенджерах, что приводит к потере задач, отсутствию контроля сроков и невозможности проверить статус исполнения.
- **Роли и граница MVP:** в системе действуют роли `Manager` (руководитель: создаёт, назначает, закрывает, отменяет), `Executor` (исполнитель: видит только свои поручения, берёт в работу и закрывает их) и `Viewer` (наблюдатель: только просмотр). В запас под ВКР вынесены уведомления о сроках, UI-администрирование справочников, фильтрация/пагинация в UI и интеграция со смежными системами (Service Desk, СЭД).
- **Артефакты:** `docs/project-proposal.md`, `docs/lab-01-requirements.md`, `docs/requirements-matrix.md`.
- **Три обязательных критерия приёмки:**
  1. *Создать:* при входе `Manager` и заполнении формы создаётся поручение со статусом `New` и номером `ПОР-ГГГГ-NNNN` (`POST /api/assignments` → `201`).
  2. *Назначить:* `Manager` назначает исполнителя (`Executor`), и `assignee_user_id` сохраняется в БД (`PATCH /api/assignments/{id}/assignee` → `200`).
  3. *В работу:* назначенный `Executor` переводит свою запись в статус `InProgress` с фиксацией `started_at` (`PATCH /api/assignments/{id}/status` → `200`), а чужой исполнитель получает `403`.

---

## 2. Проектирование и архитектура

- **Трёхзвенная архитектура:** `Vue 3 (:5173)` → `ASP.NET Core 8 Web API (:5000)` → `PostgreSQL (:5432)`. *Это архитектура web-ИС семестра.*
- **Модель данных (ER):** три связанные таблицы в 3НФ — `departments` (справочник подразделений), `users` (пользователи с ролями `Manager`, `Executor`, `Viewer` и `password_hash`) и `assignments` (главный объект с внешними ключами `department_id`, `created_by_user_id`, `assignee_user_id`, четырьмя статусами `New`, `InProgress`, `Closed`, `Cancelled` и полями `due_date`, `started_at`, `closed_at`, `cancel_reason`). Назначение исполнителя и смена статуса разделены на независимые операции.
- **REST API:** `POST /api/auth/login`, `GET /health`, `GET /info`, `GET /api/departments`, `GET /api/users`, `POST /api/assignments`, `GET /api/assignments`, `GET /api/assignments/{id}`, `PATCH /api/assignments/{id}/assignee`, `PATCH /api/assignments/{id}/status`.
- **Артефакты:** `docs/architecture.md`, `docs/data-model.md`, `docs/api-contract.md`.

---

## 3. Клиентская часть (UI)

- **Стек:** Vue 3 + Vite, JavaScript (без TypeScript), `vue-router`.
- **Экраны:** список поручений (`frontend/src/pages/TicketList.vue`), создание поручения (`frontend/src/pages/TicketNew.vue`), вход (`frontend/src/views/LoginView.vue`, обёртка `frontend/src/pages/Login.vue`).
- **Взаимодействие с API:** единый клиент `frontend/src/api/tickets.js` и сервис токена `frontend/src/services/authService.js` на базе `fetch`, клиентская проверка полей, обработка состояний (загрузка / пусто / данные / ошибка `400`/`401`/`403`/`409`/`500`), отключение mock через `VITE_USE_MOCK=false`.
- **Семантика:** используются элементы `<header>`, `<nav>`, `<main>`, `<section>`, `<form>`, `<label>`, `<table>`.
- **Артефакты:** `frontend/.env.example`, `frontend/src/App.vue`, `frontend/src/pages/`, `frontend/src/views/`, `frontend/src/api/`, `frontend/src/services/`.

---

## 4. Сервер и программный интерфейс (API)

- **Слои:** тонкие контроллеры (`backend/Controllers/AssignmentsController.cs`, `AuthController.cs`, `DepartmentsController.cs`, `UsersController.cs`, `SystemController.cs`), DTO со строгой валидацией через `DataAnnotations` (`backend/Dtos/`), сервис бизнес-логики (`backend/Services/AssignmentService.cs`), слой хранилищ (`backend/Stores/IAssignmentStore.cs`, `EfAssignmentStore.cs`, `InMemoryStores.cs`) и глобальный обработчик ошибок (`backend/Exceptions/GlobalExceptionHandler.cs`).
- **Коды ответов:** `200`, `201`, `400` (`ValidationProblemDetails`), `401`, `403`, `404`, `409 Conflict` (например, перевод в `InProgress` без исполнителя), `500` без утечки stack trace.
- **Два независимых `PATCH`:** `PATCH /api/assignments/{id}/assignee` и `PATCH /api/assignments/{id}/status`.
- **Артефакты:** `backend/`, `docs/api-collection/assignments.postman_collection.json`.

---

## 5. База данных

- **СУБД:** PostgreSQL (`course_assignments`), 3НФ на справочнике `departments`, ограничения `CHECK` на статусы (`New`, `InProgress`, `Closed`, `Cancelled`), роли (`Manager`, `Executor`, `Viewer`) и длины строк `varchar(N)`, индексы `assignments_status_idx`, `assignments_department_id_idx`, `assignments_created_at_idx`, `assignments_status_created_at_idx`.
- **EF Core и миграции:** `backend/Data/AppDbContext.cs`, `backend/Data/DbSeeder.cs`, миграции `backend/Migrations/20261113180000_InitialCreate.cs` и `20261211200000_SyncSchemaAndLifecycleFields.cs`.
- **Сохранность:** подтверждена рестарт-тестом (`Ctrl+C` → `dotnet run` → `GET /api/assignments/{id}` и `SELECT` в PostgreSQL).
- **Секреты:** строка подключения `ConnectionStrings:Default` и ключ `Jwt:SigningKey` хранятся в `dotnet user-secrets` и не попадают в Git.
- **Артефакты:** `db/schema.sql`, `db/seed.sql`, `db/queries.sql`, `backend/Migrations/`.

---

## 6. Безопасность и тестирование

- **Аутентификация и авторизация:** стандартный JWT (`Microsoft.AspNetCore.Authentication.JwtBearer`) в заголовке `Authorization: Bearer <token>`, без смешивания с cookie. `401` без токена, `403` при недостаточной роли или попытке изменить/открыть чужую запись (`item.AssigneeUserId != currentUserId`).
- **Пароли:** хэшируются библиотекой `Microsoft.AspNetCore.Identity.PasswordHasher<User>` (PBKDF2-HMAC-SHA512 с солью, формат `AQAAAA...`).
- **XSS:** пользовательский текст выводится только через интерполяцию Vue `{{ ... }}`, директива `v-html` отсутствует.
- **Артефакты:** `docs/role-matrix.md`, `backend/Auth/`, `.gitignore`, `docs/reports/lab-11.md`.

---

## 7. Поставка и вывод

- **Локальный контур:** корневой `README.md` содержит воспроизводимые команды создания БД, настройки `user-secrets`, применения миграций и запуска `backend` (`:5000`) и `frontend` (`:5173`).
- **Вывод:** все три обязательных критерия приёмки ТЗ, требования по БД, безопасности и сквозной сборке выполнены и подтверждены на едином стенде; известные ограничения зафиксированы в `docs/known-defects.md`.
- **Артефакты:** `README.md`, `docs/acceptance-check.md`, `docs/known-defects.md`, `docs/predefense-check.md`, `docs/reports/lab-12.md`, `docs/reports/lab-13.md`.

---

## Приложение А. Таблица трассировки

| № | Критерий ЛР1 | Где в UI | Запрос API | Где в БД |
|---|--------------|----------|------------|----------|
| 1 | Создать поручение | `frontend/src/pages/TicketNew.vue` (`/new`) | `POST /api/assignments` (`201`) | `assignments` (`id`, `number`, `status = 'New'`, `department_id`, `created_by_user_id`) |
| 2 | Назначить исполнителя | `frontend/src/pages/TicketList.vue` (`/`, кнопка «Назначить») | `PATCH /api/assignments/{id}/assignee` (`200`) | `assignments.assignee_user_id` (FK → `users.id`) |
| 3 | Перевести в работу | `frontend/src/pages/TicketList.vue` (`/`, кнопка «Взять в работу») | `PATCH /api/assignments/{id}/status` (`200` / `403` чужому) | `assignments.status = 'InProgress'`, `assignments.started_at` |

---

## Приложение Б. Словарь темы (TaskControl — ЕЦУиМС ПАО «Таттелеком»)

| Понятие курса | Термин проекта TaskControl |
|---------------|----------------------------|
| Главный объект (заявка) | Поручение руководителя (`Assignment`, таблица `assignments`, номер `ПОР-ГГГГ-NNNN`) |
| Справочник (участок) | Подразделение ЕЦУиМС (`Department`, таблица `departments`: Сеть доступа, Транспортная сеть, Мониторинг, Эксплуатация) |
| Принимающий (диспетчер) | Руководитель ЕЦУиМС (`Manager`) |
| Исполнитель (инженер) | Исполнитель подразделения (`Executor`) |
| Наблюдатель | Наблюдатель / диспетчер на чтение (`Viewer`) |
| Четыре статуса | `New` (Новое), `InProgress` (В работе), `Closed` (Закрыто), `Cancelled` (Отменено) |
