# Матрица ролей и прав доступа (ЛР11 — TaskControl, ЕЦУиМС ПАО «Таттелеком»)

Курс: Б1.В.ДЭ.01.02.02 · КГЭУ · семестр 1 · 2026/2027  
Студент: Тухбатуллин Булат Айдарович · Группа: ТРИС-1-23  
Выбранный способ аутентификации: **JWT в заголовке `Authorization: Bearer <token>`** (cookie-сессии не используются).

---

## 1. Учебные учётные записи (только учебный контур)

| Email (логин) | Роль в ТЗ и коде | Назначение роли | Учебный пароль |
|---------------|------------------|-----------------|----------------|
| `r.salikhov@tattelecom.local` | `Manager` | Руководитель ЕЦУиМС (создаёт, назначает, закрывает и отменяет поручения) | `Manager123!` |
| `b.tukhbatullin@tattelecom.local` | `Executor` | Исполнитель №1 (берёт в работу и закрывает только свои поручения) | `Executor123!` |
| `a.karimov@tattelecom.local` | `Executor` | Исполнитель №2 (для проверки запрета `403` на чужие записи) | `Executor123!` |
| `a.zaripova@tattelecom.local` | `Viewer` | Наблюдатель (только чтение реестра и справочников) | `Viewer123!` |

> В таблице `users` БД PostgreSQL пароли хранятся исключительно в виде солёного криптографического хеша `Microsoft.AspNetCore.Identity.PasswordHasher<User>` (формат v3, PBKDF2-HMAC-SHA512), а не открытым текстом и не в Base64. Ключ подписи JWT (`Jwt:SigningKey`) и строка подключения к БД (`ConnectionStrings:Default`) хранятся в `dotnet user-secrets` вне Git.

---

## 2. Матрица «роль × действие»

| Действие и маршрут API | `Manager` (Руководитель) | `Executor` (Исполнитель) | `Viewer` (Наблюдатель) | Гость (не вошёл) |
|------------------------|--------------------------|--------------------------|------------------------|------------------|
| `GET /health` — проверка живости процесса | да → `200` | да → `200` | да → `200` | да → `200` |
| `GET /info` — служебные сведения о сервисе | да → `200` | нет → `403` | нет → `403` | нет → `401` |
| `POST /api/auth/login` — вход и выдача JWT | да → `200` | да → `200` | да → `200` | да → `200` (неверный пароль → `401`) |
| `POST /api/assignments` — создать поручение | да → `201` | нет → `403` | нет → `403` | нет → `401` |
| `PATCH /api/assignments/{id}/assignee` — назначить исполнителя | да → `200` | нет → `403` | нет → `403` | нет → `401` |
| `PATCH /api/assignments/{id}/status` — перевести в `InProgress` (своё поручение) | нет → `403` (если без исполн. → `409`) | да, если он `assigneeUserId` → `200` | нет → `403` | нет → `401` |
| `PATCH /api/assignments/{id}/status` — закрыть `Closed` (из `InProgress`) | да → `200` | да, если он `assigneeUserId` → `200` | нет → `403` | нет → `401` |
| `PATCH /api/assignments/{id}/status` — отменить `Cancelled` (с `cancelReason`) | да → `200` | нет → `403` | нет → `403` | нет → `401` |
| `PATCH /api/assignments/{id}/status` — изменить статус **чужой** записи | — (может закрыть/отменить по ТЗ) | нет → `403` | нет → `403` | нет → `401` |
| `GET /api/assignments` — получить список поручений | да (все) → `200` | да (только свои) → `200` | да (все) → `200` | нет → `401` |
| `GET /api/assignments/{id}` — открыть карточку поручения | да (любую) → `200` | да (свою) → `200` / чужую → `403` | да (любую) → `200` | нет → `401` |
| `GET /api/departments` — справочник подразделений | да → `200` | да → `200` | да → `200` | нет → `401` |
| `GET /api/users` — список исполнителей | да → `200` | нет → `403` | нет → `403` | нет → `401` |

---

## 3. Где в коде проверяются права и владелец записи

- **Аутентификация (`401`):** `backend/Program.cs` (`AddJwtBearer` + `UseAuthentication`) и атрибут `[Authorize]` на контроллерах.
- **Проверка ролей (`403`):** `[Authorize(Roles = UserRoles.Manager)]` на `POST /api/assignments`, `PATCH /api/assignments/{id}/assignee`, `GET /api/users`, `GET /info`, а также проверка роли в `AssignmentService.ChangeStatusAsync`.
- **Проверка владельца записи (защита от IDOR, `403`):** `backend/Services/AssignmentService.cs`, методы `GetByIdAsync` и `ChangeStatusAsync` — сравнение `item.AssigneeUserId != currentUserId` для роли `Executor`.

---

## 4. Доказательства на сдаче

| Проверка | Ожидание | Где смотреть |
|----------|----------|--------------|
| `POST /api/assignments` без входа | `401 Unauthorized` | Swagger / `curl` / Network |
| `POST /api/assignments` под ролью `Executor` | `403 Forbidden` | Swagger / `curl` |
| `Executor №2` → `PATCH /api/assignments/{id}/status` на поручение `Executor №1` | `403 Forbidden` | Swagger / `curl` |
| `Executor №1` → `PATCH /api/assignments/{id}/status` (`InProgress`) на своё поручение | `200 OK`, заполнен `startedAt` | Swagger / `curl` |
| Описание поручения `<script>alert(1)</script>` | Отображается обычным текстом, окно `alert` не появляется | Vue UI (`{{ createdTicket.description }}`) |
| Столбец `password_hash` в таблице `users` | Хэш `AQAAAA...` (ASP.NET Identity), не исходный пароль и не Base64 | `psql` / pgAdmin |
