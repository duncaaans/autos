using AutoServiceApi.Models;
using AutoServiceApi.Services;
using Microsoft.EntityFrameworkCore;

namespace AutoServiceApi.Data;

public static class SeedData
{
    public static async Task EnsureSeedAsync(AppDbContext db, PasswordService pw)
    {
        await db.Database.MigrateAsync();

        if (!db.Users.Any())
        {
            db.Users.AddRange(
                new User { Email = "admin@demo.lv", Role = "Admin", PasswordHash = pw.Hash("Admin123!") },
                new User { Email = "mech@demo.lv", Role = "Mechanic", PasswordHash = pw.Hash("Mech123!") },
                new User { Email = "cust@demo.lv", Role = "Customer", PasswordHash = pw.Hash("Cust123!") }
            );
            await db.SaveChangesAsync();
        }

        if (!db.Services.Any())
        {
            db.Services.AddRange(
                new ServiceItem { Name = "Eļļas maiņa", DurationMinutes = 60, Price = 49.99m, Description = "Eļļa + filtrs" },
                new ServiceItem { Name = "Bremžu pārbaude", DurationMinutes = 45, Price = 29.99m, Description = "Diagnostika" }
            );
            await db.SaveChangesAsync();
        }
    }
}
