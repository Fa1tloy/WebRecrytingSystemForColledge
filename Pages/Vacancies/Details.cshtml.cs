using Microsoft.AspNetCore.Mvc.RazorPages;
using WebRecrytingSystemForColledge.Models;
using WebRecrytingSystemForColledge.Services;

namespace WebRecrytingSystemForColledge.Pages.Vacancies;

public class DetailsModel(IDemoDataService dataService) : PageModel
{
    public Vacancy? Vacancy { get; private set; }

    public void OnGet(int id) => Vacancy = dataService.Vacancies.FirstOrDefault(v => v.Id == id);
}
