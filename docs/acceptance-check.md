# Проверка трёх критериев приёмки из ЛР1 (ЛР12–ЛР13 — TaskControl)

Курс: Б1.В.ДЭ.01.02.02 · КГЭУ · семестр 1 · 2026/2027  
Студент: Тухбатуллин Булат Айдарович · Группа: ТРИС-1-23  
Стенд: Vue 3 (`http://localhost:5173`) + ASP.NET Core 8 (`http://localhost:5000`) + PostgreSQL (`localhost:5432`, БД `course_assignments`).

## Таблица критериев (формат Дано / Когда / Тогда / Факт)

<!-- AUTO_ACCEPTANCE_START -->
| Критерий | Дано | Когда | Тогда | Факт (UI / Network / SQL / Рестарт) |
|----------|------|-------|-------|-------------------------------------|
| **Создать** | Принимающий (`Manager`: `r.salikhov@tattelecom.local`) вошёл через `/login` | Заполнил форму `/new` (`title`, `departmentId`, `description`) и нажал «Создать поручение» | `POST /api/assignments` → `201 Created`, присвоен уникальный `number` (`ПОР-2026-XXXX`), статус `New`, `assigneeUserId = null` | Выполняется: запись `id = 8`, `number = ПОР-2026-0008` видна на экране, в ответе `POST 201` и в `SELECT` PostgreSQL |
| **Назначить** | Существует запись со статусом `New` (`id = 8`) | `Manager` на странице `/` выбрал исполнителя (`Executor #1`) и нажал «Назначить» | `PATCH /api/assignments/{id}/assignee` → `200 OK`, `assigneeUserId` сохранён в БД | Выполняется: `assigneeUserId = 2` виден в реестре `/`, в ответе `PATCH 200` и в строке PostgreSQL |
| **В работу** | Вошёл назначенный исполнитель (`Executor #1`: `b.tukhbatullin@tattelecom.local`) | Нажал «Взять в работу (InProgress)» у назначенной ему записи `id = 8` | `PATCH /api/assignments/{id}/status` → `200 OK`, статус `InProgress`, заполнен `started_at`; после рестарта API запись на месте | Выполняется: статус `InProgress` подтверждён в UI, Network, `SELECT` и после перезапуска `dotnet run` |
<!-- AUTO_ACCEPTANCE_END -->

## Дополнительные проверки безопасности (ЛР11–ЛР13)

- **Гость без входа:** `POST /api/assignments` без заголовка `Authorization` → `401 Unauthorized`.
- **Чужой исполнитель (IDOR):** `Executor #2` (`a.karimov@tattelecom.local`) пытается изменить статус записи `id = 8`, назначенной `Executor #1` → `403 Forbidden`.
- **XSS-защита:** описание с `<script>alert(1)</script>` отображается во Vue через `{{ ... }}` как обычный текст, окно `alert` не появляется.
