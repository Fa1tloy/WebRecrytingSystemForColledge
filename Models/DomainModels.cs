namespace WebRecrytingSystemForColledge.Models;

public enum UserRole
{
    Guest,
    Student,
    Employer,
    Admin
}

public record Vacancy(
    int Id,
    string Title,
    string Company,
    string Region,
    string Schedule,
    int HoursPerDay,
    string WorkFormat,
    decimal SalaryFrom,
    decimal SalaryTo,
    string SalaryPeriod,
    string PaymentFrequency,
    string Specialty,
    string ShortDescription,
    string FullDescription,
    string Contacts,
    string CompanySite,
    string LogoUrl);

public record Resume(
    int Id,
    string FullName,
    string City,
    bool ReadyForTrips,
    string SearchStatus,
    int Age,
    string EmploymentType,
    string WorkSchedule,
    string Specialty,
    string Gender,
    decimal SalaryExpectation,
    string Skills,
    bool HasCar,
    string DriverLicense,
    string PracticeInfo,
    string Phone,
    DateOnly BirthDate,
    string Group,
    int GraduationYear,
    string SkillLevel);

public record ChatPreview(int Id, string PeerName, string LastMessage, bool IsRead, DateTime UpdatedAt);

public record NotificationItem(int Id, string EventType, string Message, DateTime CreatedAt, bool IsRead);

public record ApplicationItem(int VacancyId, int ResumeId, string Status, DateTime CreatedAt);
