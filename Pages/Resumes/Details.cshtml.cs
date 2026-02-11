using Microsoft.AspNetCore.Mvc.RazorPages;
using WebRecrytingSystemForColledge.Models;
using WebRecrytingSystemForColledge.Services;

namespace WebRecrytingSystemForColledge.Pages.Resumes;

public class DetailsModel(IDemoDataService dataService) : PageModel
{
    public Resume? Resume { get; private set; }

    public void OnGet(int id) => Resume = dataService.Resumes.FirstOrDefault(r => r.Id == id);
}
