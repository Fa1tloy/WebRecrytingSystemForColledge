using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebRecrytingSystemForColledge.Models;
using WebRecrytingSystemForColledge.Services;

namespace WebRecrytingSystemForColledge.Pages.Account;

public class LoginModel(IUserContextService userContext) : PageModel
{
    [BindProperty]
    public UserRole Role { get; set; } = UserRole.Student;

    public IEnumerable<SelectListItem> Roles { get; } =
    [
        new("Студент", UserRole.Student.ToString()),
        new("Работодатель", UserRole.Employer.ToString()),
        new("Администратор", UserRole.Admin.ToString())
    ];

    public IActionResult OnPost()
    {
        userContext.SignIn(Role);
        var route = Role == UserRole.Employer ? "/Resumes/Search" : "/Vacancies/Search";
        return RedirectToPage(route);
    }
}
