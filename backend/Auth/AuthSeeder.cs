using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace backend.Auth;

public static class AuthSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        var hasher = scope.ServiceProvider
            .GetRequiredService<IPasswordHasher<User>>();

        var configuration = scope.ServiceProvider
            .GetRequiredService<IConfiguration>();

        var dispatcherPassword =
            configuration["DemoUsers:DispatcherPassword"];

        var engineerPassword =
            configuration["DemoUsers:EngineerPassword"];

        var dispatcher = await db.Users
            .SingleOrDefaultAsync(u => u.Username == "dispatcher");

        var engineer = await db.Users
            .SingleOrDefaultAsync(u => u.Username == "engineer");

        if (dispatcher is null || engineer is null)
        {
            throw new InvalidOperationException(
                "Учебные пользователи dispatcher и engineer не найдены.");
        }

        if (string.IsNullOrWhiteSpace(dispatcher.PasswordHash))
        {
            if (string.IsNullOrWhiteSpace(dispatcherPassword))
            {
                throw new InvalidOperationException(
                    "Не задан пароль DemoUsers:DispatcherPassword.");
            }

            dispatcher.PasswordHash = hasher.HashPassword(
                dispatcher,
                dispatcherPassword);
        }

        if (string.IsNullOrWhiteSpace(engineer.PasswordHash))
        {
            if (string.IsNullOrWhiteSpace(engineerPassword))
            {
                throw new InvalidOperationException(
                    "Не задан пароль DemoUsers:EngineerPassword.");
            }

            engineer.PasswordHash = hasher.HashPassword(
                engineer,
                engineerPassword);
        }

        await db.SaveChangesAsync();
    }
}
