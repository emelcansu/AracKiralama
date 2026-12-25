using AracKiralama.Data;
using AracKiralama.Models;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.Services;

public class MaintenanceService(IDbContextFactory<ApplicationDbContext> factory, CurrentUser current)
{
    public async Task<List<MaintenancePeriod>> GetAsync(string carId)
    {
        await current.RequireAdminAsync();
        await using var db = await factory.CreateDbContextAsync();
        return await db.MaintenancePeriods.AsNoTracking()
            .Where(m => m.CarId == carId).OrderBy(m => m.StartDate).ToListAsync();
    }

    public async Task<(bool Success, string Message)> AddAsync(
        string carId, DateTime start, DateTime end, string description)
    {
        await current.RequireAdminAsync();
        start = start.Date;
        end = end.Date;
        if (end <= start) return (false, "Bitiş, başlangıçtan sonra olmalıdır.");
        if (description.Length > 200) return (false, "Açıklama en fazla 200 karakter olabilir.");

        await using var db = await factory.CreateDbContextAsync();
        await using var tx = await db.Database.BeginTransactionAsync();

        if (await db.LockCarAsync(carId) is null) return (false, "Araç bulunamadı.");
        if (await db.Bookings.AnyAsync(b =>
                b.CarId == carId && !b.IsCancelled && start < b.ReturnDate && end > b.PickupDate))
            return (false, "Bu tarihlerde aktif rezervasyon var.");

        db.MaintenancePeriods.Add(new MaintenancePeriod
        {
            CarId = carId, StartDate = start, EndDate = end, Description = description
        });
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return (true, "Bakım dönemi eklendi.");
    }
}
