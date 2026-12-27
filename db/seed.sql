-- ЛР9: учебные данные для системы учёта заявок
-- Выполнять ПОСЛЕ применения миграций EF Core.
-- Пароли и их хеши в этом файле не хранятся.

-- 1. Справочник ролей

INSERT INTO roles (name)
VALUES
    ('dispatcher'),
    ('engineer')
ON CONFLICT (name) DO NOTHING;

-- 2. Справочник статусов заявок

INSERT INTO ticket_statuses (name)
VALUES
    ('New'),
    ('InProgress'),
    ('Closed'),
    ('Cancelled')
ON CONFLICT (name) DO NOTHING;

-- 3. Демонстрационные пользователи

INSERT INTO users (
    full_name,
    email,
    username,
    password_hash,
    role
)
VALUES
    (
        'Диспетчер энергослужбы',
        'dispatcher@energy.local',
        'dispatcher',
        NULL,
        'dispatcher'
    ),
    (
        'Инженер-энергетик',
        'engineer@energy.local',
        'engineer',
        NULL,
        'engineer'
    )
ON CONFLICT (username) DO UPDATE
SET
    full_name = EXCLUDED.full_name,
    email = EXCLUDED.email,
    role = EXCLUDED.role;

-- 4. Счётчики электроэнергии

INSERT INTO meters (
    meter_number,
    address
)
VALUES
    ('METER-001', 'ул. Ленина, д. 10'),
    ('METER-002', 'ул. Мира, д. 25')
ON CONFLICT (meter_number) DO NOTHING;

-- 5. Демонстрационные заявки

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
    (SELECT id FROM users WHERE username = 'dispatcher'),
    NULL
),
(
    'АН-2026-0002',
    'Проверка показаний счётчика',
    'Необходимо проверить корректность показаний счётчика.',
    (SELECT id FROM meters WHERE meter_number = 'METER-002'),
    'InProgress',
    (SELECT id FROM users WHERE username = 'dispatcher'),
    (SELECT id FROM users WHERE username = 'engineer')
),
(
    'АН-2026-0003',
    'Анализ расхода энергии',
    'Требуется провести анализ изменения расхода энергии.',
    (SELECT id FROM meters WHERE meter_number = 'METER-001'),
    'Closed',
    (SELECT id FROM users WHERE username = 'dispatcher'),
    (SELECT id FROM users WHERE username = 'engineer')
),
(
    'АН-2026-0004',
    'Проверка обнаруженной аномалии',
    'Заявка отменена после повторной проверки данных.',
    (SELECT id FROM meters WHERE meter_number = 'METER-002'),
    'Cancelled',
    (SELECT id FROM users WHERE username = 'dispatcher'),
    NULL
)
ON CONFLICT (number) DO NOTHING;