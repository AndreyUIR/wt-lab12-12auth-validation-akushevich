using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using wt_lab12_12auth_validation_akushevich.Infrastructure;

namespace wt_lab12_12auth_validation_akushevich.Pages;

[RequireLogin]
public class ProfileModel : PageModel
{
    public string UserLogin { get; private set; } = "";

    public void OnGet()
    {
        // Фильтр [RequireLogin] уже проверил вход, логин в Session есть
        UserLogin = HttpContext.Session.GetString(SessionKeys.UserLogin) ?? "";
    }

    public IActionResult OnPost()
    {
        // Выход: очищаем Session и возвращаем на страницу входа
        HttpContext.Session.Clear();
        return RedirectToPage("/Login");
    }
}