# Отчёт по лабораторной работе №10: EF Core — сервер пишет в базу (с закрытием Issues #2–#21)

Курс: Б1.В.ДЭ.01.02.02 · КГЭУ · семестр 1 · 2026/2027  
Студент: Тухбатуллин Булат Айдарович · Группа: ТРИС-1-23  
Тема: Разработка системы контроля исполнения поручений руководителя в средней компании (TaskControl)  
Заказчик: ПАО «Таттелеком», подразделение ЕЦУиМС

---

## 1. Сводка исправленных замечаний по репозиторию

1. **Issue 1.2:** роли пользователей синхронизированы с ТЗ во всех слоях (`Manager`, `Executor`, `Viewer`), заведён единый класс констант `UserRoles`.
2. **Issue 1.3:** добавлены поля жизненного цикла поручения (`due_date`, `started_at`, `closed_at`, `cancel_reason`) и поле `password_hash` в `users`; при переводе в `InProgress` фиксируется `StartedAt`, при `Closed` — `ClosedAt`, при `Cancelled` требуется непустой `CancelReason`.
3. **Issue 1.4:** убран хардкод `CreatedByUserId = 1`; автор поручения извлекается контроллером из `HttpContext.User` (`ClaimTypes.NameIdentifier`), проверяется роль `Manager`.
4. **Issue 1.5:** создание поручения и присвоение регистрационного номера `ПОР-ГГГГ-NNNN` выполняется в явной транзакции (`BeginTransactionAsync` / `CommitAsync`).
5. **Issue 1.7 и Issue 1.8:** на бэкенде настроена политика CORS (`FrontendPolicy` для `http://localhost:5173`), во фронтенде убран хардкод `USE_MOCK = true` (читается `import.meta.env.VITE_USE_MOCK`).
6. **Issue 2.2 и 9.1:** типы столбцов в `db/schema.sql` (`varchar(N)`), `AppDbContext.cs` и миграции `SyncSchemaAndLifecycleFields` полностью выровнены.
7. **Issue 2.3:** добавлены индексы `assignments_created_at_idx` (`created_at DESC`) и `assignments_status_created_at_idx` (`status, created_at DESC`).
8. **Issue 2.4:** из `DbSeeder.cs` удалены сырые SQL-запросы `SETVAL`, сущности добавляются без ручных `Id`.
9. **Issue 3.2:** маршрут `GET /info` защищён атрибутом `[Authorize(Roles = UserRoles.Manager)]`.
10. **Issue 4.1:** введён слой хранилищ `IAssignmentStore` (`EfAssignmentStore` / `InMemoryAssignmentStore`) и `IUserStore` (`EfUserStore` / `InMemoryUserStore`).
11. **Issue 4.2:** ручной middleware заменён на встроенный `UseExceptionHandler` + `GlobalExceptionHandler : IExceptionHandler`.
12. **Issue 5.2:** реализованы недостающие эндпоинты `GET /api/departments` и `GET /api/users`, а в `TicketNew.vue` поле выбора подразделения заменено на `<select>`.
13. **Issue 5.3:** включена строгая валидация моделей через `DataAnnotations` и `[ApiController]`.
