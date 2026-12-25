using System.ComponentModel.DataAnnotations;
using AracKiralama.Data;
using AracKiralama.Models;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.Services;

public record BookingResult(bool Success, string Message, CarBooking? Booking = null);

public class ReservationService(IDbContextFactory<ApplicationDbContext> factory, CurrentUser current)
{
    public async Task<BookingResult> CreateAsync(string carId, DateTime pickup, DateTime ret,
        IEnumerable<string> extraIds, string name, string email, string phone)
    {
        var userId = await current.IdAsync();
        pickup = pickup.Date;
        ret = ret.Date;

        if (pickup < DateTime.Today) return new(false, "Teslim alma tarihi geçmişte olamaz.");
        if (ret <= pickup) return new(false, "İade tarihi teslim tarihinden sonra olmalıdır.");
        if (string.IsNullOrWhiteSpace(name) || name.Length > 100) return new(false, "Ad soyad geçersiz.");
        if (string.IsNullOrWhiteSpace(email) || email.Length > 150 || !new EmailAddressAttribute().IsValid(email))
            return new(false, "E-posta geçersiz.");
        if (string.IsNullOrWhiteSpace(phone) || phone.Length > 20 || !new PhoneAttribute().IsValid(phone))
            return new(false, "Telefon geçersiz.");

        await using var db = await factory.CreateDbContextAsync();
        await using var tx = await db.Database.BeginTransactionAsync();

        var car = await db.LockCarAsync(carId);
        if (car is null || !car.IsAvailable) return new(false, "Araç kiralamaya kapalı.");

        if (await db.MaintenancePeriods.AnyAsync(m =>
                m.CarId == carId && pickup < m.EndDate && ret > m.StartDate))
            return new(false, "Araç bu tarihlerde bakımda.");

        if (await db.Bookings.AnyAsync(b =>
                b.CarId == carId && !b.IsCancelled && pickup < b.ReturnDate && ret > b.PickupDate))
            return new(false, "Araç bu tarihlerde dolu.");

        var ids = extraIds.Distinct().ToList();
        var extras = await db.Extras.Where(e => ids.Contains(e.Id)).ToListAsync();
        if (extras.Count != ids.Count) return new(false, "Geçersiz ek hizmet.");

        var days = (ret - pickup).Days;
        var booking = new CarBooking
        {
            Code = $"CAR-{DateTime.Today.Year}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}",
            UserId = userId,
            CarId = carId,
            CustomerName = name.Trim(),
            Email = email.Trim(),
            Phone = phone.Trim(),
            PickupDate = pickup,
            ReturnDate = ret,
            TotalAmount = days * (car.DailyPrice + extras.Sum(e => e.DailyPrice)),
            Extras = extras.Select(e => new BookingExtra
            {
                ExtraId = e.Id,
                DailyPriceAtBooking = e.DailyPrice
            }).ToList()
        };

        db.Bookings.Add(booking);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return new(true, $"Rezervasyon oluşturuldu: {booking.Code}", booking);
    }

    // Dolu günler: aktif rezervasyonlar ve bakımlar.
    public async Task<List<(DateTime Start, DateTime End)>> GetBusyRangesAsync(string carId)
    {
        await using var db = await factory.CreateDbContextAsync();
        var a = await db.Bookings.Where(b => b.CarId == carId && !b.IsCancelled && b.ReturnDate > DateTime.Today)
            .Select(b => new { S = b.PickupDate, E = b.ReturnDate }).ToListAsync();
        var m = await db.MaintenancePeriods.Where(x => x.CarId == carId && x.EndDate > DateTime.Today)
            .Select(x => new { S = x.StartDate, E = x.EndDate }).ToListAsync();
        return a.Concat(m).Select(x => (x.S, x.E)).OrderBy(x => x.S).ToList();
    }

    public async Task<List<CarBooking>> GetMineAsync()
    {
        var userId = await current.IdAsync();
        await using var db = await factory.CreateDbContextAsync();
        return await db.Bookings.AsNoTracking()
            .Include(b => b.Car).Include(b => b.Extras).ThenInclude(x => x.Extra)
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    // Başkasının kaydı için null döner.
    public async Task<CarBooking?> GetMineByIdAsync(string id)
    {
        var userId = await current.IdAsync();
        await using var db = await factory.CreateDbContextAsync();
        return await db.Bookings.AsNoTracking()
            .Include(b => b.Car).Include(b => b.Extras).ThenInclude(x => x.Extra)
            .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);
    }

    public async Task<bool> CancelAsync(string id)
    {
        var userId = await current.IdAsync();
        await using var db = await factory.CreateDbContextAsync();
        var rows = await db.Bookings
            .Where(b => b.Id == id && b.UserId == userId
                        && !b.IsCancelled && b.PickupDate > DateTime.Today)
            .ExecuteUpdateAsync(s => s.SetProperty(b => b.IsCancelled, true));
        return rows == 1;
    }
}
