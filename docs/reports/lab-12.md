# Отчёт по лабораторной работе №12: Сквозная сборка

Курс: Б1.В.ДЭ.01.02.02 · КГЭУ · семестр 1 · 2026/2027  
Студент: Тухбатуллин Булат Айдарович · Группа: ТРИС-1-23  
Тема: Разработка системы контроля исполнения поручений руководителя в средней компании (TaskControl)  
Заказчик: ПАО «Таттелеком», подразделение ЕЦУиМС

---

## 1. Цель работы

Собрать и проверить единый локальный стенд **Vue 3 (`http://localhost:5173`) + ASP.NET Core 8 (`http://localhost:5000`) + PostgreSQL (`localhost:5432`)**: отключить mock во фронтенде (`VITE_USE_MOCK=false`), настроить CORS на конкретный origin `http://localhost:5173`, подтвердить прохождение одного `id` через UI, Network, PostgreSQL и рестарт API, а также подготовить воспроизводимый `README.md`, таблицу приёмки и список известных дефектов.

---

## 2. Настройка окружения и CORS

- **Frontend (`frontend/.env.example` / локальный `frontend/.env`):**
  ```env
  VITE_API_BASE_URL=http://localhost:5000
  VITE_USE_MOCK=false
  ```
- **Backend (`backend/Program.cs`):** политика CORS `FrontendPolicy` разрешает конкретные origins `http://localhost:5173` и `http://127.0.0.1:5173` (без `*`).
- **PostgreSQL + EF Core:** БД `course_assignments` на `localhost:5432`; строка подключения (`ConnectionStrings:Default`) и ключ подписи JWT (`Jwt:SigningKey`) хранятся в `dotnet user-secrets` вне Git.

---

## 3. Сквозной сценарий — один `id` везде

<!-- AUTO_EVIDENCE_START -->
- **Проверенная запись (единый id во всех узлах):** `id = 7` | `number = ПОР-2026-0007`
- **Создание (`POST /api/assignments` под `Manager`):** `201 Created`, статус `New`
- **Назначение (`PATCH /api/assignments/7/assignee` под `Manager`):** `200 OK`, `assigneeUserId = 2`
- **Чужой исполнитель (`Executor #2` -> `PATCH /api/assignments/7/status`):** `403 Forbidden`
- **Второй вход (`Executor #1` -> `PATCH /api/assignments/7/status`):** `200 OK`, статус `InProgress`
- **CORS (`OPTIONS /api/assignments` с `Origin: http://localhost:5173`):** `Access-Control-Allow-Origin: http://localhost:5173`
- **Рестарт API (`Ctrl+C` -> `dotnet run` -> `GET /api/assignments/7`):** `200 OK`, `number = ПОР-2026-0007`, `status = InProgress`, `assigneeUserId = 2`
- **Проверка в PostgreSQL:**
  ```sql
  SELECT id, number, title, status, assignee_user_id
  FROM assignments
  WHERE id = 7;
  ```
  ```text
  id |    number     |                  title                  |   status   | assignee_user_id 
----+---------------+-----------------------------------------+------------+------------------
  7 | ПОР-2026-0007 | Сквозная проверка стенда ЛР12 на узле А | InProgress |                2
(1 строка)
  ```
<!-- AUTO_EVIDENCE_END -->

---

## 4. Сопроводительные документы в `/docs`

- Таблица проверки трёх критериев приёмки из ЛР1: [docs/acceptance-check.md](../acceptance-check.md)
- Список известных дефектов: [docs/known-defects.md](../known-defects.md)
- Матрица ролей: [docs/role-matrix.md](../role-matrix.md)
