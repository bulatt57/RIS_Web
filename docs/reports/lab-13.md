# Отчёт по лабораторной работе № 13

## 1. Общие сведения и цель

| Поле | Значение |
|------|----------|
| Дисциплина | Б1.В.ДЭ.01.02.02 · РИС и Web |
| Студент | Тухбатуллин Булат Айдарович |
| Группа | ТРИС-1-23 |
| Дата | 12.12.2026 |
| № ЛР | 13 |
| Тема работы | Предзащита |
| Тема проекта | Разработка системы контроля исполнения поручений руководителя в средней компании (TaskControl, ЕЦУиМС ПАО «Таттелеком») |

**Цель:**  
Развернуть и проверить единый стенд `Vue 3 (:5173) + ASP.NET Core (:5000) + PostgreSQL (:5432)` по `README.md`, зафиксировать и устранить приоритетные дефекты запуска и трёх критериев приёмки, провести повторный сквозной прогон с одним новым `id`, подготовить 7-минутное демо и пояснительную записку `docs/kursovaya-zapiska.md`, связанную с фактическими файлами репозитория.

---

## 2. Что сделали

1. Проверили воспроизводимость запуска стенда по `README.md` (`dotnet restore`, `dotnet build`, `npm run build`, проверка `VITE_USE_MOCK=false` и CORS для `http://localhost:5173`).
2. Оформили карточки дефектов по приоритету в `docs/known-defects.md` (закрыты `D-01` и `D-02`, честно зафиксированы открытые ограничения `D-03` и `D-04`).
3. Выполнили повторный сквозной прогон трёх критериев приёмки из ЛР1 (создать → назначить → в работу) с новым `id`, проверкой в PostgreSQL и рестартом API; обновили `docs/acceptance-check.md`.
4. Подготовили чек-лист предзащиты, 7-минутный план демонстрации и ответы на 6 контрольных вопросов в `docs/predefense-check.md`.
5. Оформили пояснительную записку курсовой работы `docs/kursovaya-zapiska.md` со ссылками на реальные каталоги и файлы репозитория (`docs/`, `frontend/`, `backend/`, `db/`).
6. Проверили отсутствие новых больших функций и чистоту репозитория (`.gitignore`, отсутствие секретов и `v-html`).

---

## 3. Доказательство успеха

<!-- AUTO_LAB13_SUCCESS_START -->
| Что проверяли | Как (UI / Swagger / SQL / скрин) | Результат |
|---------------|----------------------------------|-----------|
| Создание поручения (`Manager`) | `POST /api/assignments` (UI + Network) | `201 Created`, `id = 8`, `number = ПОР-2026-0008`, `status = New` |
| Назначение исполнителя (`Manager`) | `PATCH /api/assignments/8/assignee` | `200 OK`, `assigneeUserId = 2` |
| Перевод в работу (`Executor #1`) | `PATCH /api/assignments/8/status` | `200 OK`, `status = InProgress` |
| Сохранность после рестарта API | `Ctrl+C` → `dotnet run` → `GET /api/assignments/8` + `psql` | `200 OK`, та же запись в PostgreSQL |
<!-- AUTO_LAB13_SUCCESS_END -->

---

## 4. Доказательство ошибки / отказа

| Что сделали неверно / отказ | Ожидание | Факт |
|-----------------------------|----------|------|
| `POST /api/assignments` без заголовка `Authorization` (гость) | `401 Unauthorized` | `401 Unauthorized` (`ProblemDetails`) |
| `PATCH /api/assignments/8/status` под чужим исполнителем `Executor #2` | `403 Forbidden` | `403 Forbidden` (проверка `item.AssigneeUserId != currentUserId`) |
| `OPTIONS /api/assignments` с посторонним `Origin: http://evil.example` | Заголовок `Access-Control-Allow-Origin` не выдаётся | Заголовок отсутствует (разрешён только `http://localhost:5173`) |

---

## 5. Что осталось на следующую работу (защиту курсовой)

1. Провести очную 7-минутную демонстрацию стенда преподавателю с ответами на контрольные вопросы.
2. После приёмки загрузить в Moodle 2.0 итоговый архив исходников и ссылку на Git-репозиторий с историей коммитов.
3. При необходимости перенести содержание `docs/kursovaya-zapiska.md` в итоговый файл DOCX по правилам оформления кафедры.

---

## 6. Запуск

```bash
# Подготовка БД и секретов (один раз, пароль не коммитить)
sudo systemctl start postgresql
createdb course_assignments
cd backend
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=course_assignments;Username=postgres;Password=ВАШ_ПАРОЛЬ"
dotnet user-secrets set "Jwt:SigningKey" "СЛУЧАЙНЫЙ_КЛЮЧ_НЕ_МЕНЕЕ_32_СИМВОЛОВ"
dotnet ef database update

# Терминал 1 — Backend (http://localhost:5000)
cd backend && dotnet run

# Терминал 2 — Frontend (http://localhost:5173)
cd frontend && cp -n .env.example .env && npm install && npm run dev
```

Подпись студента: `Тухбатуллин Б.А.` дата: `12.12.2026`
