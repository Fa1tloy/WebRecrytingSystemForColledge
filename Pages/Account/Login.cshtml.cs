using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySqlConnector;
using WebRecrytingSystemForColledge.Models;
using WebRecrytingSystemForColledge.Services;

namespace WebRecrytingSystemForColledge.Pages.Account;

public class LoginModel(IUserContextService userContext, IConfiguration configuration) : PageModel
{
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

    [BindProperty, Required(ErrorMessage = "Введите email"), EmailAddress(ErrorMessage = "Некорректный email")]
    public string Email { get; set; } = string.Empty;

    [BindProperty, Required(ErrorMessage = "Введите пароль")]
    public string Password { get; set; } = string.Empty;

    [TempData]
    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        const string sql = @"
SELECT r.code
FROM users u
JOIN roles r ON r.id = u.role_id
WHERE u.email = @email AND u.password_hash = @passwordHash
LIMIT 1;";

        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@email", Email.Trim());
        command.Parameters.AddWithValue("@passwordHash", ComputeSha256(Password));

        var roleCode = Convert.ToString(await command.ExecuteScalarAsync(cancellationToken));
        if (string.IsNullOrWhiteSpace(roleCode))
        {
            ErrorMessage = "Неверный email или пароль.";
            return Page();
        }

        var role = roleCode.ToLowerInvariant() switch
        {
            "student" => UserRole.Student,
            "employer" => UserRole.Employer,
            "admin" => UserRole.Admin,
            _ => UserRole.Guest
        };

        if (role == UserRole.Guest)
        {
            ErrorMessage = "Для вашей учетной записи указана неизвестная роль.";
            return Page();
        }

        userContext.SignIn(role);
        var route = role == UserRole.Employer ? "/Resumes/Search" : "/Vacancies/Search";
        return RedirectToPage(route);
    }

    private static string ComputeSha256(string value)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
