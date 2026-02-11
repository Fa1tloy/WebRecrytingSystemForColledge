using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebRecrytingSystemForColledge.Pages.Admin;

public class IndexModel : PageModel
{
    public int TotalUsers { get; } = 132;
    public int TotalCompanies { get; } = 37;
    public int PendingModeration { get; } = 9;
    public void OnGet() { }
}
