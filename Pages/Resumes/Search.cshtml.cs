using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebRecrytingSystemForColledge.Models;
using WebRecrytingSystemForColledge.Services;

namespace WebRecrytingSystemForColledge.Pages.Resumes;

public class SearchModel(IDemoDataService dataService) : PageModel
{
    [BindProperty(SupportsGet = true)] public string? Query { get; set; }
    [BindProperty(SupportsGet = true)] public string? City { get; set; }
    [BindProperty(SupportsGet = true)] public bool? ReadyForTrips { get; set; }
    [BindProperty(SupportsGet = true)] public string? SearchStatus { get; set; }
    [BindProperty(SupportsGet = true)] public int? AgeFrom { get; set; }
    [BindProperty(SupportsGet = true)] public int? AgeTo { get; set; }
    [BindProperty(SupportsGet = true)] public string? EmploymentType { get; set; }
    [BindProperty(SupportsGet = true)] public string? WorkSchedule { get; set; }
    [BindProperty(SupportsGet = true)] public string? Specialty { get; set; }
    [BindProperty(SupportsGet = true)] public string? Gender { get; set; }
    [BindProperty(SupportsGet = true)] public decimal? Salary { get; set; }
    [BindProperty(SupportsGet = true)] public string? Skills { get; set; }
    [BindProperty(SupportsGet = true)] public bool? HasCar { get; set; }
    [BindProperty(SupportsGet = true)] public string? DriverLicense { get; set; }

    public IReadOnlyList<Resume> Results { get; private set; } = [];

    public void OnGet()
    {
        var query = dataService.Resumes.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(Query))
            query = query.Where(r => r.FullName.Contains(Query, StringComparison.OrdinalIgnoreCase) || r.Specialty.Contains(Query, StringComparison.OrdinalIgnoreCase) || r.Skills.Contains(Query, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(City)) query = query.Where(r => r.City.Contains(City, StringComparison.OrdinalIgnoreCase));
        if (ReadyForTrips.HasValue) query = query.Where(r => r.ReadyForTrips == ReadyForTrips.Value);
        if (!string.IsNullOrWhiteSpace(SearchStatus)) query = query.Where(r => r.SearchStatus.Contains(SearchStatus, StringComparison.OrdinalIgnoreCase));
        if (AgeFrom.HasValue) query = query.Where(r => r.Age >= AgeFrom.Value);
        if (AgeTo.HasValue) query = query.Where(r => r.Age <= AgeTo.Value);
        if (!string.IsNullOrWhiteSpace(EmploymentType)) query = query.Where(r => r.EmploymentType.Contains(EmploymentType, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(WorkSchedule)) query = query.Where(r => r.WorkSchedule.Contains(WorkSchedule, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(Specialty)) query = query.Where(r => r.Specialty.Contains(Specialty, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(Gender)) query = query.Where(r => r.Gender.Contains(Gender, StringComparison.OrdinalIgnoreCase));
        if (Salary.HasValue) query = query.Where(r => r.SalaryExpectation >= Salary.Value);
        if (!string.IsNullOrWhiteSpace(Skills)) query = query.Where(r => r.Skills.Contains(Skills, StringComparison.OrdinalIgnoreCase));
        if (HasCar.HasValue) query = query.Where(r => r.HasCar == HasCar.Value);
        if (!string.IsNullOrWhiteSpace(DriverLicense)) query = query.Where(r => r.DriverLicense.Contains(DriverLicense, StringComparison.OrdinalIgnoreCase));

        Results = query.ToList();
    }
}
