using WebRecrytingSystemForColledge.Models;

namespace WebRecrytingSystemForColledge.Services;

public interface IUserContextService
{
    UserRole CurrentRole { get; }
    bool IsAuthorized { get; }
    void SignIn(UserRole role);
    void SignOut();
}

public class UserContextService(IHttpContextAccessor accessor) : IUserContextService
{
    private const string RoleCookie = "wrc_role";

    public UserRole CurrentRole
    {
        get
        {
            var roleRaw = accessor.HttpContext?.Request.Cookies[RoleCookie];
            return Enum.TryParse<UserRole>(roleRaw, true, out var parsed) ? parsed : UserRole.Guest;
        }
    }

    public bool IsAuthorized => CurrentRole != UserRole.Guest;

    public void SignIn(UserRole role)
    {
        accessor.HttpContext?.Response.Cookies.Append(RoleCookie, role.ToString(), new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddDays(30),
            IsEssential = true,
            HttpOnly = true,
            SameSite = SameSiteMode.Lax
        });
    }

    public void SignOut() => accessor.HttpContext?.Response.Cookies.Delete(RoleCookie);
}
