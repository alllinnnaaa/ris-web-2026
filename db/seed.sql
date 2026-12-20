-- ЛР9: учебные данные

-- 1. Пользователи
INSERT INTO users (full_name, email)
VALUES
    ('Сидоров Сидор Сидорович', 'sidorov@example.com'),
    ('Николаев Николай Николаевич', 'nikolaev@example.com')
ON CONFLICT (email) DO NOTHING;


-- 2. Счётчики электроэнергии
INSERT INTO meters (meter_number, address)
VALUES
    ('METER-001', 'ул. Ленина, д. 10'),
    ('METER-002', 'ул. Мира, д. 25')
ON CONFLICT (meter_number) DO NOTHING;


-- 3. Заявки с четырьмя допустимыми статусами
INSERT INTO tickets (
    number,
    title,
    description,
    meter_id,
    status,
    created_by_user_id,
    assignee_user_id
)
VALUES
(
    'АН-2026-0001',
    'Высокое энергопотребление',
    'Обнаружено необычно высокое потребление электроэнергии.',
    (SELECT id FROM meters WHERE meter_number = 'METER-001'),
    'New',
    (SELECT id FROM users WHERE email = 'sidorov@example.com'),
    NULL
),
(
    'АН-2026-0002',
    'Проверка показаний счётчика',
    'Необходимо проверить корректность показаний счётчика.',
    (SELECT id FROM meters WHERE meter_number = 'METER-002'),
    'InProgress',
    (SELECT id FROM users WHERE email = 'sidorov@example.com'),
    (SELECT id FROM users WHERE email = 'nikolaev@example.com')
),
(
    'АН-2026-0003',
    'Анализ расхода энергии',
    'Требуется провести анализ изменения расхода энергии.',
    (SELECT id FROM meters WHERE meter_number = 'METER-001'),
    'Closed',
    (SELECT id FROM users WHERE email = 'nikolaev@example.com'),
    (SELECT id FROM users WHERE email = 'sidorov@example.com')
),
(
    'АН-2026-0004',
    'Проверка аномалии',
    'Заявка отменена после повторной проверки данных.',
    (SELECT id FROM meters WHERE meter_number = 'METER-002'),
    'Cancelled',
    (SELECT id FROM users WHERE email = 'sidorov@example.com'),
    NULL
)
ON CONFLICT (number) DO NOTHING;