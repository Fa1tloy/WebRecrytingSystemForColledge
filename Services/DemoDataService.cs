using WebRecrytingSystemForColledge.Models;

namespace WebRecrytingSystemForColledge.Services;

public interface IDemoDataService
{
    IReadOnlyList<Vacancy> Vacancies { get; }
    IReadOnlyList<Resume> Resumes { get; }
    IReadOnlyList<ChatPreview> Chats { get; }
    IReadOnlyList<NotificationItem> Notifications { get; }
    IReadOnlyList<ApplicationItem> Applications { get; }
}

public class DemoDataService : IDemoDataService
{
    public IReadOnlyList<Vacancy> Vacancies { get; } =
    [
        new(1, "Junior C# Developer", "АО ТехноВектор", "Томская область", "Полный день", 8, "Гибрид", 45000, 70000, "Месяц", "2 раза в месяц", "Информационные системы", "Разработка внутренних веб-сервисов.", "Разработка и сопровождение ASP.NET Core приложений. Работа с наставником, code review и участие в спринтах.", "+7 900 123-11-22", "https://technovector.example", "https://placehold.co/80x80"),
        new(2, "Стажёр QA", "ООО СофтСтарт", "Новосибирская область", "Гибкий", 6, "Удалённая", 25000, 40000, "Месяц", "Еженедельно", "Тестирование ПО", "Ручное тестирование web и mobile.", "Проведение тест-кейсов, оформление баг-репортов, участие в регрессионных прогонах.", "+7 901 451-02-03", "https://softstart.example", "https://placehold.co/80x80"),
        new(3, "Техник по сетям", "Колледж-Сервис", "Кемеровская область", "Сменный график", 12, "На месте работодателя", 38000, 55000, "Смена", "После смены", "Сетевое и системное администрирование", "Обслуживание локальной сети и оборудования.", "Монтаж, диагностика и обслуживание сетевой инфраструктуры колледжа и партнеров.", "+7 913 123-77-77", "https://college-service.example", "https://placehold.co/80x80")
    ];

    public IReadOnlyList<Resume> Resumes { get; } =
    [
        new(1, "Иванов Иван", "Томск", true, "активно ищет", 20, "Стажировка", "Гибкий график", "Информационные системы", "Мужской", 55000, "C#, ASP.NET Core, SQL", false, "B", "Практика в ИТ-отделе колледжа 3 месяца", "+7 900 555-11-22", new DateOnly(2005, 3, 10), "ИС-31", 2026, "Средний"),
        new(2, "Петрова Анна", "Новосибирск", false, "рассматривает", 19, "Частичная занятость", "Удаленная работа", "Дизайн", "Женский", 40000, "Figma, UI/UX, Photoshop", true, "B", "Практика в digital-агентстве", "+7 923 200-00-11", new DateOnly(2006, 7, 21), "ДЗ-21", 2027, "Продвинутый"),
        new(3, "Сидоров Максим", "Кемерово", true, "получил предложение", 21, "Полная занятость", "Полный день", "Сетевое и системное администрирование", "Мужской", 60000, "Linux, Cisco, Bash", true, "BC", "Производственная практика в провайдере связи", "+7 952 333-90-00", new DateOnly(2004, 11, 2), "СА-41", 2025, "Средний")
    ];

    public IReadOnlyList<ChatPreview> Chats { get; } =
    [
        new(1, "HR ТехноВектор", "Здравствуйте! Можем пригласить на собеседование.", false, DateTime.UtcNow.AddMinutes(-12)),
        new(2, "Иванов Иван", "Отправил обновлённое резюме", true, DateTime.UtcNow.AddHours(-2))
    ];

    public IReadOnlyList<NotificationItem> Notifications { get; } =
    [
        new(1, "отклик", "Ваш отклик по вакансии Junior C# Developer просмотрен.", DateTime.UtcNow.AddHours(-4), false),
        new(2, "сообщение", "Новое сообщение в чате с HR ТехноВектор.", DateTime.UtcNow.AddMinutes(-30), false),
        new(3, "приглашение", "Вас пригласили на собеседование 14.03 в 10:00.", DateTime.UtcNow.AddDays(-1), true)
    ];

    public IReadOnlyList<ApplicationItem> Applications { get; } =
    [
        new(1, 1, "просмотрено", DateTime.UtcNow.AddDays(-3)),
        new(2, 2, "отправлено", DateTime.UtcNow.AddDays(-1)),
        new(3, 3, "приглашение", DateTime.UtcNow.AddHours(-8))
    ];
}
