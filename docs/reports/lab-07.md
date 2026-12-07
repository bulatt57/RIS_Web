# Отчёт по лабораторной работе №7 (доработка): ASP.NET Core — каркас Web API

Курс: Б1.В.ДЭ.01.02.02 · КГЭУ · семестр 1 · 2026/2027  
Студент: Тухбатуллин Булат Айдарович · Группа: ТРИС-1-23  
Тема: Разработка системы контроля исполнения поручений руководителя в средней компании (TaskControl)  
Заказчик: ПАО «Таттелеком», подразделение ЕЦУиМС

---

## 1. Цель работы

Поднять в папке `/backend` каркас серверного приложения на `ASP.NET Core Web API` на порту `5000` со страницей документации `Swagger` (`/swagger`) в среде `Development`, служебными маршрутами `GET /health` (публичная проверка живости) и `GET /info` (защищённые сведения о сервисе с авторизацией), подготовленными слоями (`Controllers`, `Services`, `Repositories`, `Models`, `Data`) и регистрацией зависимостей через Dependency Injection (`DI`).

---

## 2. Реализованная структура, DI и разграничение доступа к `/health` и `/info`

В папке `backend/` реализованы слои архитектуры:
- `Controllers/SystemController.cs` — HTTP-контроллер со служебными маршрутами `GET /health` (`[AllowAnonymous]`) и `GET /info` (`[Authorize]`).
- `Security/ApiKeyAuthenticationHandler.cs` — обработчик аутентификации (`X-Api-Key` / `Authorization: Bearer <token>`) для защиты служебной информации `/info` от неавторизованного доступа (устранение Issue #14 / 3.2).
- `Services/IAssignmentService.cs` и `Services/AssignmentService.cs` — сервис бизнес-логики предметной области `TaskControl`.
- `Repositories/IAssignmentRepository.cs` и `Repositories/EfAssignmentRepository.cs` — слой доступа к данным.
- `Models/` и `Data/` — модели предметной области и контекст БД.

В `Program.cs` выполнена регистрация сервиса и репозитория в контейнере DI:
```csharp
builder.Services.AddScoped<IAssignmentRepository, EfAssignmentRepository>();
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

2. **Проверка `http://localhost:5000/swagger`:**
   - Открывается интерактивная страница Swagger UI с кнопкой `Authorize` (`X-Api-Key`) и списком доступных маршрутов.

3. **Проверка `GET http://localhost:5000/health` (публичный маршрут):**
   - Статус ответа: `200 OK`, тело ответа: `Healthy`.
   - Маршрут не принимает параметры заявки (`title`, `departmentId` / `siteId`, `description`) и проверяет только то, что серверный процесс запущен.

4. **Проверка `GET http://localhost:5000/info` (защищённый маршрут):**
   - Без заголовка авторизации возвращает **`401 Unauthorized`** (`ProblemDetails`).
   - С заголовком `X-Api-Key: taskcontrol-dev-key` возвращает **`200 OK`**:
     ```json
     {
       "app": "TaskControl (ПАО «Таттелеком» — ЕЦУиМС)",
       "environment": "Development",
       "version": "ЛР10",
       "note": "ЛР7–ЛР10: REST API + PostgreSQL (EF Core, Repository, строгая валидация, авторизация /info)"
     }
     ```

---

## 4. Чеклист «`/health` ≠ создание»

| Утверждение | да/нет |
|-------------|--------|
| `/health` возвращает 200 без тела заявки | да |
| `/health` не принимает `title`, `siteId` (`departmentId`), `description` | да |
| Успешный `/health` не доказывает работу `POST` | да |
| `/info` защищён авторизацией и не раскрывает сведения о среде без ключа доступа | да |
| `README` прямо объясняет назначение `/health` и `/info` | да |
| Swagger, `/health` и `/info` проверены отдельно | да |
