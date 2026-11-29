using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace wt_lab12_12auth_validation_akushevich.Infrastructure;

/// <summary>
/// Разрешает доступ к странице только вошедшему пользователю
/// (логин хранится в Session). Остальных перенаправляет на /Login.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class RequireLoginAttribute : Attribute, IPageFilter
{
    public void OnPageHandlerSelected(PageHandlerSelectedContext context)
    {
    }

    public void OnPageHandlerExecuting(PageHandlerExecutingContext context)
    {
        var login = context.HttpContext.Session.GetString(SessionKeys.UserLogin);

        if (string.IsNullOrEmpty(login))
        {
            var request = context.HttpContext.Request;
            var returnUrl = $"{request.Path}{request.QueryString}";

            context.Result = new RedirectToPageResult("/Login", new { returnUrl });
        }
    }

    public void OnPageHandlerExecuted(PageHandlerExecutedContext context)
    {
    }
}