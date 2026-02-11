using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebRecrytingSystemForColledge.Models;
using WebRecrytingSystemForColledge.Services;

namespace WebRecrytingSystemForColledge.Pages.Vacancies;

public class SearchModel(IDemoDataService dataService) : PageModel
{
    [BindProperty(SupportsGet = true)] public string? Query { get; set; }
    [BindProperty(SupportsGet = true)] public string? Region { get; set; }
    [BindProperty(SupportsGet = true)] public string? Schedule { get; set; }
    [BindProperty(SupportsGet = true)] public int? HoursPerDay { get; set; }
    [BindProperty(SupportsGet = true)] public string? WorkFormat { get; set; }
    [BindProperty(SupportsGet = true)] public decimal? SalaryFrom { get; set; }
    [BindProperty(SupportsGet = true)] public decimal? SalaryTo { get; set; }
    [BindProperty(SupportsGet = true)] public string? SalaryPeriod { get; set; }
    [BindProperty(SupportsGet = true)] public string? PaymentFrequency { get; set; }
    [BindProperty(SupportsGet = true)] public string? Company { get; set; }
    [BindProperty(SupportsGet = true)] public string? Specialty { get; set; }

    public IReadOnlyList<Vacancy> Results { get; private set; } = [];

    public void OnGet()
    {
        var query = dataService.Vacancies.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(Query))
            query = query.Where(v => v.Title.Contains(Query, StringComparison.OrdinalIgnoreCase) || v.Company.Contains(Query, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(Region)) query = query.Where(v => v.Region.Contains(Region, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(Schedule)) query = query.Where(v => v.Schedule.Contains(Schedule, StringComparison.OrdinalIgnoreCase));
        if (HoursPerDay.HasValue) query = query.Where(v => v.HoursPerDay == HoursPerDay.Value);
        if (!string.IsNullOrWhiteSpace(WorkFormat)) query = query.Where(v => v.WorkFormat.Equals(WorkFormat, StringComparison.OrdinalIgnoreCase));
        if (SalaryFrom.HasValue) query = query.Where(v => v.SalaryFrom >= SalaryFrom.Value);
        if (SalaryTo.HasValue) query = query.Where(v => v.SalaryTo <= SalaryTo.Value);
        if (!string.IsNullOrWhiteSpace(SalaryPeriod)) query = query.Where(v => v.SalaryPeriod.Equals(SalaryPeriod, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(PaymentFrequency)) query = query.Where(v => v.PaymentFrequency.Contains(PaymentFrequency, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(Company)) query = query.Where(v => v.Company.Contains(Company, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(Specialty)) query = query.Where(v => v.Specialty.Contains(Specialty, StringComparison.OrdinalIgnoreCase));

        Results = query.ToList();
    }
}
