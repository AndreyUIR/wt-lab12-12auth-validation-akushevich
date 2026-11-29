using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using wt_lab12_12auth_validation_akushevich.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = BuildConnectionString(builder.Configuration);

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

// Session хранится в памяти сервера, поэтому нужен распределённый кэш в памяти
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.Cookie.Name = ".BankApp.Session";
    options.Cookie.HttpOnly = true;       // cookie недоступна из JavaScript
    options.Cookie.IsEssential = true;    // нужна для работы сайта
    options.IdleTimeout = TimeSpan.FromMinutes(30); // 30 минут без запросов, и сессия сбрасывается
});

var app = builder.Build();

// Применяем миграции, добавляем начальные данные и (если задан) демо-пользователя
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    DbSeeder.SeedAccounts(db);
    DbSeeder.SeedUser(
        db,
        builder.Configuration["DEMO_USER_LOGIN"],
        builder.Configuration["DEMO_USER_PASSWORD"]);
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
app.UseSession();
app.MapRazorPages();

var port = Environment.GetEnvironmentVariable("PORT");

if (port != null)
{
    // Render: слушаем все интерфейсы на порту, который выдала платформа
    app.Run($"http://0.0.0.0:{port}");
}
else
{
    // Локальный запуск и Docker без PORT: адреса из launchSettings / ASPNETCORE_URLS
    app.Run();
}

static string BuildConnectionString(IConfiguration configuration)
{
    var databaseUrl = configuration["DATABASE_URL"];
    string connection;

    if (string.IsNullOrWhiteSpace(databaseUrl))
    {
        // Локальный запуск: строка из appsettings
        connection = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Не найдена строка подключения DefaultConnection и переменная DATABASE_URL.");
    }
    else
    {
        // Render: разбираем URL вида postgresql://user:password@host[:port]/database
        var uri = new Uri(databaseUrl);
        var userInfo = uri.UserInfo.Split(':', 2);
        var dbPort = uri.Port > 0 ? uri.Port : 5432;

        connection =
            $"Host={uri.Host};" +
            $"Port={dbPort};" +
            $"Database={uri.AbsolutePath.TrimStart('/')};" +
            $"Username={Uri.UnescapeDataString(userInfo[0])};" +
            $"Password={Uri.UnescapeDataString(userInfo[1])};" +
            "SSL Mode=Disable";
    }

    // Необязательно: отдельная схема в общей базе (см. Шаг C6, вариант Б)
    var schema = configuration["DB_SCHEMA"];
    if (!string.IsNullOrWhiteSpace(schema))
    {
        connection += $";Search Path={schema}";
    }

    return connection;
}