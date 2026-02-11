using Microsoft.AspNetCore.Mvc.RazorPages;
using WebRecrytingSystemForColledge.Models;
using WebRecrytingSystemForColledge.Services;

namespace WebRecrytingSystemForColledge.Pages.Interactions;

public class ChatsModel(IDemoDataService dataService) : PageModel
{
    public IReadOnlyList<ChatPreview> Chats { get; private set; } = [];
    public void OnGet() => Chats = dataService.Chats;
}
