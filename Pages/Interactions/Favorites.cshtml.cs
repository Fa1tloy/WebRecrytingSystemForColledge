using Microsoft.AspNetCore.Mvc.RazorPages;
using WebRecrytingSystemForColledge.Models;
using WebRecrytingSystemForColledge.Services;

namespace WebRecrytingSystemForColledge.Pages.Interactions;

public class FavoritesModel(IDemoDataService dataService) : PageModel
{
    public IReadOnlyList<Vacancy> Vacancies { get; private set; } = [];
    public IReadOnlyList<Resume> Resumes { get; private set; } = [];

    public void OnGet()
    {
        Vacancies = dataService.Vacancies.Take(2).ToList();
        Resumes = dataService.Resumes.Take(2).ToList();
    }
}
