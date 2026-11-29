using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using wt_lab12_12auth_validation_akushevich.Data;
using wt_lab12_12auth_validation_akushevich.Infrastructure;

namespace wt_lab12_12auth_validation_akushevich.Pages;

public class LoginModel : PageModel
{
    private readonly AppDbContext _context;

    public LoginModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    [Display(Name = "Логин")]
    [Required(ErrorMessage = "Введите логин")]
    [StringLength(
        50,
        MinimumLength = 3,
        ErrorMessage = "Логин должен содержать от 3 до 50 символов")]
    public string Login { get; set; } = "";

    [BindProperty]
    [Display(Name = "Пароль")]
    [Required(ErrorMessage = "Введите пароль")]
    [StringLength(
        100,
        MinimumLength = 4,
        ErrorMessage = "Пароль должен содержать не менее 4 символов")]
    public string Password { get; set; } = "";

    // Адрес, куда вернуть пользователя после входа
    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public IActionResult OnGet()
    {
        // Уже вошёл: страница входа не нужна
        if (!string.IsNullOrEmpty(HttpContext.Session.GetString(SessionKeys.UserLogin)))
        {
            return RedirectToPage("/Profile");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // 1. Серверная валидация: до обращения к базе данных
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // 2. Поиск пользователя в PostgreSQL
        var login = Login.Trim();

        var user = await _context.Users
            .FirstOrDefaultAsync(
                x => x.Login == login &&
                     x.Password == Password);

        if (user == null)
        {
            ModelState.AddModelError(
                string.Empty,
                "Неверный логин или пароль.");

            return Page();
        }

        // 3. Запоминаем вход в Session
        HttpContext.Session.Clear();
        HttpContext.Session.SetString(SessionKeys.UserLogin, user.Login);

        // 4. Возвращаем на исходную страницу (только локальные адреса) или в личный кабинет
        if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
        {
            return LocalRedirect(ReturnUrl);
        }

        return RedirectToPage("/Profile");
    }
}