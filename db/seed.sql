-- Лабораторная работа №9–11: Начальные учебные данные (seed.sql)
-- Пароли захэшированы библиотекой Microsoft.AspNetCore.Identity (PBKDF2-HMAC-SHA512 с солью, формат v3)
TRUNCATE TABLE assignments, users, departments RESTART IDENTITY CASCADE;

-- 1. Справочник подразделений ЕЦУиМС ПАО «Таттелеком»
INSERT INTO departments (code, name) VALUES
    ('ACCESS', 'Сеть доступа'),
    ('TRANSPORT', 'Транспортная сеть'),
    ('MONITORING', 'Мониторинг'),
    ('OPERATIONS', 'Эксплуатация');

-- 2. Пользователи системы (роли ТЗ: Manager, Executor, Viewer; пароли в БД — только hash, не открытый текст и не Base64)
INSERT INTO users (full_name, email, role, password_hash) VALUES
    ('Салихов Рустам Ильдарович', 'r.salikhov@tattelecom.local', 'Manager', 'AQAAAAIAAYagAAAAEFRDX1NhbHRfTWdyXzIwMjaPUGSDfMRL1GcGWvCSgoqcxKiqN2PSpPw2W3UltTwc5g=='),
    ('Тухбатуллин Булат Айдарович', 'b.tukhbatullin@tattelecom.local', 'Executor', 'AQAAAAIAAYagAAAAEFRDX1NhbHRfRXgxXzIwMjadNgMZS8KO50PRJLWDdhx1eXVVO+VU093mk4nh1CvhwQ=='),
    ('Каримов Айрат Маратович', 'a.karimov@tattelecom.local', 'Executor', 'AQAAAAIAAYagAAAAEFRDX1NhbHRfRXgyXzIwMja1jWgdMeK7X8ZVIOW9DZXkH5RTAkRY50qUSTY46Xshtg=='),
    ('Зарипова Алия Фаритовна', 'a.zaripova@tattelecom.local', 'Viewer', 'AQAAAAIAAYagAAAAEFRDX1NhbHRfVndyXzIwMjY6ynEBDO8qkhtaBBA+6QEKnIXdhEJYfuOP6QhGqOGqcA=='),
    ('Ибрагимов Тимур Рафаэлевич', 't.ibragimov@tattelecom.local', 'Executor', 'AQAAAAIAAYagAAAAEFRDX1NhbHRfRXgzXzIwMjYYLxQxLywXuhkZd9mG4G1xNVR2UDCkh8JCuciyuBwjqw==');

-- 3. Главный объект — Поручения (представлены все 4 обязательных статуса: New, InProgress, Closed, Cancelled)
INSERT INTO assignments (
    number,
    title,
    description,
    department_id,
    status,
    created_at,
    due_date,
    started_at,
    closed_at,
    cancel_reason,
    created_by_user_id,
    assignee_user_id
) VALUES
    (
        'ПОР-2026-0001',
        'Проверить оптическую линию на узле доступа',
        'Выполнить диагностику затухания сигнала после плановых работ и приложить сводку',
        1,
        'New',
        '2026-11-01 09:15:00+03',
        '2026-11-03 17:00:00+03',
        NULL,
        NULL,
        NULL,
        1,
        NULL
    ),
    (
        'ПОР-2026-0002',
        'Подготовить сводку по ночным инцидентам',
        'Собрать данные из системы мониторинга за смену и передать руководителю ЕЦУиМС',
        3,
        'InProgress',
        '2026-11-02 10:30:00+03',
        '2026-11-04 17:00:00+03',
        '2026-11-02 11:10:00+03',
        NULL,
        NULL,
        1,
        2
    ),
    (
        'ПОР-2026-0003',
        'Согласовать окно плановых работ на магистрали',
        'Подготовить график переключения каналов транспортной сети без прерывания сервиса',
        2,
        'Closed',
        '2026-11-03 14:20:00+03',
        '2026-11-06 17:00:00+03',
        '2026-11-03 15:00:00+03',
        '2026-11-04 12:40:00+03',
        NULL,
        1,
        3
    ),
    (
        'ПОР-2026-0004',
        'Выездная проверка резервного питания базового узла',
        'Проверить ёмкость аккумуляторных батарей и работу дизель-генератора на узле связи',
        4,
        'Cancelled',
        '2026-11-04 16:45:00+03',
        '2026-11-07 17:00:00+03',
        NULL,
        NULL,
        'Работы перенесены в плановый график капитального ремонта на следующий квартал',
        1,
        NULL
    ),
    (
        'ПОР-2026-0005',
        'Проверить резервный канал связи на узле Б',
        'После грозы наблюдается затухание сигнала на резервной линии транспортной сети',
        2,
        'New',
        '2026-11-05 11:00:00+03',
        '2026-11-07 12:00:00+03',
        NULL,
        NULL,
        NULL,
        1,
        NULL
    );
