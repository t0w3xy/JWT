using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShopApi.Auth;
using ShopApi.Models;

namespace ShopApi.Data;

/// <summary>
/// Стартовые данные для разработки: роли Admin/Customer и демо-пользователи admin, ivan, user1.
/// Пароли хешируются через PasswordHasher&lt;User&gt; — как и у любых других пользователей.
/// Включается флагом Seed:Enabled (в appsettings.Development.json). Существующие записи не трогает, кроме одного случая: у пользователя
/// из 03_SeedData.sql пароль-заглушка "seed" заменяется на настоящий хеш (иначе под ним нельзя войти).
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

        try
        {
            await EnsureRoleAsync(db, AppRoles.Admin, "Администратор: полный доступ");
            await EnsureRoleAsync(db, AppRoles.Customer, "Покупатель: доступ только к своим данным");
            await db.SaveChangesAsync();

            var admin = await db.Roles.FirstAsync(r => r.RoleName == AppRoles.Admin);
            var customer = await db.Roles.FirstAsync(r => r.RoleName == AppRoles.Customer);

            await EnsureUserAsync(db, hasher, "admin", "admin@shop.local", "Admin123!", admin.RoleId);
            await EnsureUserAsync(db, hasher, "ivan", "ivan@shop.local", "User123!", customer.RoleId);
            await EnsureUserAsync(db, hasher, "user1", "user1@shop.local", "User123!", customer.RoleId);
            await db.SaveChangesAsync();

            logger.LogInformation("Сидинг выполнен: роли Admin/Customer, пользователи admin, ivan, user1.");
        }
        catch (Exception ex)
        {
            // БД может быть ещё не создана — API при этом должен подняться, чтобы было видно понятную ошибку
            logger.LogError(ex, "Сидинг не выполнен. Проверьте строку подключения и выполните Database/*.sql.");
        }
    }

    private static async Task EnsureRoleAsync(AppDbContext db, string name, string description)
    {
        if (!await db.Roles.AnyAsync(r => r.RoleName == name))
            db.Roles.Add(new Role { RoleName = name, Description = description });
    }

    private static async Task EnsureUserAsync(AppDbContext db, IPasswordHasher<User> hasher,
        string username, string email, string password, int roleId)
    {
        var existing = await db.Users.FirstOrDefaultAsync(u => u.Username == username);
        if (existing is not null)
        {
            // Заглушка из 03_SeedData.sql → настоящий хеш. Реальные пароли не трогаем.
            if (existing.PasswordHash == "seed")
                existing.PasswordHash = hasher.HashPassword(existing, password);
            return;
        }

        if (await db.Users.AnyAsync(u => u.Email == email)) return;

        var user = new User
        {
            Username = username,
            Email = email,
            RoleId = roleId,
            IsActive = true,
            RegistrationDate = DateTime.UtcNow
        };
        user.PasswordHash = hasher.HashPassword(user, password);
        db.Users.Add(user);
    }
}
