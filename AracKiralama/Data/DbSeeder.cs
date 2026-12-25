using System.Text.Json;
using AracKiralama.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, string webRoot)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;
        var db = sp.GetRequiredService<ApplicationDbContext>();
        var roles = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var users = sp.GetRequiredService<UserManager<ApplicationUser>>();
        await db.Database.MigrateAsync();


        foreach (var role in new[] { "Admin", "Customer" })
            if (!await roles.RoleExistsAsync(role))
                await roles.CreateAsync(new IdentityRole(role));

        await AddUser(users, "admin@ornek.com", "Admin123!", "Yönetici Deneme", "Admin");
        await AddUser(users, "musteri1@ornek.com", "Musteri123!", "Ayşe Örnek", "Customer");
        await AddUser(users, "musteri2@ornek.com", "Musteri123!", "Mehmet Örnek", "Customer");

        if (!await db.Extras.AnyAsync())
            db.Extras.AddRange(
                new Extra { Id = "insurance", Name = "Tam sigorta", DailyPrice = 250 },
                new Extra { Id = "child-seat", Name = "Çocuk koltuğu", DailyPrice = 75 },
                new Extra { Id = "extra-driver", Name = "Ek sürücü", DailyPrice = 150 });

        if (!await db.Cars.AnyAsync())
        {
            var path = new[] { Path.Combine(webRoot, "data", "cars.json"),
                               Path.Combine(webRoot, "cars.json") }
                .FirstOrDefault(File.Exists)
                ?? throw new FileNotFoundException("cars.json wwwroot içinde bulunamadı.");

            var cars = JsonSerializer.Deserialize<List<Car>>(
                await File.ReadAllTextAsync(path),
                new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
            db.Cars.AddRange(cars);
        }
        await db.SaveChangesAsync();

        if (!await db.MaintenancePeriods.AnyAsync())
        {
            var ids = await db.Cars.OrderBy(c => c.Id).Select(c => c.Id).Take(2).ToListAsync();
            for (var i = 0; i < ids.Count; i++)
                db.MaintenancePeriods.Add(new MaintenancePeriod
                {
                    CarId = ids[i],
                    StartDate = DateTime.Today.AddDays(10 + i * 10),
                    EndDate = DateTime.Today.AddDays(13 + i * 10),
                    Description = "Periyodik bakım"
                });
            await db.SaveChangesAsync();
        }
    }

    private static async Task AddUser(UserManager<ApplicationUser> users,
        string email, string password, string name, string role)
    {
        if (await users.FindByEmailAsync(email) is not null) return;

        var user = new ApplicationUser
        {
            UserName = email, Email = email, EmailConfirmed = true,
            FullName = name, PhoneNumber = "05550000000"
        };
        var result = await users.CreateAsync(user, password);
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
        await users.AddToRoleAsync(user, role);
    }
}
