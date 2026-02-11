using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebRecrytingSystemForColledge.Services;

namespace WebRecrytingSystemForColledge.Pages.Account;

public class LogoutModel(IUserContextService userContext) : PageModel
{
    public IActionResult OnGet()
    {
        userContext.SignOut();
        return RedirectToPage("/Index");
    }
}
