using AracKiralama.Data;
using AracKiralama.Models;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.Services;

public static class DbLocks
{
    // Transaction bitene kadar araç satırını kilitler.
    // Aynı araç için ikinci istek burada bekler.
    public static async Task<Car?> LockCarAsync(this ApplicationDbContext db, string carId) =>
        (await db.Cars
            .FromSql($"SELECT * FROM Cars WITH (UPDLOCK, ROWLOCK) WHERE Id = {carId}")
            .AsNoTracking()
            .ToListAsync())
        .FirstOrDefault();
}
