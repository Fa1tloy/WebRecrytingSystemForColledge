using Microsoft.AspNetCore.Mvc.RazorPages;
using WebRecrytingSystemForColledge.Models;
using WebRecrytingSystemForColledge.Services;

namespace WebRecrytingSystemForColledge.Pages.Profile;

public class IndexModel(IUserContextService userContext) : PageModel
{
    public string RoleName { get; private set; } = "Гость";

    public void OnGet()
    {
        RoleName = userContext.CurrentRole switch
        {
            UserRole.Student => "Студент",
            UserRole.Employer => "Работодатель",
            UserRole.Admin => "Администратор",
            _ => "Гость"
        };
    }
}
