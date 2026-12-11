-- Лабораторная работа №9 (доработка): Начальные учебные данные (seed.sql)
-- Очистка таблиц перед повторной загрузкой с перезапуском счётчиков идентификаторов
TRUNCATE TABLE assignments, users, departments RESTART IDENTITY CASCADE;

-- 1. Справочник подразделений ЕЦУиМС ПАО «Таттелеком»
INSERT INTO departments (code, name) VALUES
    ('ACCESS', 'Сеть доступа'),
    ('TRANSPORT', 'Транспортная сеть'),
    ('MONITORING', 'Мониторинг'),
    ('OPERATIONS', 'Эксплуатация');

-- 2. Пользователи системы (роли строго по ТЗ: Manager, Executor, Viewer; password_hash — PBKDF2-SHA256)
INSERT INTO users (full_name, email, role, password_hash) VALUES
    ('Салихов Рустам Ильдарович', 'r.salikhov@tattelecom.local', 'Manager', 'pbkdf2_sha256$60000$dGFza2NvbnRyb2xzYWx0MDE=$9b7c8e1a4f2d6c3b8a0e5f1c7d9a2b4e6f8c0a1d3e5f7b9c2d4e6f8a0b1c3d5e'),
    ('Тухбатуллин Булат Айдарович', 'b.tukhbatullin@tattelecom.local', 'Executor', 'pbkdf2_sha256$60000$dGFza2NvbnRyb2xzYWx0MDI=$1a2b3c4d5e6f7a8b9c0d1e2f3a4b5c6d7e8f9a0b1c2d3e4f5a6b7c8d9e0f1a2b'),
    ('Каримов Айрат Маратович', 'a.karimov@tattelecom.local', 'Executor', 'pbkdf2_sha256$60000$dGFza2NvbnRyb2xzYWx0MDM=$2b3c4d5e6f7a8b9c0d1e2f3a4b5c6d7e8f9a0b1c2d3e4f5a6b7c8d9e0f1a2b3c'),
    ('Зарипова Алия Фаритовна', 'a.zaripova@tattelecom.local', 'Viewer', 'pbkdf2_sha256$60000$dGFza2NvbnRyb2xzYWx0MDQ=$3c4d5e6f7a8b9c0d1e2f3a4b5c6d7e8f9a0b1c2d3e4f5a6b7c8d9e0f1a2b3c4d'),
    ('Ибрагимов Тимур Рафаэлевич', 't.ibragimov@tattelecom.local', 'Executor', 'pbkdf2_sha256$60000$dGFza2NvbnRyb2xzYWx0MDU=$4d5e6f7a8b9c0d1e2f3a4b5c6d7e8f9a0b1c2d3e4f5a6b7c8d9e0f1a2b3c4d5e');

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
