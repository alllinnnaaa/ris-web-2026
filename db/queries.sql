-- ЛР9: обязательные SQL-запросы

-- 1. Фильтрация и сортировка заявок
-- Показывает новые заявки, начиная с самых последних
SELECT number, title, status, created_at
FROM tickets
WHERE status = 'New'
ORDER BY created_at DESC;


-- 2. JOIN
-- Показывает заявки вместе с адресами счётчиков
SELECT
    t.number,
    t.title,
    m.meter_number,
    m.address,
    t.status
FROM tickets AS t
JOIN meters AS m ON m.id = t.meter_id
ORDER BY t.created_at DESC;


-- 3. JOIN с пользователями
-- Показывает создателя и исполнителя каждой заявки
SELECT
    t.number,
    t.title,
    creator.full_name AS created_by,
    assignee.full_name AS assignee
FROM tickets AS t
LEFT JOIN users AS creator
    ON creator.id = t.created_by_user_id
LEFT JOIN users AS assignee
    ON assignee.id = t.assignee_user_id
ORDER BY t.number;


-- 4. GROUP BY
-- Подсчитывает количество заявок по каждому статусу
SELECT
    status,
    COUNT(*) AS ticket_count
FROM tickets
GROUP BY status
ORDER BY status;