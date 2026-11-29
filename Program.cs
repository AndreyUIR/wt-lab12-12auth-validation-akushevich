using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using wt_lab12_12auth_validation_akushevich.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddRazorPages()
    .AddMvcOptions(options =>
    {
        // Сообщения привязки модели на русском языке
        var messages = options.ModelBindingMessageProvider;
        messages.SetValueMustNotBeNullAccessor(_ => "Поле обязательно для заполнения.");
        messages.SetMissingBindRequiredValueAccessor(name => $"Не указано значение поля «{name}».");
        messages.SetAttemptedValueIsInvalidAccessor((value, name) => $"Значение «{value}» недопустимо для поля «{name}».");
        messages.SetUnknownValueIsInvalidAccessor(name => $"Недопустимое значение поля «{name}».");
        messages.SetValueIsInvalidAccessor(value => $"Значение «{value}» недопустимо.");
        messages.SetValueMustBeANumberAccessor(name => $"Поле «{name}» должно быть числом (дробная часть через точку).");
        messages.SetNonPropertyAttemptedValueIsInvalidAccessor(value => $"Значение «{value}» недопустимо.");
        messages.SetNonPropertyUnknownValueIsInvalidAccessor(() => "Недопустимое значение.");
        messages.SetNonPropertyValueMustBeANumberAccessor(() => "Значение должно быть числом.");
    });

var app = builder.Build();

// Применяем все ещё не применённые миграции и добавляем начальные данные
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    DbSeeder.SeedAccounts(db);
}

// Единая культура: числа вводятся с точкой (одинаково локально и на сервере)
var supportedCultures = new[] { new CultureInfo("en-US") };
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en-US"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();

app.Run();