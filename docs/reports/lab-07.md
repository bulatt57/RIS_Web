# Отчёт по лабораторной работе №7 (доработка): ASP.NET Core — каркас Web API

Курс: Б1.В.ДЭ.01.02.02 · КГЭУ · семестр 1 · 2026/2027  
Студент: Тухбатуллин Булат Айдарович · Группа: ТРИС-1-23  
Тема: Разработка системы контроля исполнения поручений руководителя в средней компании (TaskControl)  
Заказчик: ПАО «Таттелеком», подразделение ЕЦУиМС

---

## 1. Цель работы

Поднять в папке `/backend` каркас серверного приложения на `ASP.NET Core Web API` на порту `5000` со страницей документации `Swagger` (`/swagger`) в среде `Development`, служебными маршрутами `GET /health` (публичная проверка живости) и `GET /info` (защищённые сведения о сервисе с авторизацией роли `Manager`), подготовленными слоями (`Controllers`, `Services`, `Stores`, `Models`, `Data`) и регистрацией зависимостей через Dependency Injection (`DI`).

---

## 2. Реализованная структура, DI и защита `/info`

В папке `backend/` реализованы слои архитектуры:
- `Controllers/SystemController.cs` — HTTP-контроллер со служебными маршрутами `GET /health` (`[AllowAnonymous]`) и `GET /info` (`[Authorize(Roles = UserRoles.Manager)]`, закрыт Issue 3.2).
- `Security/BearerTokenAuthHandler.cs` — обработчик аутентификации (`Authorization: Bearer <token>`).
- `Services/IAssignmentService.cs` и `Services/AssignmentService.cs` — сервис бизнес-логики предметной области `TaskControl`.
- `Stores/IAssignmentStore.cs`, `Stores/EfAssignmentStore.cs`, `Stores/InMemoryAssignmentStore.cs` и `Stores/IUserStore.cs` — слой доступа к данным (закрыт Issue 4.1).

В `Program.cs` выполнена регистрация сервиса и хранилищ в контейнере DI:
```csharp
builder.Services.AddScoped<IAssignmentStore, EfAssignmentStore>();
builder.Services.AddScoped<IUserStore, EfUserStore>();
builder.Services.AddScoped<IAssignmentService, AssignmentService>();
```

**Сервис зарегистрирован через DI, чтобы контроллер не создавал реализацию через new.**

---

## 3. Проверка служебных маршрутов и Swagger

1. **Запуск сервера:**
   ```bash
   cd backend
   dotnet restore
   dotnet run
   ```
   В терминале выводится: `Now listening on: http://localhost:5000` и `Hosting environment: Development`.

2. **Проверка `GET http://localhost:5000/health` (публичный маршрут):**
   - Статус ответа: `200 OK`, тело ответа: `Healthy`.
   - Маршрут не принимает параметры заявки (`title`, `departmentId`, `description`) и проверяет только то, что серверный процесс запущен.

3. **Проверка `GET http://localhost:5000/info` (защищённый маршрут):**
   - Без токена авторизации возвращает **`401 Unauthorized`** (`ProblemDetails`).
   - С токеном роли `Executor` или `Viewer` возвращает **`403 Forbidden`**.
   - С токеном роли `Manager` (`Authorization: Bearer dev-manager`) возвращает **`200 OK`**.
