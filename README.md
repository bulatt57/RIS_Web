# Разработка системы контроля исполнения поручений руководителя в средней компании (TaskControl)

- **Студент:** Тухбатуллин Булат Айдарович
- **Группа:** ТРИС-1-23
- **Курс:** Б1.В.ДЭ.01.02.02 · КГЭУ · семестр 1 · 2026/2027
- **Заказчик:** ПАО «Таттелеком», подразделение ЕЦУиМС (единый центр управления и мониторинга сети)

---

## Стек и версии

- **Frontend:** Node.js 20+ / npm 10+, Vue 3, Vite (`http://localhost:5173`)
- **Backend:** .NET 8 SDK, ASP.NET Core 8 Web API, EF Core 8 (`http://localhost:5000`)
- **База данных:** PostgreSQL 15+ (`localhost:5432`, учебная БД `course_assignments`)
- **Аутентификация:** JWT (`Authorization: Bearer <token>`) + `Microsoft.AspNetCore.Identity.PasswordHasher<User>`

---

## Подготовка стенда на чистом рабочем месте

1. **Запустите PostgreSQL и создайте отдельную учебную БД:**
   ```bash
   sudo systemctl start postgresql
   createdb course_assignments
   ```
   *(Для проверки SQL-скриптов ЛР9 вручную: `psql -d course_assignments -f db/schema.sql`, `db/seed.sql`, `db/queries.sql`.)*

2. **Настройте локальные секреты вне Git (`dotnet user-secrets`):**
   ```bash
   cd backend
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:Default" \
     "Host=localhost;Port=5432;Database=course_assignments;Username=postgres;Password=ВАШ_ПАРОЛЬ"
   dotnet user-secrets set "Jwt:SigningKey" \
     "ЗАДАЙТЕ_СЛУЧАЙНУЮ_СТРОКУ_ДЛИНОЙ_НЕ_МЕНЕЕ_32_СИМВОЛОВ"
   ```
   Шаблон конфигурации без секретов: `backend/appsettings.example.json`.

3. **Восстановите пакеты и примените миграции EF Core:**
   ```bash
   cd backend
   dotnet restore
   dotnet ef database update
   ```

---

## Запуск (порты 5000 и 5173)

**Терминал 1 — Backend (`http://localhost:5000`, Swagger: `http://localhost:5000/swagger`):**
```bash
cd backend
dotnet run
```

**Терминал 2 — Frontend (`http://localhost:5173`, mock выключен: `VITE_USE_MOCK=false`):**
```bash
cd frontend
cp -n .env.example .env
npm install
npm run dev
```

---

## Учебные учётные записи (только учебный контур)

| Email | Роль | Пароль |
|-------|------|--------|
| `r.salikhov@tattelecom.local` | `Manager` (руководитель: создаёт, назначает, закрывает, отменяет) | `Manager123!` |
| `b.tukhbatullin@tattelecom.local` | `Executor` (исполнитель №1: переводит в работу и закрывает свои поручения) | `Executor123!` |
| `a.karimov@tattelecom.local` | `Executor` (исполнитель №2: для проверки `403` на чужих записях) | `Executor123!` |
| `a.zaripova@tattelecom.local` | `Viewer` (наблюдатель: только просмотр) | `Viewer123!` |

---

## Проверочный сквозной сценарий (один `id` в UI, Network и SQL)

1. Откройте `http://localhost:5173/login` и войдите под `Manager` (`r.salikhov@tattelecom.local` / `Manager123!`).
2. Перейдите на `/new`, создайте поручение, запишите его `id` и `number` на экране и во вкладке Network (`POST http://localhost:5000/api/assignments` → `201`).
3. На странице реестра `/` назначьте исполнителя (`PATCH /api/assignments/{id}/assignee` → `200`).
4. Перейдите на `/login`, войдите как назначенный `Executor` (`b.tukhbatullin@tattelecom.local` / `Executor123!`) и нажмите «Взять в работу (InProgress)» (`PATCH /api/assignments/{id}/status` → `200`).
5. Проверьте запись в PostgreSQL:
   ```sql
   SELECT id, number, title, status, assignee_user_id
   FROM assignments
   WHERE id = <id>;
   ```
6. Остановите сервер (`Ctrl+C`), снова выполните `dotnet run` и обновите страницу `/` — запись с тем же `id`, `number` и статусом `InProgress` остаётся на месте.

---

## Известные ограничения и документация

- Подробный список дефектов и ограничений: [docs/known-defects.md](docs/known-defects.md).
- Таблица проверки трёх критериев ТЗ: [docs/acceptance-check.md](docs/acceptance-check.md).
- Матрица ролей: [docs/role-matrix.md](docs/role-matrix.md).
