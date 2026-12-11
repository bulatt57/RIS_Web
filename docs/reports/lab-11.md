# Отчёт по лабораторной работе №11: Вход и права

Курс: Б1.В.ДЭ.01.02.02 · КГЭУ · семестр 1 · 2026/2027  
Студент: Тухбатуллин Булат Айдарович · Группа: ТРИС-1-23  
Тема: Разработка системы контроля исполнения поручений руководителя в средней компании (TaskControl)  
Заказчик: ПАО «Таттелеком», подразделение ЕЦУиМС

---

## 1. Цель работы и выбранный способ аутентификации

Обеспечить аутентификацию и серверную авторизацию в веб-приложении `TaskControl`:
- Выбран **один** способ входа без смешивания — **JWT** (`Microsoft.AspNetCore.Authentication.JwtBearer`), передаваемый в заголовке `Authorization: Bearer <token>`. Cookie-сессии не используются.
- Ключ подписи JWT (`Jwt:SigningKey`) и строка подключения к PostgreSQL (`ConnectionStrings:Default`) вынесены в `dotnet user-secrets` и не хранятся в Git.
- Матрица прав доступа оформлена в `docs/role-matrix.md`.

---

## 2. Хэширование паролей библиотекой ASP.NET Identity

Для хэширования паролей используется проверенный библиотечный компонент `IPasswordHasher<User>` (`PasswordHasher<User>` из пакета `Microsoft.Extensions.Identity.Core`), реализующий алгоритм PBKDF2-HMAC-SHA512 с уникальной криптографической солью (100 000 итераций, формат v3).

Проверка столбца `password_hash` в PostgreSQL:
```sql
SELECT id, email, role, left(password_hash, 32) AS hash_prefix, length(password_hash) AS hash_len
FROM users
ORDER BY id;
```
В базе хранится строка вида `AQAAAAIAAYagAAAAE...` длиной 84 символа. Открытых паролей, самописных функций и Base64-кодирования пароля нет.

---

## 3. Проверка 401, 403 и защиты от изменения чужой записи (IDOR)

Все проверки выполняются на стороне сервера (`backend/Controllers/AssignmentsController.cs` и `backend/Services/AssignmentService.cs`):

1. **`POST /api/assignments` без заголовка `Authorization`** → **`401 Unauthorized`** (личность не установлена).
2. **`POST /api/auth/login` с неверным паролем** → **`401 Unauthorized`**.
3. **`POST /api/auth/login` под `r.salikhov@tattelecom.local` (`Manager`)** → **`200 OK`**, выдан JWT.
4. **`POST /api/assignments` под `Executor`** → **`403 Forbidden`** (личность известна, но по матрице ролей создавать поручения может только `Manager`).
5. **`PATCH /api/assignments/{id}/assignee` под `Executor`** → **`403 Forbidden`**.
6. **`PATCH /api/assignments/{id}/status` от чужого исполнителя (`Executor №2` на запись `Executor №1`)** → **`403 Forbidden`**. Проверка выполняется в `backend/Services/AssignmentService.cs`:
   ```csharp
   if (item.AssigneeUserId != currentUserId)
   {
       return ServiceResult<AssignmentResponse>.Forbidden(
           "Исполнитель не может менять статус чужого или неназначенного поручения.");
   }
   ```
7. **`PATCH /api/assignments/{id}/status` от назначенного исполнителя (`Executor №1`)** → **`200 OK`** (`status: "InProgress"`, фиксируется `startedAt`).

---

## 4. Экран `/login` и безопасный вывод Vue (защита от XSS)

- Реализован экран входа `frontend/src/views/LoginView.vue` (обёрнут в `frontend/src/pages/Login.vue`) и клиентский сервис `frontend/src/services/authService.js`, отправляющий `POST /api/auth/login` и прикладывающий заголовок `Authorization: Bearer <token>` к запросам API.
- Проведена XSS-проверка: создано поручение с описанием `<script>alert(1)</script> — проверка безопасного вывода`.
- Во всех компонентах Vue используется стандартная интерполяция `{{ ... }}` (например, `{{ createdTicket.description }}`), директива `v-html` полностью отсутствует (подтверждено проверкой `grep -rn "v-html" frontend/src`). На экране отображаются символы `<script>alert(1)</script>` как обычный текст, диалог `alert` не появляется.

---

## 5. Проверка отсутствия секретов в Git (`git grep`)

Выполнены проверки:
- `git grep -n "Password="` по рабочему дереву — реальных паролей от БД нет (только шаблон `YOUR_DB_PASSWORD` в `appsettings.example.json`);
- `backend/appsettings.json` содержит пустые строки для `ConnectionStrings:Default` и `Jwt:SigningKey`;
- папка `backend/Auth/` и все контроллеры не содержат захардкоженных ключей подписи.

---

## 6. Ответы на вопросы к защите ЛР11

1. **Почему Base64 — не защита для паролей?**  
   Base64 — это обратимое кодирование байтов в ASCII-символы, а не шифрование и не криптографическое хэширование. Любой, получивший доступ к таблице `users`, мгновенно декодирует строку Base64 обратно в исходный пароль без какого-либо ключа.
2. **Чем `401 Unauthorized` отличается от `403 Forbidden`?**  
   `401` означает, что сервер не установил личность клиента (токен отсутствует, повреждён, подделан или просрочен). `403` означает, что аутентификация прошла успешно (сервер знает, кто пользователь и какая у него роль), но конкретное действие над данным ресурсом этому пользователю запрещено.
3. **Где именно в коде проверяется чужой `id` (защита от IDOR)?**  
   В файле `backend/Services/AssignmentService.cs` в методах `ChangeStatusAsync` и `GetByIdAsync` сравнивается `item.AssigneeUserId != currentUserId` для роли `UserRoles.Executor`, а `currentUserId` берётся контроллером строго из подписанного JWT-токена (`User.FindFirstValue(ClaimTypes.NameIdentifier)`), а не из тела или параметров запроса.
