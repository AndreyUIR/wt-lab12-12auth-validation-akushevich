using wt_lab12_12auth_validation_akushevich.Models;

namespace wt_lab12_12auth_validation_akushevich.Data;

public static class DbSeeder
{
    public static void SeedAccounts(AppDbContext db)
    {
        if (db.BankAccounts.Any())
        {
            return;
        }

        db.BankAccounts.AddRange(
            new BankAccount
            {
                OwnerName = "Акушевич Андрей Сергеевич",
                AccountNumber = "BY01SAV0001",
                Balance = 2000m,
                IsActive = true,
                Description = "Накопительный счёт"
            },
            new BankAccount
            {
                OwnerName = "Петрова Анна Сергеевна",
                AccountNumber = "BY02CRD0002",
                Balance = 0m,
                IsActive = true,
                Description = "Кредитный счёт"
            },
            new BankAccount
            {
                OwnerName = "Сидоров Пётр Петрович",
                AccountNumber = "BY03DEP0003",
                Balance = 5000m,
                IsActive = false,
                Description = "Срочный вклад"
            },
            new BankAccount
            {
                OwnerName = "Морозова Елена Викторовна",
                AccountNumber = "BY04DEP0004",
                Balance = 12000m,
                IsActive = true
            },
            new BankAccount
            {
                OwnerName = "Кузнецов Андрей Игоревич",
                AccountNumber = "BY05SAV0005",
                Balance = 750m,
                IsActive = false
            });

        db.SaveChanges();
    }
        public static void SeedUser(AppDbContext db, string? login, string? password)
    {
        // Демо-пользователь создаётся, только если оба значения заданы в окружении
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        var normalizedLogin = login.Trim();

        if (db.Users.Any(u => u.Login == normalizedLogin))
        {
            return;
        }

        db.Users.Add(new User
        {
            Login = normalizedLogin,
            Password = password
        });

        db.SaveChanges();
    }
}