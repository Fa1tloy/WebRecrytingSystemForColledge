using MySqlConnector;
using WebRecrytingSystemForColledge.Models;

namespace WebRecrytingSystemForColledge.Services;

public class MySqlDemoDataService(IConfiguration configuration) : IDemoDataService
{
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

    public IReadOnlyList<Vacancy> Vacancies => LoadVacancies();
    public IReadOnlyList<Resume> Resumes => LoadResumes();
    public IReadOnlyList<ChatPreview> Chats => LoadChats();
    public IReadOnlyList<NotificationItem> Notifications => LoadNotifications();
    public IReadOnlyList<ApplicationItem> Applications => LoadApplications();

    private IReadOnlyList<Vacancy> LoadVacancies()
    {
        const string sql = @"
SELECT
    v.id,
    v.title,
    c.name AS company,
    COALESCE(v.region, '') AS region,
    COALESCE(v.schedule, '') AS schedule,
    COALESCE(v.hours_per_day, 0) AS hours_per_day,
    COALESCE(v.work_format, '') AS work_format,
    COALESCE(v.salary_from, 0) AS salary_from,
    COALESCE(v.salary_to, 0) AS salary_to,
    COALESCE(v.salary_period, '') AS salary_period,
    COALESCE(v.payment_frequency, '') AS payment_frequency,
    COALESCE(s.name, '') AS specialty,
    COALESCE(v.short_description, '') AS short_description,
    COALESCE(v.description, '') AS full_description,
    COALESCE(v.contacts, '') AS contacts,
    COALESCE(c.website, '') AS company_site,
    COALESCE(c.logo_url, 'https://placehold.co/80x80') AS logo_url
FROM vacancies v
JOIN companies c ON c.id = v.company_id
LEFT JOIN specialties s ON s.id = v.specialty_id
ORDER BY v.created_at DESC;";

        using var connection = new MySqlConnection(_connectionString);
        connection.Open();
        using var command = new MySqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        var result = new List<Vacancy>();
        while (reader.Read())
        {
            result.Add(new Vacancy(
                ToInt(reader["id"]),
                ToStringValue(reader["title"]),
                ToStringValue(reader["company"]),
                ToStringValue(reader["region"]),
                ToStringValue(reader["schedule"]),
                ToInt(reader["hours_per_day"]),
                ToStringValue(reader["work_format"]),
                ToDecimal(reader["salary_from"]),
                ToDecimal(reader["salary_to"]),
                ToStringValue(reader["salary_period"]),
                ToStringValue(reader["payment_frequency"]),
                ToStringValue(reader["specialty"]),
                ToStringValue(reader["short_description"]),
                ToStringValue(reader["full_description"]),
                ToStringValue(reader["contacts"]),
                ToStringValue(reader["company_site"]),
                ToStringValue(reader["logo_url"])));
        }

        return result;
    }

    private IReadOnlyList<Resume> LoadResumes()
    {
        const string sql = @"
SELECT
    r.id,
    u.full_name,
    COALESCE(r.city, COALESCE(u.city, '')) AS city,
    r.ready_for_trips,
    COALESCE(r.search_status, '') AS search_status,
    TIMESTAMPDIFF(YEAR, COALESCE(r.birth_date, DATE_SUB(CURDATE(), INTERVAL 18 YEAR)), CURDATE()) AS age,
    COALESCE(r.employment_type, '') AS employment_type,
    COALESCE(r.work_schedule, '') AS work_schedule,
    COALESCE(s.name, '') AS specialty,
    COALESCE(r.gender, '') AS gender,
    COALESCE(r.salary_expectation, 0) AS salary_expectation,
    COALESCE(r.skills, '') AS skills,
    r.has_car,
    COALESCE(r.driver_license, '') AS driver_license,
    COALESCE(r.practice_info, '') AS practice_info,
    COALESCE(r.phone, COALESCE(u.phone, '')) AS phone,
    COALESCE(r.birth_date, DATE_SUB(CURDATE(), INTERVAL 18 YEAR)) AS birth_date,
    COALESCE(r.`group`, '') AS student_group,
    COALESCE(r.graduation_year, YEAR(CURDATE())) AS graduation_year,
    COALESCE(r.skill_level, '') AS skill_level
FROM resumes r
JOIN users u ON u.id = r.user_id
LEFT JOIN specialties s ON s.id = r.specialty_id
ORDER BY r.updated_at DESC;";

        using var connection = new MySqlConnection(_connectionString);
        connection.Open();
        using var command = new MySqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        var result = new List<Resume>();
        while (reader.Read())
        {
            result.Add(new Resume(
                ToInt(reader["id"]),
                ToStringValue(reader["full_name"]),
                ToStringValue(reader["city"]),
                ToBool(reader["ready_for_trips"]),
                ToStringValue(reader["search_status"]),
                ToInt(reader["age"]),
                ToStringValue(reader["employment_type"]),
                ToStringValue(reader["work_schedule"]),
                ToStringValue(reader["specialty"]),
                ToStringValue(reader["gender"]),
                ToDecimal(reader["salary_expectation"]),
                ToStringValue(reader["skills"]),
                ToBool(reader["has_car"]),
                ToStringValue(reader["driver_license"]),
                ToStringValue(reader["practice_info"]),
                ToStringValue(reader["phone"]),
                DateOnly.FromDateTime(ToDateTime(reader["birth_date"])),
                ToStringValue(reader["student_group"]),
                ToInt(reader["graduation_year"]),
                ToStringValue(reader["skill_level"])));
        }

        return result;
    }

    private IReadOnlyList<ChatPreview> LoadChats()
    {
        const string sql = @"
SELECT
    c.id,
    CONCAT('Чат #', c.id) AS peer_name,
    COALESCE((
        SELECT m.body
        FROM messages m
        WHERE m.chat_id = c.id
        ORDER BY m.created_at DESC
        LIMIT 1
    ), 'Нет сообщений') AS last_message,
    1 AS is_read,
    COALESCE((
        SELECT m.created_at
        FROM messages m
        WHERE m.chat_id = c.id
        ORDER BY m.created_at DESC
        LIMIT 1
    ), c.created_at) AS updated_at
FROM chats c
ORDER BY updated_at DESC;";

        using var connection = new MySqlConnection(_connectionString);
        connection.Open();
        using var command = new MySqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        var result = new List<ChatPreview>();
        while (reader.Read())
        {
            result.Add(new ChatPreview(
                ToInt(reader["id"]),
                ToStringValue(reader["peer_name"]),
                ToStringValue(reader["last_message"]),
                ToBool(reader["is_read"]),
                ToDateTime(reader["updated_at"])));
        }

        return result;
    }

    private IReadOnlyList<NotificationItem> LoadNotifications()
    {
        const string sql = @"
SELECT id, event_type, COALESCE(payload, '') AS message, created_at, is_read
FROM notifications
ORDER BY created_at DESC
LIMIT 50;";

        using var connection = new MySqlConnection(_connectionString);
        connection.Open();
        using var command = new MySqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        var result = new List<NotificationItem>();
        while (reader.Read())
        {
            var message = ToStringValue(reader["message"]);
            result.Add(new NotificationItem(
                ToInt(reader["id"]),
                ToStringValue(reader["event_type"]),
                string.IsNullOrWhiteSpace(message) ? "Системное уведомление" : message,
                ToDateTime(reader["created_at"]),
                ToBool(reader["is_read"])));
        }

        return result;
    }

    private IReadOnlyList<ApplicationItem> LoadApplications()
    {
        const string sql = @"
SELECT vacancy_id, resume_id, status, created_at
FROM applications
ORDER BY created_at DESC;";

        using var connection = new MySqlConnection(_connectionString);
        connection.Open();
        using var command = new MySqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        var result = new List<ApplicationItem>();
        while (reader.Read())
        {
            result.Add(new ApplicationItem(
                ToInt(reader["vacancy_id"]),
                ToInt(reader["resume_id"]),
                ToStringValue(reader["status"]),
                ToDateTime(reader["created_at"])));
        }

        return result;
    }

    private static string ToStringValue(object? value) => Convert.ToString(value) ?? string.Empty;
    private static int ToInt(object? value) => Convert.ToInt32(value);
    private static decimal ToDecimal(object? value) => Convert.ToDecimal(value);
    private static bool ToBool(object? value) => Convert.ToBoolean(value);
    private static DateTime ToDateTime(object? value) => Convert.ToDateTime(value);
}
