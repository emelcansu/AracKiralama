using System.ComponentModel.DataAnnotations;
using AracKiralama.Data;
using AracKiralama.Models;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.Services;

public class CarService(IDbContextFactory<ApplicationDbContext> factory, CurrentUser current)
{
    public async Task<List<Car>> GetCarsAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Cars.AsNoTracking().OrderBy(c => c.Id).ToListAsync();
    }

    public async Task<Car?> GetCarByIdAsync(string id)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Cars.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<List<Extra>> GetExtrasAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Extras.AsNoTracking().ToListAsync();
    }

    // Yeni araç ekler veya günceller. Pasife almak için IsAvailable=false.
    public async Task SaveAsync(Car car)
    {
        await current.RequireAdminAsync();
        Validator.ValidateObject(car, new ValidationContext(car), true);

        await using var db = await factory.CreateDbContextAsync();
        if (await db.Cars.AnyAsync(c => c.Id == car.Id)) db.Cars.Update(car);
        else db.Cars.Add(car);
        await db.SaveChangesAsync();
    }
}
