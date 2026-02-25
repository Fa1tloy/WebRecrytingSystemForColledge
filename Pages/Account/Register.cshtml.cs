using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySqlConnector;
using WebRecrytingSystemForColledge.Models;
using WebRecrytingSystemForColledge.Services;

namespace WebRecrytingSystemForColledge.Pages.Account;

public class RegisterModel(IUserContextService userContext, IConfiguration configuration) : PageModel
{
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

    [BindProperty, Required(ErrorMessage = "Введите ФИО")]
    public string FullName { get; set; } = string.Empty;

    [BindProperty, Required(ErrorMessage = "Введите телефон")]
    public string Phone { get; set; } = string.Empty;

    [BindProperty, Required(ErrorMessage = "Введите email"), EmailAddress(ErrorMessage = "Некорректный email")]
    public string Email { get; set; } = string.Empty;

    [BindProperty, Required(ErrorMessage = "Введите пароль"), MinLength(6, ErrorMessage = "Минимум 6 символов")]
    public string Password { get; set; } = string.Empty;

    [BindProperty]
    public UserRole Role { get; set; } = UserRole.Student;

    [TempData]
    public string? ErrorMessage { get; set; }

    public IEnumerable<SelectListItem> Roles { get; } =
    [
        new("Студент", UserRole.Student.ToString()),
        new("Работодатель", UserRole.Employer.ToString())
    ];

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var roleCode = Role == UserRole.Employer ? "employer" : "student";
        var passwordHash = ComputeSha256(Password);

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        const string roleIdSql = "SELECT id FROM roles WHERE code = @code LIMIT 1;";
        await using var roleCommand = new MySqlCommand(roleIdSql, connection);
        roleCommand.Parameters.AddWithValue("@code", roleCode);
        var roleIdRaw = await roleCommand.ExecuteScalarAsync(cancellationToken);

        if (roleIdRaw is null)
        {
            ErrorMessage = "Не удалось определить роль пользователя.";
            return Page();
        }

        const string insertUserSql = @"
INSERT INTO users(role_id, email, password_hash, full_name, phone)
VALUES (@roleId, @email, @passwordHash, @fullName, @phone);";

        try
        {
            await using var command = new MySqlCommand(insertUserSql, connection);
            command.Parameters.AddWithValue("@roleId", Convert.ToInt32(roleIdRaw));
            command.Parameters.AddWithValue("@email", Email.Trim());
            command.Parameters.AddWithValue("@passwordHash", passwordHash);
            command.Parameters.AddWithValue("@fullName", FullName.Trim());
            command.Parameters.AddWithValue("@phone", Phone.Trim());
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
        catch (MySqlException exception) when (exception.Number == 1062)
        {
            ErrorMessage = "Пользователь с таким email уже зарегистрирован.";
            return Page();
        }

        userContext.SignIn(Role);
        var route = Role == UserRole.Employer ? "/Resumes/Search" : "/Vacancies/Search";
        return RedirectToPage(route);
    }

    private static string ComputeSha256(string value)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
