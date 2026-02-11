using Microsoft.AspNetCore.Mvc.RazorPages;
using WebRecrytingSystemForColledge.Models;
using WebRecrytingSystemForColledge.Services;

namespace WebRecrytingSystemForColledge.Pages.Interactions;

public class NotificationsModel(IDemoDataService dataService) : PageModel
{
    public IReadOnlyList<NotificationItem> Notifications { get; private set; } = [];
    public void OnGet() => Notifications = dataService.Notifications.OrderByDescending(n => n.CreatedAt).ToList();
}
