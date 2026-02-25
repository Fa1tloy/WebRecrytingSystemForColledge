USE college_career_portal;

INSERT IGNORE INTO specialties(name) VALUES
('Информационные системы'),
('Тестирование ПО'),
('Сетевое и системное администрирование');

INSERT IGNORE INTO users(role_id, email, password_hash, full_name, phone, city)
VALUES
((SELECT id FROM roles WHERE code='student'), 'ivanov@student.local', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'Иванов Иван', '+7 900 555-11-22', 'Томск'),
((SELECT id FROM roles WHERE code='student'), 'petrova@student.local', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'Петрова Анна', '+7 923 200-00-11', 'Новосибирск'),
((SELECT id FROM roles WHERE code='employer'), 'hr@technovector.local', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'HR ТехноВектор', '+7 900 123-11-22', 'Томск');

INSERT INTO companies(owner_user_id, name, logo_url, website, description, is_verified)
SELECT u.id, 'АО ТехноВектор', 'https://placehold.co/80x80', 'https://technovector.example', 'ИТ-компания.', 1
FROM users u
WHERE u.email = 'hr@technovector.local'
AND NOT EXISTS (SELECT 1 FROM companies c WHERE c.name = 'АО ТехноВектор');

INSERT INTO resumes(user_id, gender, city, phone, birth_date, specialty_id, `group`, graduation_year, search_status, employment_type, work_schedule, salary_expectation, skills, skill_level, practice_info, ready_for_trips, has_car, driver_license, moderation_status)
SELECT u.id, 'Мужской', 'Томск', '+7 900 555-11-22', '2005-03-10', s.id, 'ИС-31', 2026, 'активно ищет', 'Стажировка', 'Гибкий график', 55000, 'C#, ASP.NET Core, SQL', 'Средний', 'Практика в ИТ-отделе колледжа 3 месяца', 1, 0, 'B', 'approved'
FROM users u
JOIN specialties s ON s.name='Информационные системы'
WHERE u.email='ivanov@student.local'
AND NOT EXISTS (SELECT 1 FROM resumes r WHERE r.user_id = u.id);

INSERT INTO resumes(user_id, gender, city, phone, birth_date, specialty_id, `group`, graduation_year, search_status, employment_type, work_schedule, salary_expectation, skills, skill_level, practice_info, ready_for_trips, has_car, driver_license, moderation_status)
SELECT u.id, 'Женский', 'Новосибирск', '+7 923 200-00-11', '2006-07-21', s.id, 'ИС-21', 2027, 'рассматривает', 'Частичная занятость', 'Удаленная работа', 40000, 'Figma, UI/UX, Photoshop', 'Продвинутый', 'Практика в digital-агентстве', 0, 1, 'B', 'approved'
FROM users u
JOIN specialties s ON s.name='Тестирование ПО'
WHERE u.email='petrova@student.local'
AND NOT EXISTS (SELECT 1 FROM resumes r WHERE r.user_id = u.id);

INSERT INTO vacancies(company_id, title, region, schedule, hours_per_day, work_format, salary_from, salary_to, salary_period, payment_frequency, specialty_id, short_description, description, contacts, moderation_status)
SELECT c.id, 'Junior C# Developer', 'Томская область', 'Полный день', 8, 'Гибрид', 45000, 70000, 'Месяц', '2 раза в месяц', s.id, 'Разработка внутренних веб-сервисов.', 'Разработка и сопровождение ASP.NET Core приложений.', '+7 900 123-11-22', 'approved'
FROM companies c
JOIN specialties s ON s.name='Информационные системы'
WHERE c.name='АО ТехноВектор'
AND NOT EXISTS (SELECT 1 FROM vacancies v WHERE v.title='Junior C# Developer');

INSERT INTO chats(student_user_id, employer_user_id)
SELECT su.id, eu.id
FROM users su, users eu
WHERE su.email='ivanov@student.local' AND eu.email='hr@technovector.local'
ON DUPLICATE KEY UPDATE student_user_id=student_user_id;

INSERT INTO messages(chat_id, sender_user_id, body)
SELECT c.id, eu.id, 'Здравствуйте! Можем пригласить на собеседование.'
FROM chats c
JOIN users su ON su.id = c.student_user_id
JOIN users eu ON eu.id = c.employer_user_id
WHERE su.email='ivanov@student.local' AND eu.email='hr@technovector.local'
AND NOT EXISTS (
    SELECT 1 FROM messages m WHERE m.chat_id = c.id AND m.body = 'Здравствуйте! Можем пригласить на собеседование.'
);

INSERT INTO notifications(user_id, event_type, payload, is_read)
SELECT u.id, 'отклик', 'Ваш отклик по вакансии Junior C# Developer просмотрен.', 0
FROM users u
WHERE u.email='ivanov@student.local'
AND NOT EXISTS (
    SELECT 1 FROM notifications n WHERE n.user_id = u.id AND n.event_type='отклик'
);

INSERT IGNORE INTO applications(vacancy_id, resume_id, status)
SELECT v.id, r.id, 'просмотрено'
FROM vacancies v
JOIN resumes r ON 1=1
JOIN users u ON u.id = r.user_id
WHERE v.title='Junior C# Developer' AND u.email='ivanov@student.local';
