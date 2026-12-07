# Отчёт по лабораторной работе №10: EF Core — сервер пишет в базу (с закрытием всех Issues)

Курс: Б1.В.ДЭ.01.02.02 · КГЭУ · семестр 1 · 2026/2027  
Студент: Тухбатуллин Булат Айдарович · Группа: ТРИС-1-23  
Тема: Разработка системы контроля исполнения поручений руководителя в средней компании (TaskControl)  
Заказчик: ПАО «Таттелеком», подразделение ЕЦУиМС

---

## 1. Цель работы и сводка исправленных замечаний (Issues #2–#21)

Перевести сервер `ASP.NET Core Web API` на работу с `PostgreSQL` через `Entity Framework Core` (`Npgsql.EntityFrameworkCore.PostgreSQL`), выровнять схему SQL и миграции EF Core и устранить все замечания по репозиторию:

1. **Issue #21 (9.1) и Issue #10 (2.2):** все строковые поля в `db/schema.sql`, `AppDbContext.cs` и миграции `InitialCreate` переведены на точные типы `varchar(n)` (`varchar(32)`, `varchar(120)`, `varchar(60)`, `varchar(20)`, `varchar(80)`, `varchar(500)`).
2. **Issue #11 (2.3):** добавлен индекс `assignments_created_at_idx` (`created_at DESC`) в `schema.sql`, `AppDbContext.cs` и миграцию.
3. **Issue #2 (1.2) и Issue #3 (1.3):** роли приведены к ТЗ (`manager`, `executor`, `viewer`); добавлены поля `login`, `department_id`, `urgent`, `deadline`, `started_at`, `closed_at` и таблица `status_log`.
4. **Issue #4 (1.4):** убран хардкод `createdByUserId = 1`; автор поручения определяется из контекста пользователя (`X-User-Id` / DTO / активный руководитель из репозитория) с проверкой роли `manager`.
5. **Issue #5 (1.5):** создание поручения, генерация номера `ПОР-ГГГГ-NNNN` и запись в `status_log` объединены в единую транзакцию в `EfAssignmentRepository.CreateInTransaction`.
6. **Issue #12 (2.4):** из `DbSeeder.cs` удалены сырые SQL-вызовы `SETVAL` — используется стандартная генерация `IDENTITY` через EF Core.
7. **Issue #15 (4.1):** выделен слой репозитория `IAssignmentRepository` / `EfAssignmentRepository` (`backend/Repositories/`), `AssignmentService` больше не обращается к `AppDbContext` напрямую.
8. **Issue #16 (4.2):** дублирующая обработка ошибок в контроллерах и middleware заменена единым централизованным `GlobalExceptionHandler : IExceptionHandler`.
9. **Issue #14 (3.2):** маршрут `GET /info` защищён схемой аутентификации `ApiKeyOrBearer` (`[Authorize]`), а `GET /health` оставлен публичным (`[AllowAnonymous]`).
10. **Issue #19 (5.2):** добавлены контроллеры справочников `DepartmentsController` (`GET /api/departments`) и `UsersController` (`GET /api/users`).
11. **Issue #20 (5.3):** включена строгая валидация моделей (`SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = false`, атрибуты DataAnnotations и `IValidatableObject`).
12. **Issue #8 (1.8) и Issue #7 (1.7):** на бэкенде настроена политика CORS (`FrontendPolicy` для `http://localhost:5173`), а во фронтенде флаг `USE_MOCK` читается из `import.meta.env.VITE_USE_MOCK`.

---

## 2. Обязательный рестарт-тест

1. При запущенном `PostgreSQL` и `dotnet run` выполнена вставка новой записи через `POST /api/assignments`.
2. Получен ответ `201 Created` с присвоенным БД идентификатором `id = 6` и номером `ПОР-2026-0006`.
3. Сервер остановлен (`Ctrl+C`) и запущен повторно (`dotnet run`).
4. Запрос `GET /api/assignments/6` после перезапуска вернул `200 OK` с теми же данными (`id = 6`, `number = "ПОР-2026-0006"`, `status = "New"`), что подтверждено выборкой в `psql`.
